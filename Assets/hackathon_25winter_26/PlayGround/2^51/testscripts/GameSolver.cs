using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework.Constraints;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;



public class GameSolver : MonoBehaviour
{

    int StageID;

    [SerializeField, Tooltip("ステージを表すオブジェクト")]
    public GameObject stagePrefab;

    [SerializeField, Tooltip("プレイヤーを表すオブジェクト")]
    public GameObject playerPrefab;

    [SerializeField, Tooltip("数字を表示するオブジェクト")]
    public GameObject numberdisplayprefab;

    [SerializeField, Tooltip("辺を表すオブジェクト")]
    public GameObject edgeobject;

    bool interrupt = false;
    //void AutoMoving(){
    //    
    //}

    ///<summary>
    /// リストの中身を辞書順で比較するクラス
    /// </summary>
    public class ListComparer : IComparer<List<int>>
    {
        public int Compare(List<int> x, List<int> y){
            // nullチェック
            if (x == null && y == null) return 0;
            if (x == null) return -1; // nullは一番小さい扱い
            if (y == null) return 1;

            // 共通する長さまで要素を比較
            int count = Math.Min(x.Count, y.Count);
            for (int i = 0; i < count; i++){
                int compareResult = x[i].CompareTo(y[i]);
                if (compareResult != 0){
                    // 違いが見つかったらその結果を返す
                    return compareResult;
                }
            }

            // ここまで同じなら、要素数が少ないほうが「小さい」とする
            // 例: [1, 2] は [1, 2, 3] より前
            return x.Count.CompareTo(y.Count);
        }
    }

    ///<summary>
    /// スタック数を扱う構造体
    /// </summary>
    public class infint{
        public long val;
        public bool isinf = false;

        public infint(long val, bool isinf = false){
            this.val = val;
            this.isinf = isinf;
        }
        
        public static infint operator +(infint a, infint b){
            if (a.isinf || b.isinf){
                return new infint(0,true);
            }
            else{
                if (a.val+b.val > 100000000000000000){
                    return new infint(0,true);
                }
                return new infint(a.val+b.val);
            }
        }
        public static infint operator *(infint a, infint b){
            if (a.isinf || b.isinf){
                return new infint(0,true);
            }
            else{
                if ((double)a.val * (double)b.val > 1e17){
                    return new infint(0,true);
                }
                return new infint(a.val*b.val);
            }
        }
    
    }

    public class Field {

        public class Button {
            public int[] buttonpos; // {r,c}
            public bool disposable = true;
            public bool doorswitch = false;
            public List<int[]> doors = new List<int[]>();
            public Func<int, bool> react_condition; // receives stack count, returns bool
            public bool setstep = false;
        }

        public class Teleporter {
            public List<int> telpos; // {r,c}
            public List<int> dest;   // {r,c}
        }

        public List<Button> buttons = new List<Button>();
        public List<Teleporter> teleporters = new List<Teleporter>();
        public List<List<string>> grid; // indexed [0..H+1][0..W+1]

        public Field(int H, int W) {
            grid = new List<List<string>>(H + 2);
            for (int i = 0; i < H + 2; i++) {
                var row = new List<string>(W + 2);
                for (int j = 0; j < W + 2; j++) row.Add("###");
                grid.Add(row);
            }
        }

        public Field(List<List<string>> gridInit) {
            // deep copy
            grid = gridInit.Select(r => r.ToList()).ToList();
        }

        public Field(Field other) {
            grid = other.grid.Select(r => r.ToList()).ToList();
            buttons = other.buttons.Select(b => new Button {
                buttonpos = b.buttonpos == null ? null : b.buttonpos.ToArray(),
                disposable = b.disposable,
                doorswitch = b.doorswitch,
                doors = b.doors.Select(d => d.ToArray()).ToList(),
                react_condition = b.react_condition,
                setstep = b.setstep
            }).ToList();
            teleporters = other.teleporters.Select(t => new Teleporter { telpos = t.telpos.ToList(), dest = t.dest.ToList() }).ToList();
        }
    }

