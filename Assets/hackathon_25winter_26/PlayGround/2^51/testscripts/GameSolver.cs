using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;



public class GameSolver : MonoBehaviour
{

    [SerializeField, Tooltip("ステージデータを作成する関数")]
    StageConverter SConv;

    [SerializeField, Tooltip("ステージを表すオブジェクト")]
    public GameObject stagePrefab;

    [SerializeField, Tooltip("プレイヤーを表すオブジェクト")]
    public GameObject playerPrefab;

    [SerializeField, Tooltip("数字を表示するオブジェクト")]
    public GameObject numberdisplayprefab;
    [SerializeField, Tooltip("世界のスタック数を表示するオブジェクト")]
    public GameObject worldstackdisplayer;

    [SerializeField, Tooltip("辺を表すオブジェクト")]
    public GameObject edgeobject;

    [SerializeField, Tooltip("インジケーター用フレームに付いてる構造体")]
    public DisplayIarray IarrayFrame;

    [SerializeField, Tooltip("インジケーター自体についてる構造体")]
    public InstructionIndicator Iind;

    [SerializeField, Tooltip("動作速度")]
    public float speed = 1.0f;

    [SerializeField, Tooltip("壁")]
    public GameObject wallobject;

    [SerializeField, Tooltip("分裂")]
    public GameObject[] dupeobject;

    [SerializeField, Tooltip("ワープ")]
    public GameObject[] teleporterobject;

    [SerializeField, Tooltip("ドア")]
    public GameObject[] doorobject;

    [SerializeField, Tooltip("スイッチ")]
    public GameObject[] buttons;
    [SerializeField, Tooltip("ゴールマス")]
    public GameObject goalobject;

    public AudioClip[] soundeffects;
    
    public Display_AC dac;
    public Display_WA dwa;
    public Display_TLE dtle;

    private AudioSource aass;

    public CameraPan cpn;

    (int, bool, long, long) goalcondition;
    //第一成分が0なら、summit
    //第一成分が1なら、全プレイヤーがゴールにいる
    //第一成分が2なら、次の成分を参照
    //第二成分は、ゴール条件がぴったりかどうか
    //第三成分は、ゴール条件判定に使う値
    //第四成分は、ゴール条件を満たしているゴールがいくつ必要か

    private (GameObject, GameObject[], GameObject[], GameObject[], GameObject[], GameObject) textures;//{壁, 分裂, ワープ, ドア, ボタン, ゴールマス}
    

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
        public infint(infint c){
            val = c.val;
            isinf = c.isinf;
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
            public List<int> buttonpos; // {r,c}
            public bool disposable = true;
            public bool doorswitch = false;
            public List<List<int>> doors = new List<List<int>>();
            public long lowerlimit = 1;//反応するのに必要な人数
            public bool perfectmatch = false;//ちょうどその人数必要か？
            public bool setstep = false;
        }

        public class Teleporter {
            public List<int> telpos; // {r,c}
            public List<int> dest;   // {r,c}
            public int warpholeid;//1,2,3...
        }

        public List<Button> buttons = new List<Button>();
        public List<Teleporter> teleporters = new List<Teleporter>();
        public List<List<int>> doors = new List<List<int>>();