    /// <summary>
    /// 表示中のフィールドを1つずつ個別に管理するクラス
    /// </summary>
    public class DisplayedField
    {
        public List<float> fieldpos;//フィールドの中心座標
        public GameObject fieldobject;//フィールドオブジェクト
        public GameObject numberobject;//数字を描画するためのオブジェクト。世界のスタック数を表示するためのオブジェクトとしても使っている。
        public List<GameObject> playerobject;//現在描画されているプレイヤーオブジェクト。
        public List<GameObject> displayednumbers;//現在描画されているスタック数の数字
        public SortedDictionary<List<int>, infint> players;//プレイヤーの座標(List<int>の第三成分はプレイヤーが一度に動けるマス数)と、その座標に何人いるか
        public bool instructiondone = true;//操作列による操作が完了したかどうか
        public infint stackcount;//現在の世界のスタック数

        public float Zoffset = 0f;//フィールドオブジェクトのZ座標オフセット

        public DisplayedField(List<float> fieldpos, GameObject fieldobject, GameObject playerobject, List<int> playerpos, GameObject numberobject, infint stackcount, float Zoffset = 0f){
            this.fieldpos = fieldpos;
            this.fieldobject = Instantiate(fieldobject, new Vector3(fieldpos[0], fieldpos[1], Zoffset), Quaternion.identity);
            this.numberobject = numberobject; DisplayNumber(new List<int>{9,10}, stackcount, true);
            displayednumbers = new List<GameObject>();
            this.playerobject = new List<GameObject> { Instantiate(playerobject, this.fieldobject.transform) };
            this.playerobject[0].transform.localPosition = new Vector3(playerpos[1]-5, -playerpos[0]+5, -0.5f);
            this.players = new SortedDictionary<List<int>, infint>(new ListComparer()){ { playerpos, new infint(1) } };
            this.stackcount = stackcount;
            this.Zoffset = Zoffset;
        }

        public void DeleteField(){
            Destroy(fieldobject);
            playerobject.Clear();
            displayednumbers.Clear();
            players.Clear();
        }

        public GameObject DisplayNumber(List<int> pos, infint num, bool large = false){
            var temp = Instantiate(numberobject, fieldobject.transform);
            temp.transform.localPosition = new Vector3(pos[1] - 5, -pos[0] + 5, -1.5f);
            temp.GetComponent<TextMeshPro>().text = num.isinf ? "∞" : num.val.ToString();
            return temp;
        }

        public void DisplayPlayerStack(){
            foreach (var oldnumbers in displayednumbers){
                Destroy(oldnumbers);
            }
            displayednumbers.Clear();
            foreach (var ppos in players){
                if (ppos.Value.val == 1 && !ppos.Value.isinf){
                    continue;//1は描画しない
                }
                displayednumbers.Add(DisplayNumber(ppos.Key, ppos.Value));
            }
        }

        public (List<GameObject>, List<Vector3>) UpdatePlayerPostion(string instructiontype, bool firstmove, ref Field F){

            SortedDictionary<List<int>, infint> newplayers = new SortedDictionary<List<int>, infint>(new ListComparer());

            List<GameObject> movingplayers = new List<GameObject>();//移動するプレイヤーオブジェクト
            List<Vector3> destinatinons = new List<Vector3>();//移動先座標

            List<GameObject> tempplayerobject = new List<GameObject>();//次のターンで消えるプレイヤーオブジェクトが消えないようにするために一時保存する

            if (instructiondone){
                foreach (var player in players){
                    //操作列による操作が完了している場合であって、現在位置に何もないなら、現在位置にプレイヤーを再描画するだけ
                    if (F.grid[player.Key[0]][player.Key[1]] == "..."){
                        if (!newplayers.ContainsKey(player.Key)){
                            newplayers[player.Key] = new infint(0);
                        }
                        newplayers[player.Key] += player.Value;
                        var currp = Instantiate(playerobject[0], fieldobject.transform);
                        currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                        tempplayerobject.Add(currp);
                    }
                    //プレイヤーの分裂処理
                    if (F.grid[player.Key[0]][player.Key[1]][0] == 'B'){
                        var duplicatedirections = new List<List<int>>();//分裂方向を全部記録する
                        int temp = int.Parse(F.grid[player.Key[0]][player.Key[1]].Substring(1));
                        if (temp == 0){
                            duplicatedirections.Add(new List<int>{0,1});//右
                        }
                        if (temp == 1){
                            duplicatedirections.Add(new List<int>{1,0});//下
                        }
                        if (temp == 2){
                            duplicatedirections.Add(new List<int>{0,-1});//左
                        }
                        if (temp == 3){
                            duplicatedirections.Add(new List<int>{-1,0});//上
                        }
                        if (temp == 4){
                            duplicatedirections.Add(new List<int>{0,1});//右
                            duplicatedirections.Add(new List<int>{1,0});//下
                        }
                        if (temp == 5){
                            duplicatedirections.Add(new List<int>{0,1});//右
                            duplicatedirections.Add(new List<int>{0,-1});//左
                        }
                        if (temp == 6){
                            duplicatedirections.Add(new List<int>{0,1});//右
                            duplicatedirections.Add(new List<int>{-1,0});//上
                        }
                        if (temp == 7){
                            duplicatedirections.Add(new List<int>{1,0});//下
                            duplicatedirections.Add(new List<int>{0,-1});//左
                        }
                        if (temp == 8){
                            duplicatedirections.Add(new List<int>{1,0});//下
                            duplicatedirections.Add(new List<int>{-1,0});//上
                        }
                        if (temp == 9){
                            duplicatedirections.Add(new List<int>{0,-1});//左
                            duplicatedirections.Add(new List<int>{-1,0});//上
                        }


                        List<GameObject> currps = new List<GameObject>();
                        foreach (var dir in duplicatedirections){
                            var newpos = new List<int> { player.Key[0] + dir[0], player.Key[1] + dir[1], player.Key[2]};
                            if (!GridValid(F.grid.Count(), F.grid[0].Count(), F, newpos[0], newpos[1])){continue;}//分裂先が無効ならスキップ
                            if (!newplayers.ContainsKey(newpos)){
                                newplayers[newpos] = new infint(0);
                            }
                            newplayers[newpos] += player.Value;
                            var currp = Instantiate(playerobject[0], fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            tempplayerobject.Add(currp);
                            movingplayers.Add(currp);
                            destinatinons.Add(new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f));
                        }

                    }
                    //プレイヤーがボタンマスにいる場合の処理
                    if (F.grid[player.Key[0]][player.Key[1]][0] == 'S'){

                    }
                    //プレイヤーがワープマスにいる場合の処理
                    if (F.grid[player.Key[0]][player.Key[1]][0] == 'W'){
                        var newpos = new List<int>();
                        foreach (var teleporter in F.teleporters){
                            if (teleporter.telpos[0] == player.Key[0] && teleporter.telpos[1] == player.Key[1]){
                                newpos = teleporter.dest;
                                newpos.Add(player.Key[2]);
                                break;
                            }
                        }
                        if (!newplayers.ContainsKey(newpos)){
                            newplayers[newpos] = new infint(0);
                        }
                        newplayers[newpos] += player.Value;
                        var currp = Instantiate(playerobject[0], fieldobject.transform);
                        currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                        tempplayerobject.Add(currp);
                        movingplayers.Add(currp);
                        destinatinons.Add(new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f));
                    }
                }
            }
            else
            {
                foreach (var player in players){
                    List<int> temp = new List<int> { 0, 0 };
                    int direction = 0;
                    if (instructiontype[0] == 'L'){
                        temp[1] = -1;
                        direction = 2;
                    }
                    if (instructiontype[0] == 'R'){
                        temp[1] = 1;
                        direction = 0;
                    }
                    if (instructiontype[0] == 'U'){
                        temp[0] = -1;
                        direction = 1;
                    }
                    if (instructiontype[0] == 'D'){
                        temp[0] = 1;
                        direction = 3;
                    }

                    temp[0] *= player.Key[2];//移動ステップ数を掛ける
                    temp[1] *= player.Key[2];

                    if (firstmove){
                        if (GridValid(F.grid.Count(), F.grid[0].Count(), F, player.Key[0] + temp[0], player.Key[1] + temp[1])){

                            //二手先が有効でないまたは、一手先が空きマスでないまたはinfでないなら操作列による操作を終了
                            if (instructiontype.Length == 1 || F.grid[player.Key[0] + temp[0]][player.Key[1] + temp[1]] != "..." || !GridValid(F.grid.Count(), F.grid[0].Count(), F, player.Key[0] + 2*temp[0], player.Key[1] + 2*temp[1])){
                                instructiondone = true;
                            }

                            var newpos = new List<int> { player.Key[0] + temp[0], player.Key[1] + temp[1], player.Key[2] };
                            if (!newplayers.ContainsKey(newpos)){
                                newplayers[newpos] = new infint(0);
                            }
                            newplayers[newpos] += player.Value;
                            var currp = Instantiate(playerobject[0], fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            tempplayerobject.Add(currp);
                            movingplayers.Add(currp);
                            destinatinons.Add(new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f));
                        }
                        else{
                            if (!newplayers.ContainsKey(player.Key)){
                                newplayers[player.Key] = new infint(0);
                            }
                            newplayers[player.Key] += player.Value;
                            var currp = Instantiate(playerobject[0], fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            tempplayerobject.Add(currp);
                            instructiondone = true;
                        }
                    }
                    else
                    {
                        if (F.grid[player.Key[0]][player.Key[1]] == "..." && GridValid(F.grid.Count(), F.grid[0].Count(), F, player.Key[0] + temp[0], player.Key[1] + temp[1])){
                            //二手先が有効でないまたは、一手先が空きマスでないなら操作列による操作を終了
                            if (instructiontype.Length == 1 || F.grid[player.Key[0] + temp[0]][player.Key[1] + temp[1]] != "..." || !GridValid(F.grid.Count(), F.grid[0].Count(), F, player.Key[0] + 2*temp[0], player.Key[1] + 2*temp[1])){
                                instructiondone = true;
                            }

                            var newpos = new List<int> { player.Key[0] + temp[0], player.Key[1] + temp[1] , player.Key[2]};
                            if (!newplayers.ContainsKey(newpos)){
                                newplayers[newpos] = new infint(0);
                            }
                            newplayers[newpos] += player.Value;
                            var currp = Instantiate(playerobject[0], fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            movingplayers.Add(currp);
                            tempplayerobject.Add(currp);
                            destinatinons.Add(new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f));
                        }
                        else{
                            if (!newplayers.ContainsKey(player.Key)){
                                newplayers[player.Key] = new infint(0);
                            }
                            newplayers[player.Key] += player.Value;
                            var currp = Instantiate(playerobject[0], fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            tempplayerobject.Add(currp);
                            instructiondone = true;
                        }
                    }
                }
            }
            
            players = newplayers;
            foreach (var oldplayer in playerobject){
                Destroy(oldplayer);
            }
            playerobject = tempplayerobject;
            return (movingplayers, destinatinons);
        }

    }