        public List<List<int>> goalpos = new List<List<int>>();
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
                buttonpos = b.buttonpos.ToList(),
                disposable = b.disposable,
                doorswitch = b.doorswitch,
                doors = b.doors.Select(d => d.ToList()).ToList(),
                lowerlimit = b.lowerlimit,
                perfectmatch = b.perfectmatch,
                setstep = b.setstep
            }).ToList();
            teleporters = other.teleporters.Select(t => new Teleporter { telpos = t.telpos.ToList(), dest = t.dest.ToList(), warpholeid = t.warpholeid }).ToList();
            doors = other.doors.ToList();
            goalpos = other.goalpos.ToList();
        }
    }


    /// <summary>
    /// 表示中のフィールドを1つずつ個別に管理するクラス
    /// </summary>
    public class DisplayedField{
        public List<float> fieldpos;//フィールドの中心座標
        public GameObject fieldobject;//フィールドオブジェクト
        public GameObject numberobject;//数字を描画するためのオブジェクト。世界のスタック数を表示するためのオブジェクトとしても使っている。
        public GameObject playerobject;
        public List<GameObject> playerobjects = new List<GameObject>();//現在描画されているプレイヤーオブジェクトのリスト。最初は何もない
        public List<GameObject> displayednumbers;//現在描画されているスタック数の数字
        //public List<List<GameObject>> displayedtextures;//現在描画されているギミック(壁、ボタンなど)
        public SortedDictionary<List<int>, infint> players;//プレイヤーの座標(List<int>の第三成分はプレイヤーが一度に動けるマス数)と、その座標に何人いるか
        public bool instructiondone = true;//操作列による操作が完了したかどうか
        public infint stackcount;//現在の世界のスタック数

        public float Zoffset = 0f;//フィールドオブジェクトのZ座標オフセット

        public DisplayedField(ref Field F, List<float> fieldpos, GameObject fieldobject, GameObject playerobject, List<int> playerpos, GameObject numberobject, GameObject wstackdisplayer, ref (GameObject, GameObject[], GameObject[], GameObject[], GameObject[], GameObject) textures, infint stackcount, float Zoffset = 0f){
            this.fieldpos = fieldpos;
            this.fieldobject = Instantiate(fieldobject, new Vector3(fieldpos[0], fieldpos[1], Zoffset), Quaternion.identity);
            this.numberobject = numberobject;
            this.displayednumbers = new List<GameObject>();
            DisplayNumber(stackcount, ref this.fieldobject, 5, -4, true);
            var wstkdobj = Instantiate(wstackdisplayer, this.fieldobject.transform);
            wstkdobj.transform.localPosition = new Vector3(5,-4, 0);
            this.playerobject = playerobject;
            var playerinit = Instantiate(playerobject, this.fieldobject.transform);
            playerinit.transform.localPosition = new Vector3(playerpos[1]-5, -playerpos[0]+5, -0.5f);
            if (playerpos[2] == -1){playerinit.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
            playerobjects.Add(playerinit);
            this.players = new SortedDictionary<List<int>, infint>(new ListComparer()){ { playerpos, new infint(1) } };
            this.stackcount = stackcount;
            this.Zoffset = Zoffset;

            //壁やスイッチなどを置く
            //texturesは{壁, 分裂, ワープ, ドア, ボタン, ゴール}
            //displayedtextures = new List<List<GameObject>>();
            //displayedtextures.Add(new List<GameObject>());
            for (int i = 1; i <= 9; i++){
                //displayedtextures.Add(new List<GameObject>());
                //displayedtextures.Last().Add(null);
                for (int j = 1; j <= 9; j++){
                    if (F.grid[i][j] == "###"){
                        var temptx = Instantiate(textures.Item1, this.fieldobject.transform);
                        temptx.transform.localPosition = new Vector3(j-5, -i+5, -0.25f);
                        //displayedtextures[i].Add(temptx);
                    }
                    else if (F.grid[i][j][0] == 'B'){
                        var temptx = Instantiate(textures.Item2[F.grid[i][j][2] - '0'], this.fieldobject.transform);
                        temptx.transform.localPosition = new Vector3(j-5, -i+5, -0.25f);
                        //displayedtextures[i].Add(temptx);
                    }
                    else{
                        //displayedtextures[i].Add(null);
                    }
                }
            }

            foreach (var warphole in F.teleporters){
                var temptx = Instantiate(textures.Item3[0], this.fieldobject.transform);
                var displayedid = Instantiate(numberobject, temptx.transform);
                var tempcomp = displayedid.GetComponent<TextMeshPro>();
                tempcomp.text = warphole.warpholeid.ToString();
                tempcomp.color = Color.white;
                temptx.transform.localPosition = new Vector3(warphole.telpos[1]-5, -warphole.telpos[0]+5, -0.02f);
                //displayedtextures[warphole.telpos[0]][warphole.telpos[1]] = temptx;
                var temptx2 = Instantiate(textures.Item3[1], this.fieldobject.transform);
                var displayedid2 = Instantiate(numberobject, temptx2.transform);
                var tempcomp2 = displayedid2.GetComponent<TextMeshPro>();
                tempcomp2.text = warphole.warpholeid.ToString();
                tempcomp2.color = Color.black;
                temptx2.transform.localPosition = new Vector3(warphole.dest[1]-5, -warphole.dest[0]+5, -0.02f);
                //displayedtextures[warphole.dest[0]][warphole.dest[1]] = temptx2;
            }

            foreach (var door in F.doors){
                var temptx = Instantiate(textures.Item4[F.grid[door[0]][door[1]][2]-'0'], this.fieldobject.transform);
                temptx.transform.localPosition = new Vector3(door[1]-5, -door[0]+5, -0.25f);
                //displayedtextures[door[0]][door[1]] = temptx;
            }

            foreach (var b in F.buttons){
                var temptx = Instantiate(textures.Item5[F.grid[b.buttonpos[0]][b.buttonpos[1]][2] - '0'], this.fieldobject.transform);
                var displayednum = Instantiate(numberobject, temptx.transform);
                if (b.setstep)
                {
                    var conditiondisplayer = Instantiate(textures.Item5[b.perfectmatch ? 0 : 1], temptx.transform);
                    conditiondisplayer.transform.localPosition = new Vector3(-1f/3f, 1f/3f, -0.02f);
                    conditiondisplayer.transform.localScale = new Vector3(1f/3f, 1f/3f, 1f);
                }
                displayednum.transform.localPosition = new Vector3(0,0,-0.02f);
                var tempcomp = displayednum.GetComponent<TextMeshPro>();
                tempcomp.text = b.lowerlimit.ToString();
                tempcomp.color = Color.black;
                temptx.transform.localPosition = new Vector3(b.buttonpos[1]-5, -b.buttonpos[0]+5, -0.12f);
                //displayedtextures[b.buttonpos[0]][b.buttonpos[1]] = temptx;
            }

            foreach (var g in F.goalpos){
                var temptx = Instantiate(textures.Item6, this.fieldobject.transform);
                temptx.transform.localPosition = new Vector3(g[1]-5, -g[0]+5, -0.25f);
                //displayedtextures[g[0]][g[1]] = temptx;
            }
        }

        

        public void DeleteField(){
            Destroy(fieldobject);
        }

        public GameObject DisplayNumber(infint num, ref GameObject Parent, int posx = 0, int posy = 0, bool displayone = false){
            if (!displayone && num.val == 1 && !num.isinf){return null;}
            var temp = Instantiate(numberobject, Parent.transform);
            temp.transform.localPosition = new Vector3(posx, posy, -0.5f);
            temp.GetComponent<TextMeshPro>().text = num.isinf ? "∞" : num.val.ToString();
            displayednumbers.Add(temp);
            return temp;
        }

        

        public (List<GameObject>, List<(Vector3, Vector3)>) UpdatePlayerPostion(string instructiontype, bool firstmove, ref Field F, bool nonum = false){

            SortedDictionary<List<int>, infint> newplayers = new SortedDictionary<List<int>, infint>(new ListComparer());

            List<GameObject> movingplayers = new List<GameObject>();//移動するプレイヤーオブジェクト
            var destinatinons = new List<(Vector3, Vector3)>();//移動元,先の座標

            List<GameObject> tempplayerobjects = new List<GameObject>();//次のターンで消えるプレイヤーオブジェクトが消えないようにするために一時保存する

            if (instructiondone){
                foreach (var player in players){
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
                            var currp = Instantiate(playerobject, fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            if (!nonum && newpos[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                            if (!nonum){DisplayNumber(player.Value, ref currp);}
                            tempplayerobjects.Add(currp);
                            movingplayers.Add(currp);
                            destinatinons.Add((new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f), new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f)));
                        }

                    }
                    //プレイヤーがワープマスにいる場合の処理
                    else if (F.grid[player.Key[0]][player.Key[1]][0] == 'W'){
                        var newpos = new List<int>();
                        foreach (var teleporter in F.teleporters){
                            if (teleporter.telpos[0] == player.Key[0] && teleporter.telpos[1] == player.Key[1]){
                                newpos = teleporter.dest.ToList();
                                newpos.Add(player.Key[2]);
                                break;
                            }
                        }
                        if (!newplayers.ContainsKey(newpos)){
                            newplayers[newpos] = new infint(0);
                        }
                        newplayers[newpos] += player.Value;
                        var currp = Instantiate(playerobject, fieldobject.transform);
                        currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                        if (!nonum && newpos[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                        if (!nonum){DisplayNumber(player.Value, ref currp);}
                        tempplayerobjects.Add(currp);
                        movingplayers.Add(currp);
                        destinatinons.Add((new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f), new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f)));
                    }
                    //操作列による操作が完了している場合であって、現在位置に何もないなら、現在位置にプレイヤーを再描画するだけ
                    else{
                        if (!newplayers.ContainsKey(player.Key)){
                            newplayers[player.Key] = new infint(0);
                        }
                        newplayers[player.Key] += player.Value;
                        var currp = Instantiate(playerobject, fieldobject.transform);
                        currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                        if (!nonum && player.Key[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                        if (!nonum){DisplayNumber(player.Value, ref currp);}
                        tempplayerobjects.Add(currp);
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
                            var currp = Instantiate(playerobject, fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            if (!nonum && newpos[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                            if (!nonum){DisplayNumber(player.Value, ref currp);}
                            tempplayerobjects.Add(currp);
                            movingplayers.Add(currp);
                            destinatinons.Add((new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f), new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f)));
                        }
                        else{
                            if (!newplayers.ContainsKey(player.Key)){
                                newplayers[player.Key] = new infint(0);
                            }
                            newplayers[player.Key] += player.Value;
                            var currp = Instantiate(playerobject, fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            if (!nonum && player.Key[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                            if (!nonum){DisplayNumber(player.Value, ref currp);}
                            tempplayerobjects.Add(currp);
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
                            var currp = Instantiate(playerobject, fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            if (!nonum && newpos[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                            if (!nonum){DisplayNumber(player.Value, ref currp);}
                            movingplayers.Add(currp);
                            tempplayerobjects.Add(currp);
                            destinatinons.Add((new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f), new Vector3(newpos[1] - 5, -newpos[0] + 5, -0.5f)));
                        }
                        else{
                            if (!newplayers.ContainsKey(player.Key)){
                                newplayers[player.Key] = new infint(0);
                            }
                            newplayers[player.Key] += player.Value;
                            var currp = Instantiate(playerobject, fieldobject.transform);
                            currp.transform.localPosition = new Vector3(player.Key[1]-5, -player.Key[0]+5, -0.5f);
                            if (!nonum && player.Key[2] == -1){currp.GetComponent<SpriteRenderer>().color = new Color(1.0f,1.0f,0f/256f);}//反転してるなら明示
                            if (!nonum){DisplayNumber(player.Value, ref currp);}
                            tempplayerobjects.Add(currp);
                            instructiondone = true;
                        }
                    }
                }
            }
            
            players = newplayers;
            foreach (var oldplayer in playerobjects){
                Destroy(oldplayer);
            }
            playerobjects = tempplayerobjects;
            return (movingplayers, destinatinons);
        }

    }

    // grid valid check
    public static bool GridValid(int H, int W, Field F, int i, int j) {
        if (i < 1 || H-2 < i || j < 1 || W-2 < j) return false;
        var cell = F.grid[i][j];
        if (cell != "###" && cell[0] != 'D') return true;
        return false;
    }



    // InstructionArray translated minimally (constructor/unpack and indicator init)
    public class InstructionArray {
        public int step = 0;
        public List<int> indicatepoint = new List<int>();
        public List<int> offset_sum = new List<int>();//LzIarray上において、i文字目を指す文字が先頭から何文字目にあるか？
        public List<string> brackets = new List<string> {"()", "()", "()", "()", "()"};
        public List<string> Iarray = new List<string>();
        public List<string> LzIarray = new List<string>();
        public List<List<List<int>>> loopinfo = new List<List<List<int>>>();
        public List<string> indicator = new List<string>();

        public InstructionArray(List<string> LzI, List<List<int>> loops) {
            LzIarray = LzI.ToList();
            loops.Sort((a,b) => a[0] != b[0] ? a[0].CompareTo(b[0]) : a[1].CompareTo(b[1]));

            var temploopinfo = new List<Stack<List<int>>>();
            for (int i = 0; i < LzIarray.Count(); i++) temploopinfo.Add(new Stack<List<int>>());
            foreach (var lp in loops) temploopinfo[lp[0]].Push(new List<int> { lp[1], lp[2] });

            loopinfo = new List<List<List<int>>>();
            for (int i = 0; i < LzIarray.Count(); i++) loopinfo.Add(new List<List<int>>());
            for (int i = 0; i < LzIarray.Count(); i++) {
                foreach (var v in temploopinfo[i]) loopinfo[i].Add(v.ToList());
            }

            void extract(int left, int right) {
                for (int i = left; i <= right; i++) {
                    if (temploopinfo[i].Count() == 0) {
                        Iarray.Add(LzIarray[i]);
                        indicatepoint.Add(i);
                    } else {
                        var temp = temploopinfo[i].Pop();
                        for (int k = 0; k < temp[1]; k++) extract(i, temp[0]);
                        temploopinfo[i].Push(temp);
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
                    finished_string += 1;
                } else {
                    for (int j = 0; j < loopinfo[i].Count; j++) {
                        indicator.Add(brackets[nest_level].Substring(0, 1));
                        temp[loopinfo[i][j][0]].Add(new List<int> { nest_level, loopinfo[i][j][1] });
                        nest_level++;
                        finished_string += 1;
                    }
                    offset_sum.Add(finished_string);
                    indicator.Add(LzIarray[i]);
                    finished_string += 1;
                }
                if (temp[i].Count != 0) {
                    while (temp[i].Count > 0) {
                        var last = temp[i].Last(); temp[i].RemoveAt(temp[i].Count - 1);
                        indicator.Add(brackets[last[0]].Substring(1, 1) + last[1].ToString());
                        finished_string += 1;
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
    List<Field> FieldStack = new List<Field>();//世界の状態をスタックとして管理する配列。
    List<List<GameObject>> Edges = new List<List<GameObject>>();//世界同士を結ぶ辺を管理する配列。
    Field TestField;//フィールド情報を管理する構造体。
    InstructionArray instructionarray;//操作列を管理する構造体


    public bool judgegoal(ref (int,bool,long,long) gc, ref SortedDictionary<List<int>, infint> playerspos, ref SortedDictionary<List<int>, infint> playersposanddir){
        if (gc.Item1 == 0){
            return playersposanddir.Count() == 1;
        }
        else if (gc.Item1 == 1){
            bool allingoal = true;
            foreach(var ppos in playerspos){
                if (TestField.grid[ppos.Key[0]][ppos.Key[1]] != "GGG"){
                    allingoal = false;
                }
            }
            return allingoal;
        }
        else{
            int okcount = 0;
            foreach (var gp in TestField.goalpos){
                if (!playerspos.ContainsKey(gp)){continue;}
                var tempnum = playerspos[gp];
                if ((gc.Item2 && tempnum.val == gc.Item3) || (!gc.Item2 && (tempnum.isinf || tempnum.val >= gc.Item3))){
                    okcount++;
                }
            }
            return okcount >= gc.Item4;
        }
    }

    void Start(){


        textures = (wallobject, dupeobject, teleporterobject, doorobject, buttons, goalobject);


        //ステージ情報を受けとる(現在は仮のデータ)
        int H = 9;
        int W = 9;



        TestField = new Field(H,W);

        aass = GetComponent<AudioSource>();

        var players_init = SConv.Convert(ref TestField);

        FieldStack.Add(new Field(TestField));

        var indicator_and_goalcondition = SConv.GenerateIndicatorandLoop();
        goalcondition = indicator_and_goalcondition.Item3;


        instructionarray = new InstructionArray(indicator_and_goalcondition.Item1, indicator_and_goalcondition.Item2);
        instructionarray.IndicatorInit();//操作列インジケーターを初期化

        IarrayFrame.PlaceIarray(instructionarray.indicator);
        Iind.transform.localPosition = new Vector3(-830f+instructionarray.offset_sum[instructionarray.indicatepoint[0]]*96f, Iind.transform.localPosition.y, Iind.transform.localPosition.z);
        

        
        //初期盤面を生成
        World.Add(new List<DisplayedField>{});
        float yposoffset = -5.5f*(players_init.Count()-1);
        foreach (var ip in players_init){
            World[0].Add(new DisplayedField(ref TestField, new List<float>{0f,yposoffset}, stagePrefab, playerPrefab, ip, numberdisplayprefab, worldstackdisplayer, ref textures, new infint(1)));
            yposoffset += 11f;
        }
        cpn.camerasize = 1f+0.75f*(9+11*(players_init.Count()-1));

            
        Edges.Add(new List<GameObject>());//辺の0番目を空配列にしておく

        //StartCoroutine(PlayerAnimation("Dinf", 0));

    }

    public bool interrupted = true;//中断されているか(基本的に常にtrue)
    public bool automoving = false;//自動操作中か
    public bool moving = false;//現在操作列の消費中かどうか

    public bool judge_finished = false;//ジャッジが終わったか



    public void AutoMoving(){
        if (moving || automoving || judge_finished){return;}
        if (instructionarray.step >= instructionarray.Iarray.Count()){return;}
        aass.PlayOneShot(soundeffects[5]);
        automoving = true;
        moving = true;
        interrupted = false;
        StartCoroutine(PlayerAnimation(instructionarray.Iarray[instructionarray.step], instructionarray.step, true));
    }
    public void NextStep(){
        if (moving || judge_finished){return;}
        if (instructionarray.step >= instructionarray.Iarray.Count()){return;}
        aass.PlayOneShot(soundeffects[5]);
        moving = true;
        StartCoroutine(PlayerAnimation(instructionarray.Iarray[instructionarray.step], instructionarray.step));
    }
    public void Undo(){
        if (moving || judge_finished){return;}
        if (instructionarray.step == 0){return;}
        aass.PlayOneShot(soundeffects[5]);
        foreach (var df in World.Last()){
            df.DeleteField();
        }
        foreach (var e in Edges.Last()){
            Destroy(e);
        }
        Edges.RemoveAt(Edges.Count()-1);
        World.RemoveAt(World.Count()-1);
        FieldStack.RemoveAt(FieldStack.Count()-1);
        TestField = new Field(FieldStack.Last());
        instructionarray.step--;
        cpn.traQer.x = instructionarray.step*18f;
        cpn.camerasize = (9f+11f*(World.Last().Count()-1))/1.5f;
        Iind.MoveFromTo(-830f+instructionarray.offset_sum[instructionarray.indicatepoint[instructionarray.step]]*96f);
    }
    public void ForceStop(){
        if (judge_finished){return;}
        aass.PlayOneShot(soundeffects[5]);
        interrupted = true;
    }


    IEnumerator PlayerAnimation(string instructiontype, int idx, bool autoplaying = false){

        //操作1ステップが終了したかどうか
        List<bool> finished = new List<bool>(World.Last().Count());
        //var U = new List<DisplayedField>();//移動前のステージデータを保存する。
        var V = new List<DisplayedField>();//移動後のステージデータを保持する。

        //新しく盤面を重ねて生成し、後でそれを移動する。
        foreach (var df in World.Last()){
            finished.Add(false);
            var tempworld = new DisplayedField(ref TestField, df.fieldpos, stagePrefab, playerPrefab, df.players.FirstOrDefault().Key, numberdisplayprefab, worldstackdisplayer, ref textures, df.stackcount, -3);
            tempworld.instructiondone = false;
            V.Add(tempworld);
        }

        

        //32ステップをシミュレーション
        float duration = 0.01f;
        var temp = (new List<Transform>(), new List<(Vector3, Vector3)>());
        for (int q = 0; q < 32; q++){
            temp.Item1.Clear();temp.Item2.Clear();//使用済みの配列は初期化
            bool all_finished = true;
            for(int i = 0; i < V.Count(); i++){
                if (finished[i]){continue;}
                var temp2 = V[i].UpdatePlayerPostion(instructiontype, q == 0, ref TestField);
                if (temp2.Item1.Count() == 0){
                    finished[i] = true;
                    continue;
                }
                all_finished &= finished[i];
                foreach (var vec in temp2.Item2){temp.Item2.Add(vec);}
                foreach (var obj in temp2.Item1){temp.Item1.Add(obj.transform);}
            }

            if (all_finished){break;}

            Iind.PopIndicator();//色を少し変化させる

            aass.PlayOneShot(soundeffects[6]);



            for (int j = 0; j <= 20/speed; j++){
                //float t = (0.5f+0.5f*Mathf.Sign(10f/speed+0.00001f-j))*0.5f*Mathf.Pow(speed*2f*j/20f, 4f) + (0.5f+0.5f*Mathf.Sign(j-0.00001f-10f/speed))*(1.0f-0.5f*Mathf.Pow(2f-speed*2f*j/20f, 4f));
                float t = 3*j*speed/20f-3*Mathf.Pow(j*speed/20f, 2f)+Mathf.Pow(j*speed/20f, 3f);
                for (int k = 0; k < temp.Item1.Count(); k++){
                    temp.Item1[k].transform.localPosition = t*temp.Item2[k].Item2 + (1f-t)*temp.Item2[k].Item1;
                }
                yield return new WaitForSeconds(duration);
            }
            duration *= 0.9f;
        }

        var randomstring = new List<string>{"!","\"","#","$","%","&","'","*","x","y","^","\\","~"};

        bool infinity_generated = false;

        //∞っぽい演出を入れる
        for (int q = 0; q < 10; q++){
            temp.Item1.Clear();temp.Item2.Clear();//使用済みの配列は初期化
            bool all_finished = true;
            var tempchild = new List<TextMeshPro>();
            for(int i = 0; i < V.Count(); i++){
                all_finished &= finished[i];
                if (finished[i]){continue;}
                infinity_generated = true;
                var temp2 = V[i].UpdatePlayerPostion(instructiontype, false, ref TestField);
                if (temp2.Item1.Count() == 0){
                    finished[i] = true;
                    continue;
                }
                foreach (var obj in temp2.Item1){temp.Item1.Add(obj.transform);}
                foreach (var vec in temp2.Item2){temp.Item2.Add(vec);}
                foreach (var chi in V[i].playerobjects){if (chi.transform.childCount > 0){tempchild.Add(chi.transform.GetChild(0).GetComponent<TextMeshPro>());}}
            }

            if (all_finished){break;}

            
            
            aass.PlayOneShot(soundeffects[6]);

            for (int j = 0; j <= 20/speed; j++){
                float t = 3*j*speed/20f-3*Mathf.Pow(j*speed/20f, 2f)+Mathf.Pow(j*speed/20f, 3f);
                for (int k = 0; k < temp.Item1.Count(); k++){
                    temp.Item1[k].transform.localPosition = t*temp.Item2[k].Item2 + (1f-t)*temp.Item2[k].Item1;
                }
                yield return new WaitForSeconds(duration);
                if (j%5 != 0){continue;}
                for (int k = 0; k < tempchild.Count(); k++){
                    var tempstr = "";
                    tempstr += randomstring[UnityEngine.Random.Range(0,13)];
                    tempstr += randomstring[UnityEngine.Random.Range(0,13)];
                    tempstr += randomstring[UnityEngine.Random.Range(0,13)];
                    tempstr += randomstring[UnityEngine.Random.Range(0,13)];
                    tempchild[k].text = tempstr;
                }
            }
            duration *= 0.5f;
        }




        //次の世界線に存在するプレイヤーをまとめる順序付き辞書
        var nextplayersdict = new SortedDictionary<List<int>, infint>(new ListComparer());
        var nextplayerspositiondict = new SortedDictionary<List<int>, infint>(new ListComparer());



        var used = new List<List<List<bool>>>();//BFS用の配列
        for (int i = 0; i <= 10; i++)
        {
            used.Add(new List<List<bool>>());
            for (int j = 0; j <= 10; j++)
            {
                used[i].Add(new List<bool>{false,false});
            }
        }
        //最終的な結果を表示する。
        for (int i = 0; i < V.Count(); i++){
            if (finished[i]){
                foreach (var player in V[i].players){
                    var temppos = player.Key.ToList();
                    temppos.RemoveAt(2);
                    if (!nextplayerspositiondict.ContainsKey(temppos)){
                        nextplayerspositiondict[temppos] = new infint(0);
                    }
                    nextplayerspositiondict[temppos] += player.Value*V[i].stackcount;
                }
                continue;
            }



            foreach (var oldplayer in V[i].playerobjects){
                Destroy(oldplayer);
            }
            V[i].playerobjects.Clear();

            var temp4 = new SortedDictionary<List<int>, infint>(new ListComparer());//次のターンにおけるプレイヤーの集合

            Queue<List<int>> Q = new Queue<List<int>>();
            foreach (var player in V[i].players)
            {
                if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'B')
                {
                    Q.Enqueue(player.Key);
                    used[player.Key[0]][player.Key[1]][player.Key[2] == 1 ? 1 : 0] = true;
                }
            }

            while (Q.Count() > 0)
            {
                var now = Q.Dequeue();
                if (TestField.grid[now[0]][now[1]][0] == 'B')//分裂マス上にいるなら
                {
                    var temp7 = int.Parse(TestField.grid[now[0]][now[1]].Substring(1));
                    var directions = new List<List<int>>();
                    if (temp7 == 0) directions.Add(new List<int> { 0, 1 });//右
                    if (temp7 == 1) directions.Add(new List<int> { 1, 0 });//下
                    if (temp7 == 2) directions.Add(new List<int> { 0, -1 });//左
                    if (temp7 == 3) directions.Add(new List<int> { -1, 0 });//上
                    if (temp7 == 4)
                    {
                        directions.Add(new List<int> { 0, 1 });//右
                        directions.Add(new List<int> { 1, 0 });//下
                    }
                    if (temp7 == 5)
                    {
                        directions.Add(new List<int> { 0, 1 });//右
                        directions.Add(new List<int> { 0, -1 });//左
                    }
                    if (temp7 == 6)
                    {
                        directions.Add(new List<int> { 0, 1 });//右
                        directions.Add(new List<int> { -1, 0 });//上
                    }
                    if (temp7 == 7)
                    {
                        directions.Add(new List<int> { 1, 0 });//下
                        directions.Add(new List<int> { 0, -1 });//左
                    }
                    if (temp7 == 8)
                    {
                        directions.Add(new List<int> { 1, 0 });//下
                        directions.Add(new List<int> { -1, 0 });//上
                    }
                    if (temp7 == 9)
                    {
                        directions.Add(new List<int> { 0, -1 });//左
                        directions.Add(new List<int> { -1, 0 });//上
                    }

                    foreach (var dir in directions)
                    {
                        var newpos = new List<int> { now[0] + dir[0], now[1] + dir[1], now[2] };
                        if (!used[newpos[0]][newpos[1]][newpos[2] == 1 ? 1 : 0])
                        {
                            Q.Enqueue(newpos);
                            used[newpos[0]][newpos[1]][newpos[2] == 1 ? 1 : 0] = true;
                        }
                    }
                }
                else if (TestField.grid[now[0]][now[1]][0] == 'W')
                {
                    var warppos = new List<int>();
                    foreach (var teleporter in TestField.teleporters)
                    {
                        if (teleporter.telpos[0] == now[0] && teleporter.telpos[1] == now[1])
                        {
                            warppos = teleporter.dest.ToList();
                            warppos.Add(now[2]);
                            break;
                        }
                    }
                    if (!used[warppos[0]][warppos[1]][warppos[2] == 1 ? 1 : 0])
                    {
                        Q.Enqueue(warppos);
                        used[warppos[0]][warppos[1]][warppos[2] == 1 ? 1 : 0] = true;
                    }
                }
            }


            foreach (var player in V[i].players)
            {
                //分裂マスやワープマス上に残っているプレイヤーは消す。
                if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'B' || TestField.grid[player.Key[0]][player.Key[1]][0] == 'W')
                {
                    continue;
                }
                if (!used[player.Key[0]][player.Key[1]][player.Key[2] == 1 ? 1 : 0])
                {
                    if (!temp4.ContainsKey(player.Key))
                    {
                        temp4[player.Key] = new infint(0);
                    }
                    temp4[player.Key] += player.Value;
                    var temppos = player.Key.ToList();
                    temppos.RemoveAt(2);
                    if (!nextplayerspositiondict.ContainsKey(temppos))
                    {
                        nextplayerspositiondict[temppos] = new infint(0);
                    }
                    nextplayerspositiondict[temppos] += player.Value * V[i].stackcount;
                    V[i].DisplayNumber(player.Value, ref V[i].fieldobject, player.Key[1]-5, -player.Key[0]+5);//数字を表示
                    var currp = Instantiate(playerPrefab, V[i].fieldobject.transform);
                    currp.transform.localPosition = new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f);
                    V[i].playerobjects.Add(currp);
                }
                else
                {
                    temp4[player.Key] = new infint(0,true);
                    var temppos = player.Key.ToList();
                    temppos.RemoveAt(2);
                    nextplayerspositiondict[temppos] = new infint(0, true);
                    V[i].DisplayNumber(new infint(0,true), ref V[i].fieldobject, player.Key[1]-5, -player.Key[0]+5);//数字を表示
                    var currp = Instantiate(playerPrefab, V[i].fieldobject.transform);
                    currp.transform.localPosition = new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f);
                    V[i].playerobjects.Add(currp);
                }
            }
            V[i].players = temp4;

            //usedを初期化
            for (int a = 0; a <= 10; a++)
            {
                for (int b = 0; b <= 10; b++)
                {
                    used[a][b][0] = false;
                    used[a][b][1] = false;
                }
            }

                


                //分裂マスやワープマス上に残っているプレイヤーは消す。
                //if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'B'){
                //    continue;
                //}
                //if (TestField.grid[player.Key[0]][player.Key[1]][0] == 'W'){
                //    continue;
                //}
                //else{
                //    if (!temp4.ContainsKey(player.Key)){
                //        temp4[player.Key] = new infint(0);
                //    }
                //    temp4[player.Key] += (player.Value.isinf || player.Value.val > 10) ? new infint(0,true) : player.Value*V[i].stackcount;
                //    var temppos = player.Key.ToList();
                //    temppos.RemoveAt(2);
                //    if (!nextplayerspositiondict.ContainsKey(temppos)){
                //        nextplayerspositiondict[temppos] = new infint(0);
                //    }
                //    nextplayerspositiondict[temppos] += (player.Value.isinf || player.Value.val > 10) ? new infint(0,true) : player.Value*V[i].stackcount;
                //    V[i].DisplayNumber((player.Value.isinf || player.Value.val > 10) ? new infint(0,true) : player.Value*V[i].stackcount, ref V[i].fieldobject, player.Key[1]-5, -player.Key[0]+5);//数字を表示
                //    var currp = Instantiate(playerPrefab, V[i].fieldobject.transform);
                //    currp.transform.localPosition = new Vector3(player.Key[1] - 5, -player.Key[0] + 5, -0.5f);
                //    V[i].playerobjects.Add(currp);
                //}
                //V[i].players = temp4;
        }

        //ドアを開け、反転ボタンを押す
        bool door_opened = false;//少なくとも一回のドアボタンが押されたか？
        var openeddoors = new List<List<int>>();//空いたドアを記録する
        var nextbuttons = new List<Field.Button>();//次のステップに引き継ぐボタンを記録する。
        foreach (var b in TestField.buttons){
            if (nextplayerspositiondict.ContainsKey(b.buttonpos)){
                if (!(b.perfectmatch && (b.lowerlimit == nextplayerspositiondict[b.buttonpos].val)) && !(!b.perfectmatch && (nextplayerspositiondict[b.buttonpos].isinf || b.lowerlimit <= nextplayerspositiondict[b.buttonpos].val))){
                    nextbuttons.Add(b);
                    continue;
                }

                door_opened = true;

                if (b.disposable){
                    TestField.grid[b.buttonpos[0]][b.buttonpos[1]] = "...";
                }
                else{
                    nextbuttons.Add(b);
                }
                if (b.doorswitch){
                    foreach(var dp in b.doors){
                        openeddoors.Add(dp);
                        TestField.grid[dp[0]][dp[1]] = "...";//ドアを開け、空きマスにする

                    }
                }
                if (b.setstep){
                    var temp5 = new List<int>{b.buttonpos[0], b.buttonpos[1], 1};
                    var temp6 = new List<int>{b.buttonpos[0], b.buttonpos[1], -1};
                    for (int i = 0; i < V.Count(); i++){
                        if (V[i].players.ContainsKey(temp5)){
                            if (V[i].players.ContainsKey(temp6)){
                                var temp7 = new infint(V[i].players[temp5]);
                                V[i].players[temp5] = new infint(V[i].players[temp6]);
                                V[i].players[temp6] = temp7;
                            }
                            else{
                                V[i].players[temp6] = new infint(V[i].players[temp5]);
                                V[i].players.Remove(temp5);
                            }
                        }
                        else if (V[i].players.ContainsKey(temp6)){
                            V[i].players[temp5] = new infint(V[i].players[temp6]);
                            V[i].players.Remove(temp6);
                        }
                    }
                }
            }
            else{
                nextbuttons.Add(b);
            }
        }
        TestField.buttons = nextbuttons;
        //Debug.Log(TestField.doors.Count());
        foreach (var dp in openeddoors){
            TestField.doors.RemoveAll(x => x.SequenceEqual(dp));
        }
        //Debug.Log(TestField.doors.Count());
        

        //反転スイッチが押された後のプレイヤーを辞書にまとめる
        for (int i = 0; i < V.Count(); i++){
            foreach (var player in V[i].players){
                if (!nextplayersdict.ContainsKey(player.Key)){
                    nextplayersdict[player.Key] = new infint(0);
                }
                nextplayersdict[player.Key] += player.Value*V[i].stackcount;
            }
        }


        if (door_opened) aass.PlayOneShot(soundeffects[3]);//ドアが開いたなら音を鳴らす
        yield return new WaitForSeconds(0.5f/speed);



        var nextplayerslist = new List<(int, int, int, infint)>();//辞書を配列に変換
        var W = new List<GameObject>();

        var movingfield = new List<Transform>();//動かすべきフィールドのtransformを格納しておく
        var fielddestination = new List<(Vector3, Vector3)>();//フィールドの移動元と移動先を対応させた配列


        //dictをlistに変換
        foreach (var player in nextplayersdict){
            nextplayerslist.Add((player.Key[0], player.Key[1], player.Key[2], player.Value));
        }

        //全世界の全プレイヤーを走査し、フィールドの移動元及び移動先を記録する。
        for (int i = 0; i < V.Count(); i++){
            foreach (var player in V[i].players){
                W.Add(new DisplayedField(ref TestField, V[i].fieldpos, stagePrefab, playerPrefab, player.Key, numberdisplayprefab, worldstackdisplayer, ref textures, player.Value * V[i].stackcount, -3.0f).fieldobject);
                movingfield.Add(W.Last().transform);
                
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

        if (infinity_generated){aass.PlayOneShot(soundeffects[7]);}
        else{aass.PlayOneShot(soundeffects[4]);}

        float camerasize_now = cpn.cam.orthographicSize;
        float camerasize_target = (9f+11f*(nextplayerslist.Count()-1))/1.5f;

        //フィールドを移動する。
        for (int i = 1; i <= 50/speed; i++){
            float t = (float)((0.5+0.5*Mathf.Sign(25f/speed+0.00001f-i))*0.5f*Mathf.Pow(speed*2*i/50.0f, 2) + (0.5+0.5*Mathf.Sign(i-0.00001f-25f/speed))*(1.0f-0.5f*Mathf.Pow(2-speed*2*i/50.0f, 2)));
            for (int j = 0; j < fielddestination.Count(); j++){
                movingfield[j].position = (1.0f-t)*fielddestination[j].Item1 + t*fielddestination[j].Item2;
            }
            cpn.traQer.x = 18f*(instructionarray.step+t);
            cpn.camerasize = (1-t)*camerasize_now + t*camerasize_target;
            yield return new WaitForSeconds(0.005f/speed);
        }

        cpn.traQer.x = 18f*(instructionarray.step+1);
        for (int i = 0; i < 5; i++){//カメラサイズの最終調整
            cpn.camerasize += (camerasize_target-cpn.camerasize)*0.3f;
            yield return new WaitForSeconds(0.001f);
        }

        for (int i = 0; i < fielddestination.Count(); i++){
            fielddestination[i] = (new Vector3(fielddestination[i].Item1.x+4.25f, fielddestination[i].Item1.y, 1f), new Vector3(fielddestination[i].Item2.x-4.25f, fielddestination[i].Item2.y, 1f));
        }

        //辺を伸ばす
        var Edgetransform = new List<Transform>();
        var EdgeMaxLength = new List<float>();
        Edges.Add(new List<GameObject>());
        for (int i = 0; i <= 30f/speed; i++){
            if (i == 0){
                for (int j = 0; j < fielddestination.Count(); j++){
                    var tempedge = Instantiate(edgeobject, fielddestination[j].Item1, Quaternion.Euler(0,0, 180/Mathf.PI*Mathf.Atan2(fielddestination[j].Item2.y-fielddestination[j].Item1.y, fielddestination[j].Item2.x-fielddestination[j].Item1.x)));
                    Edgetransform.Add(tempedge.transform);
                    Edges.Last().Add(tempedge);
                    EdgeMaxLength.Add(math.sqrt(Mathf.Pow(fielddestination[j].Item2.y-fielddestination[j].Item1.y,2)+Mathf.Pow(fielddestination[j].Item2.x-fielddestination[j].Item1.x,2)));
                }
                continue;
            }
            float t = (float)((0.5+0.5*Mathf.Sign(15f/speed-i+0.00001f))*0.5f*Mathf.Pow(speed*2*i/30.0f, 2) + (0.5+0.5*Mathf.Sign(i-15f/speed-0.00001f))*(1.0f-0.5f*Mathf.Pow(2-speed*2*i/30.0f, 2)));
            for (int j = 0; j < fielddestination.Count(); j++){
                Edgetransform[j].position = (1.0f-0.5f*t)*fielddestination[j].Item1 + 0.5f*t*fielddestination[j].Item2;
                Edgetransform[j].localScale = new Vector3(t*EdgeMaxLength[j], 0.25f, 0.25f);
            }
            yield return new WaitForSeconds(0.005f/speed);
        }
        for (int i = 0; i < fielddestination.Count(); i++)//辺の長さを最終調整
        {
            Edgetransform[i].localScale = new Vector3(EdgeMaxLength[i], 0.25f, 0.25f);
        }


        //余分な世界を削除
        foreach (var dfobj in W){
            Destroy(dfobj);
        }

        //世界を追加する。
        World.Add(new List<DisplayedField>());
        for (int i = 0; i < nextplayerslist.Count(); i++){
            World.Last().Add(new DisplayedField(ref TestField, new List<float>{(idx+1)*18f, i*11f - 5.5f*(nextplayersdict.Count()-1)}, stagePrefab, playerPrefab, new List<int>{nextplayerslist[i].Item1, nextplayerslist[i].Item2, nextplayerslist[i].Item3}, numberdisplayprefab, worldstackdisplayer, ref textures, nextplayerslist[i].Item4, 0));
        }

        if (World.Count() > 99){
            //TLE
            moving = false;
            automoving = false;
            interrupted = true;
            judge_finished = true;
            aass.PlayOneShot(soundeffects[2]);
            Debug.Log("TLE");
            dtle.DisplayTLE();
            yield break;
        }
        

        if (judgegoal(ref goalcondition, ref nextplayerspositiondict, ref nextplayersdict)){
            Debug.Log(goalcondition.Item1);
            Debug.Log(goalcondition.Item2);
            Debug.Log(goalcondition.Item3);
            Debug.Log(goalcondition.Item4);

            //AC
            moving = false;
            automoving = false;
            interrupted = true;
            judge_finished = true;
            aass.PlayOneShot(soundeffects[0]);
            Debug.Log("AC");
            dac.DisplayAC();
            yield break;
        }

        
        instructionarray.step++;//操作が終わったため、次に進める。
        idx++;
        FieldStack.Add(new Field(TestField));


        if (idx == instructionarray.Iarray.Count()){
            //WA
            judge_finished = true;
            aass.PlayOneShot(soundeffects[1]);
            Debug.Log("WA");
            dwa.DisplayWA();
        }

        //次があるならそれに向かって移動
        if (idx < instructionarray.Iarray.Count()){
            Iind.MoveFromTo(-830f+instructionarray.offset_sum[instructionarray.indicatepoint[idx]]*96f);
        }


        //もし自動操作が有効ならば、最後に行き過ぎないようにしたうえで次の操作を開始する。
        if (autoplaying && !interrupted && (idx < instructionarray.Iarray.Count())){
            StartCoroutine(PlayerAnimation(instructionarray.Iarray[idx], idx, true));
        }
        else{
            moving = false;
            automoving = false;
            interrupted = true;
        }
    }

}