    // grid valid check
    public static bool GridValid(int H, int W, Field F, int i, int j) {
        if (i < 1 || H < i || j < 1 || W < j) return false;
        var cell = F.grid[i][j];
        if (cell != "###" && cell != "Dcl") return true;
        return false;
    }



    


    // InstructionArray translated minimally (constructor/unpack and indicator init)
    public class InstructionArray {
        public int step = 0;
        public List<int> indicatepoint = new List<int>();
        public List<int> offset_sum = new List<int>();
        public List<string> brackets = new List<string> { "()", "{}", "[]" };
        public List<string> Iarray = new List<string>();
        public List<string> LzIarray = new List<string>();
        public List<List<List<int>>> loopinfo = new List<List<List<int>>>();
        public List<string> indicator = new List<string>();

        public InstructionArray(List<string> LzI, List<List<int>> loops) {
            LzIarray = LzI.ToList();
            // sort loops by (start asc, end desc)
            loops.Sort((a,b) => a[0] != b[0] ? a[0].CompareTo(b[0]) : b[1].CompareTo(a[1]));

            var temploopinfo = new List<Queue<List<int>>>();
            for (int i = 0; i < LzIarray.Count; i++) temploopinfo.Add(new Queue<List<int>>());
            foreach (var lp in loops) temploopinfo[lp[0]].Enqueue(new List<int> { lp[1], lp[2] });

            loopinfo = new List<List<List<int>>>();
            for (int i = 0; i < LzIarray.Count; i++) loopinfo.Add(new List<List<int>>());
            for (int i = 0; i < LzIarray.Count; i++) {
                foreach (var v in temploopinfo[i]) loopinfo[i].Add(v.ToList());
            }

            void extract(int left, int right) {
                for (int i = left; i <= right; i++) {
                    if (temploopinfo[i].Count == 0) {
                        Iarray.Add(LzIarray[i]);
                        indicatepoint.Add(i);
                    } else {
                        var temp = temploopinfo[i].Dequeue();
                        for (int k = 0; k < temp[1]; k++) extract(i, temp[0]);
                        temploopinfo[i].Enqueue(temp);
                        i = temp[0];
                    }
                }
            }
            extract(0, LzIarray.Count - 1);
        }

        public void IndicatorInit() {
            var temp = new List<List<List<int>>>();
            for (int i = 0; i < LzIarray.Count; i++) temp.Add(new List<List<int>>());
            int nest_level = 0;
            int finished_string = 0;
            for (int i = 0; i < LzIarray.Count; i++) {
                if (loopinfo[i].Count == 0) {
                    offset_sum.Add(finished_string);
                    indicator.Add(LzIarray[i]);
                    finished_string += LzIarray[i].Length + 1;
                } else {
                    for (int j = 0; j < loopinfo[i].Count; j++) {
                        indicator.Add(brackets[nest_level].Substring(0, 1));
                        temp[loopinfo[i][j][0]].Add(new List<int> { nest_level, loopinfo[i][j][1] });
                        nest_level++;
                        finished_string += 2;
                    }
                    offset_sum.Add(finished_string);
                    indicator.Add(LzIarray[i]);
                    finished_string += LzIarray[i].Length + 1;
                }
                if (temp[i].Count != 0) {
                    while (temp[i].Count > 0) {
                        var last = temp[i].Last(); temp[i].RemoveAt(temp[i].Count - 1);
                        indicator.Add(brackets[last[0]].Substring(1, 1) + last[1].ToString());
                        finished_string += 3;
                    }
                }
            }
        }

        public string GenerateIndicator() {
            if (indicatepoint.Count == 0 || step >= indicatepoint.Count) return "";
            int n = offset_sum[indicatepoint[step]];
            return new string(' ', n);
        }
    }






    List<List<DisplayedField>> World = new List<List<DisplayedField>>();//世界のすべて管理する配列。
    List<List<GameObject>> Edges = new List<List<GameObject>>();//世界同士を結ぶ辺を管理する配列。
    Field TestField;//フィールド情報を管理する構造体。

    InstructionArray instructionarray;

    void Start() 
    {
        //ステージ情報を受けとる(現在は仮のデータ)
        int H = 9;
        int W = 9;


        TestField = new Field(H,W);

        for (int i = 1; i <= H; i++){
            for (int j = 1; j <= W; j++){
                TestField.grid[i][j] = "...";
            }
        }
        
        //TestField.grid[6][1] = "B08";
        //TestField.grid[7][1] = "B05";
        //TestField.grid[6][2] = "B05";
        //TestField.grid[7][2] = "B08";
        //TestField.grid[6][3] = "W01";

        TestField.grid[6][1] = "B04";
        TestField.grid[6][2] = "B04";
        TestField.grid[6][3] = "B04";
        TestField.grid[6][4] = "B04";
        TestField.grid[6][5] = "B04";
        TestField.grid[6][6] = "B04";
        TestField.grid[7][3] = "B04";



        

        //var S1 = new Field.Button();
        //S1.buttonpos = new int[]{6,3};
        //S1.disposable = true;
        //S1.doorswitch = true;
        //S1.doors.Add(new int[]{6,4});
        //S1.react_condition = (n) => n >= 55;
        //TestField.buttons.Add(S1);

        var T1 = new Field.Teleporter();
        T1.telpos = new List<int>{6,3};
        T1.dest = new List<int>{9,9};
        TestField.teleporters.Add(T1);
        
        //var T2 = new Field.Teleporter();
        //T2.telpos = new List<int>{9,9};
        //T2.dest = new List<int>{6,3};
        //TestField.teleporters.Add(T2);

        //instructionarray = new InstructionArray(new List<string>{"Dinf", "Rinf", "Uinf", "Linf"}, new List<List<int>>{new List<int>{0,3,10}});
        //instructionarray.IndicatorInit();//操作列インジケーターを初期化

        var vf = new List<Field>{TestField};

        
        //初期盤面を生成
        World.Add(new List<DisplayedField>{});
        World[0].Add(new DisplayedField(new List<float>{0f,0f}, stagePrefab, playerPrefab, new List<int>{3,1,1},numberdisplayprefab, new infint(1)));
                

        StartCoroutine(PlayerAnimation("Dinf", 0));

    }


    IEnumerator<WaitForSeconds> PlayerAnimation(string instructiontype, int idx){


        //ゴール判定をこの行でやる


        //操作1ステップが終了したかどうか
        List<bool> finished = new List<bool>(World.Last().Count());
        //var U = new List<DisplayedField>();//移動前のステージデータを保存する。
        var V = new List<DisplayedField>();//移動後のステージデータを保持する。

        //新しく盤面を重ねて生成し、後でそれを移動する。
        foreach (var df in World.Last()){
            finished.Add(false);
            var tempworld = new DisplayedField(df.fieldpos, stagePrefab, playerPrefab, df.players.FirstOrDefault().Key, numberdisplayprefab, df.stackcount, -3);
            tempworld.instructiondone = false;
            V.Add(tempworld);
        }

        

        //60ステップを愚直にシミュレーション
        float duration = 0.02f;
        var temp = (new List<GameObject>(), new List<Vector3>());
        for (int q = 0; q < 60; q++){
            temp.Item1.Clear();temp.Item2.Clear();//使用済みの配列は初期化
            bool all_finished = true;
            for(int i = 0; i < V.Count(); i++){
                all_finished &= finished[i];
                if (finished[i]){continue;}
                V[i].DisplayPlayerStack();
                var temp2 = V[i].UpdatePlayerPostion(instructiontype, q == 0, ref TestField);
                if (temp2.Item1.Count() == 0){
                    finished[i] = true;
                    continue;
                }
                foreach (var obj in temp2.Item1){temp.Item1.Add(obj);}
                foreach (var vec in temp2.Item2){temp.Item2.Add(vec);} 
            }

            if (all_finished){break;}
            
            for (int j = 0; j <= 20; j++){
                for (int k = 0; k < temp.Item1.Count(); k++){
                    var RelativeVector = temp.Item2[k] - temp.Item1[k].transform.localPosition;
                    temp.Item1[k].transform.localPosition += RelativeVector*0.3f;
                }
                yield return new WaitForSeconds(duration);
            }
            
            duration *= 0.96f;

            //ドア開閉処理を行う

        }

        //次の世界線に存在するプレイヤーをまとめる順序付き辞書
        var nextplayersdict = new SortedDictionary<List<int>, infint>(new ListComparer());

        //最終的な結果を表示する。
        for (int i = 0; i < V.Count(); i++){
            //もうすでに移動が終わってるなら
            if (finished[i]){
                foreach (var player in V[i].players){
                    if (!nextplayersdict.ContainsKey(player.Key)){
                        nextplayersdict[player.Key] = new infint(0);
                    }
                    nextplayersdict[player.Key] += player.Value*V[i].stackcount;
                }
                continue;
            }

            for (int q = 1; q <= 200; q++){
                V[i].UpdatePlayerPostion(instructiontype, q == 0, ref TestField);
            }

            foreach (var oldplayer in V[i].playerobject){
                Destroy(oldplayer);
            }
            V[i].playerobject.Clear();

            var temp4 = new SortedDictionary<List<int>, infint>(new ListComparer());
            foreach (var player in V[i].players){
                //分裂マスやワープマス上に残っているプレイヤーは消す。
                if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'B'){
                    continue;
                }
                if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'W'){
                    continue;
                }
                else{
                    if (!temp4.ContainsKey(player.Key)){
                        temp4[player.Key] = new infint(0);
                    }
                    temp4[player.Key] += (player.Value.isinf || player.Value.val > 10) ? new infint(0,true) : player.Value*V[i].stackcount;
                    if (!nextplayersdict.ContainsKey(player.Key)){
                        nextplayersdict[player.Key] = new infint(0);
                    }
                    nextplayersdict[player.Key] += (player.Value.isinf || player.Value.val > 10) ? new infint(0,true) : player.Value*V[i].stackcount;
                    var currp = Instantiate(playerPrefab, V[i].fieldobject.transform);
                    currp.transform.localPosition = new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f);
                    V[i].playerobject.Add(currp);
                }
            }
            V[i].players = temp4;
            V[i].DisplayPlayerStack();
        }

        
        yield return new WaitForSeconds(0.5f);


        var nextplayerslist = new List<(int, int, int, infint)>();//辞書を配列に変換
        var W = new List<List<DisplayedField>>();

        var movingfield = new List<Transform>();//動かすべきフィールドのtransformを格納しておく
        var fielddestination = new List<(Vector3, Vector3)>();//フィールドの移動元と移動先を対応させた配列


        foreach (var player in nextplayersdict){
            nextplayerslist.Add((player.Key[0], player.Key[1], player.Key[2], player.Value));
        }

        //全世界の全プレイヤーを走査し、フィールドの移動元及び移動先を記録する。
        for (int i = 0; i < V.Count(); i++){
            W.Add(new List<DisplayedField>());
            foreach (var player in V[i].players){
                W[i].Add(new DisplayedField(V[i].fieldpos, stagePrefab, playerPrefab, player.Key, numberdisplayprefab, player.Value * V[i].stackcount, -3.0f));
                movingfield.Add(W[i].Last().fieldobject.transform);
                
                int Left = -1;
                int Right = nextplayerslist.Count()-1;

                while (Right - Left >= 2){
                    int mid = (Left+Right)/2;
                    if (nextplayerslist[mid].Item1 < player.Key[0]){
                        Left = mid;
                    }
                    else if (nextplayerslist[mid].Item1 > player.Key[0]){
                        Right = mid;
                    }
                    else if (nextplayerslist[mid].Item2 < player.Key[1]){
                        Left = mid;
                    }
                    else if (nextplayerslist[mid].Item2 > player.Key[1]){
                        Right = mid;
                    }
                    else if (nextplayerslist[mid].Item3 < player.Key[2]){
                        Left = mid;
                    }
                    else if (nextplayerslist[mid].Item3 > player.Key[2]){
                        Right = mid;
                    }
                    else{
                        Right = mid;
                    }
                }

                fielddestination.Add((new Vector3(V[i].fieldpos[0], V[i].fieldpos[1], -3.0f), new Vector3((idx+1)*18, Right*11 - 5.5f*(nextplayerslist.Count()-1), -3.0f)));
            }
            V[i].DeleteField();
        }

        

        //フィールドを移動する。
        for (int i = 1; i <= 100; i++){
            float t = (float)((0.5+0.5*Mathf.Sign(50.5f-i))*0.5f*Mathf.Pow(2*i/100.0f, 2) + (0.5+0.5*Mathf.Sign(i-50.5f))*(1.0f-0.5f*Mathf.Pow(2-2*i/100.0f, 2)));
            for (int j = 0; j < fielddestination.Count(); j++){
                movingfield[j].position = (1.0f-t)*fielddestination[j].Item1 + t*fielddestination[j].Item2;
            }
            yield return new WaitForSeconds(0.005f);
        }

        for (int i = 0; i < fielddestination.Count(); i++){
            fielddestination[i] = (new Vector3(fielddestination[i].Item1.x+4.5f, fielddestination[i].Item1.y, 1f), new Vector3(fielddestination[i].Item2.x-4.5f, fielddestination[i].Item2.y, 1f));
        }

        //辺を伸ばす
        var Edgetransform = new List<Transform>();
        var EdgeMaxLength = new List<float>();
        for (int i = 0; i <= 50; i++){
            if (i == 0){
                for (int j = 0; j < fielddestination.Count(); j++){
                    var tempedge = Instantiate(edgeobject, fielddestination[j].Item1, Quaternion.Euler(0,0, 180/Mathf.PI*Mathf.Atan2(fielddestination[j].Item2.y-fielddestination[j].Item1.y, fielddestination[j].Item2.x-fielddestination[j].Item1.x)));
                    Edgetransform.Add(tempedge.transform);
                    EdgeMaxLength.Add(math.sqrt(Mathf.Pow(fielddestination[j].Item2.y-fielddestination[j].Item1.y,2)+Mathf.Pow(fielddestination[j].Item2.x-fielddestination[j].Item1.x,2)));
                }
                continue;
            }
            float t = (float)((0.5+0.5*Mathf.Sign(25.5f-i))*0.5f*Mathf.Pow(2*i/50.0f, 2) + (0.5+0.5*Mathf.Sign(i-25.5f))*(1.0f-0.5f*Mathf.Pow(2-2*i/50.0f, 2)));
            for (int j = 0; j < fielddestination.Count(); j++){
                Edgetransform[j].position = (1.0f-0.5f*t)*fielddestination[j].Item1 + 0.5f*t*fielddestination[j].Item2;
                Edgetransform[j].localScale = new Vector3(t*EdgeMaxLength[j], 0.25f, 0.25f);
            }
            yield return new WaitForSeconds(0.005f);
        }



        foreach (var dfv in W){
            foreach (var df in dfv){
                df.DeleteField();
            }
        }
        W.Clear();

        World.Add(new List<DisplayedField>());
        for (int i = 0; i < nextplayerslist.Count(); i++){
            World.Last().Add(new DisplayedField(new List<float>{(idx+1)*18f, i*11f - 5.5f*(nextplayersdict.Count()-1)}, stagePrefab, playerPrefab, new List<int>{nextplayerslist[i].Item1, nextplayerslist[i].Item2, nextplayerslist[i].Item3}, numberdisplayprefab, nextplayerslist[i].Item4, 0));
        }




        //for (int q = 0; q < 10; q++){
        //    var result = DS.UpdatePlayerPostion("Dinf", true, ref F);
        //    var prev = result.Item1;
        //    var destinations = result.Item2;
        //    for (int i = 0; i <= 20; i++){   
        //        for (int j = 0; j < prev.Count(); j++){
        //            Vector3 RelativeVector = destinations[j] - prev[j].GetComponent<Transform>().transform.localPosition;
        //            prev[j].GetComponent<Transform>().localPosition += RelativeVector*0.3f;
        //        }
        //        yield return new WaitForSeconds(0.02f);
        //    }
        //}
        if (idx==0){
            StartCoroutine(PlayerAnimation("Rinf", 1));
        }
    }

}