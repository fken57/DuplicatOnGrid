#include <iostream>
#include <vector>
#include <string>
#include <cmath>
#include <set>
#include <unordered_map>
#include <map>
#include <unordered_set>
#include <queue>
#include <algorithm>
#include <iomanip>
#include <cassert>
#include <functional>
#include <random>


using namespace std;
#define ll long long
#define MOD 998244353
#define ld long double
#define INF 2251799813685248
#define vall(A) A.begin(),A.end()
#define gridinput(vv,H,W) for (ll i = 0; i < H; i++){string T; cin >> T; for(ll j = 0; j < W; j++){vv[i][j] = {T[j]};}}
#define adjustedgridinput(vv,H,W) for (ll i = 1; i <= H; i++){string T; cin >> T; for(ll j = 1; j <= W; j++){vv[i][j] = {T[j-1]};}}
#define vin(A) for (ll i = 0, sz = A.size(); i < sz; i++){cin >> A[i];}
#define vout(A) for(ll i = 0, sz = A.size(); i < sz; i++){cout << A[i] << " \n"[i == sz-1];}
#define vsum(A) [&](const auto &vveecc){ll ssuumm = 0; for(auto &vvaalluuee : vveecc){ssuumm += vvaalluuee;} return ssuumm;}(A)
#define adjustedvin(A) for (ll i = 1, sz = A.size(); i < sz; i++){cin >> A[i];}
#define adjustedvout(A) for(ll i = 1, sz = A.size(); i < sz; i++){cout << A[i] << " \n"[i == sz-1];}
#define vout2d(A,H,W) for (ll i = 0; i < H; i++){for (ll j = 0; j < W; j++){cout << A[i][j] << " \n"[j==W-1];}}
#define encode(i,j) ((i)<<32)+j
#define decode(v,w) (w ? (v)%4294967296 : (v)>>32)
vector<ll> pow2ll{1,2,4,8,16,32,64,128,256,512,1024,2048,4096,8192,16384,32768,65536,131072,262144,524288,1048576,2097152,4194304,8388608,16777216,33554432,67108864,134217728,268435456,536870912,1073741824,2147483648,4294967296};
vector<ll> pow10ll{1,10,100,1000,10000,100000,1000000,10000000,100000000,1000000000,10000000000,100000000000,1000000000000,10000000000000,100000000000000,1000000000000000,10000000000000000,100000000000000000,1000000000000000000};
vector<ll> di{0,1,0,-1};
vector<ll> dj{1,0,-1,0};



/// @brief (1,1)と(H,W)を対角とするフィールドを扱う構造体
struct Field{
    /// @brief 盤面上に存在するプレイヤーの状態を記録する構造体
    struct PlayerCondition{
        ll r;//行
        ll c;//列
        ll mag = 1;//一回操作にかかる倍率(1と-1のみを取りうる)
        PlayerCondition(const ll &initr, const ll &initc): r(initr), c(initc){}
        PlayerCondition(const ll &initr, const ll &initc, const ll &initmag): r(initr), c(initc), mag(initmag){}
        //mapに入れるときのための演算子
        bool operator<(const PlayerCondition &c2) const {
            return tie(r,c,mag) < tie(c2.r, c2.c, c2.mag);
        }
    };

    /// @brief ボタンを扱う
    struct Button{
        vector<ll> buttonpos;//ボタンがどこにあるか？

        bool disposable = 1;//一回使うと消えるかどうか

        bool doorswitch = 0;//ドアスイッチとして使うかどうか
        vector<vector<ll>> doors;//対応するドア

        function<bool(ll)> react_condition;//ボタンの反応条件(世界のスタック数に関する条件)

        bool setstep = 0;//ステップ反転として使うか？
    };

    /// @brief ワープマスを扱う
    /// @attention 双方向ワープの場合、両方からの行き先を登録すること!!
    struct teleporter{
        vector<ll> telpos;//どこにあるか
        vector<ll> dest;//目的地
    };
    
    vector<Button> buttons;//フィールド上のボタンを管理

    vector<teleporter> teleporters;

    vector<vector<string>> grid;//盤面本体を保存する配列。

    map<PlayerCondition, ll> players;//どの状態のプレーヤーが、どれだけいるかを記録する連想配列。

    Field(const ll &H, const ll &W): grid(H+2, vector<string>(W+2, "###")){}
    Field(const vector<vector<string>> &grid_init): grid(grid_init){}
};

/// @brief 操作列を扱う構造体
struct InstructionArray{
    
    ll step = 0;//現在何回目の操作か
    vector<ll> indicatepoint;//あるステップにおいて、元の操作列のどこにいるか
    vector<ll> offset_sum;//ある操作列の前に何文字あるか？(空白は除く)
    vector<string> brackets{"()","{}","[]"};//使う括弧

    vector<string> Iarray;//操作列本体(Lz圧縮展開版)
    vector<string> LzIarray;//操作列本体(Lz圧縮されている)
    vector<vector<vector<ll>>> loopinfo;//ある地点iから始まるループがあるなら、それはどこまでであって、何回繰り返すものか

    vector<string> indicator;//操作列自体を表示するもの
    
    /// @brief 操作列を展開し、インジケーターに対応した形式に変換する
    /// @param LzI 操作列
    /// @param loops ループポイントを記録した配列。
    InstructionArray(const vector<string> &LzI, vector<vector<ll>> loops): LzIarray(LzI){
        
        sort(vall(loops), [&](const vector<ll> &a, const vector<ll> &b){if(a[0] < b[0]){return true;}else if(a[0] > b[0]){return false;}else{return a[1] > b[1];}});
        
        auto temploopinfo = vector<deque<vector<ll>>>(LzIarray.size());
        for (auto &lp : loops){
            temploopinfo[lp[0]].push_back({lp[1], lp[2]});
        }

        loopinfo = vector<vector<vector<ll>>>(LzIarray.size());
        for (ll i = 0; i < LzIarray.size(); i++){//保存する
            for (auto &v : temploopinfo[i]){
                loopinfo[i].push_back(v);
            }
        }

        function<void(ll,ll)> extract = [&](const ll &left, const ll &right){
            for (ll i = left; i <= right; i++){
                if (temploopinfo[i].empty()){
                    Iarray.push_back(LzIarray[i]);
                    indicatepoint.push_back(i);
                }
                else{
                    auto temp = temploopinfo[i].front();//今ここから開始するループのうち最も大きい範囲のものを処理
                    temploopinfo[i].pop_front();
                    for (ll k = 0; k < temp[1]; k++){
                        extract(i, temp[0]);
                    }
                    temploopinfo[i].push_front(temp);
                    i = temp[0];
                }
            }
        };
        extract(0,LzIarray.size()-1);
    }

    /// @brief インジケーターを初期化
    void indicator_init(){
        vector<vector<vector<ll>>> temp(LzIarray.size());
        ll nest_level = 0;
        ll finished_string = 0;
        for (ll i = 0; i < LzIarray.size(); i++){
            if (loopinfo[i].empty()){
                offset_sum.push_back(finished_string);
                indicator.push_back(LzIarray[i]);
                finished_string += LzIarray[i].size()+1;
            }
            else{
                for (ll j = 0; j < loopinfo[i].size(); j++){
                    indicator.push_back(brackets[nest_level].substr(0,1));
                    temp[loopinfo[i][j][0]].push_back({nest_level, loopinfo[i][j][1]});
                    nest_level++;
                    finished_string += 2;
                }
                offset_sum.push_back(finished_string);
                indicator.push_back(LzIarray[i]);
                finished_string += LzIarray[i].size()+1;
            }
            if (!temp[i].empty()){
                while(!temp[i].empty()){
                    indicator.push_back(brackets[temp[i].back()[0]].substr(1,1) + to_string(temp[i].back()[1]));
                    finished_string += 3;
                    temp[i].pop_back();
                }
            }
        }
    }

    /// @brief 現在指す位置を表示
    /// @return 
    string generate_indicator(){
        return [&](const ll &n){
            string s = "";
            for (ll i = 1; i <= n; i++){
                s += " ";
            }
            return s;
        }(offset_sum[indicatepoint[step]]);
    }
};


void DisplayField(const ll &H, const ll &W, const Field &A){
    cout << "\n\n\n\n\n\n";
    vector<vector<string>> B(H+2, vector<string>(A.players.size()*(W+2)+1 , "  "));
    for (ll i = 1; i <= H; i++){
        ll tempcnt = 0;
        for (auto &[c,d] : A.players){
            for (ll j = 1; j <= W; j++){
                B[i][tempcnt*(W+2)+j] = A.grid[i][j];
                if (c.r == i && c.c == j){
                    B[i][tempcnt*(W+2)+j] = "P";
                    B[i][tempcnt*(W+2)+j] += c.mag > 0 ? "++" : "--";
                }
            }
            if (i == H){
                string tempstr = to_string(d);
                B[i][tempcnt*(W+2)+W+1] = tempstr.insert(0,max(2-(int)tempstr.size(), 0), ' ');
            }
            tempcnt++;
        }
    }

    for (ll i = 1; i <= H; i++){
        for (ll j = 1; j <= A.players.size()*(W+2); j++){
            cout << B[i][j] << " \n"[j==A.players.size()*(W+2)];
        }
    }
    cout << "\n";
}

/// @brief グリッド上の移動先が有効か判定する。
bool gridvalid(const ll &H, const ll &W, const Field &F, const ll &i, const ll &j){
    if (i < 1 || H < i || j < 1 || W < j){
        return 0;
    }
    if (F.grid[i][j] != "###" && F.grid[i][j] != "Dcl"){
        return 1;
    }
    else{
        return 0;
    }
}

pair<Field, map<Field::PlayerCondition, vector<Field::PlayerCondition>>> MovePlayer(const Field &F, const string &instructiontype){
    Field G = F;
    map<Field::PlayerCondition, vector<Field::PlayerCondition>> I;
    G.players.clear();
    ll H = F.grid.size()-2;
    ll W = F.grid[0].size()-2;
    for (auto [c,d] : F.players){
        ll movecount = 0;
        auto nextc = c;
        if (instructiontype == "L"){
            if (gridvalid(H,W,F,nextc.r,nextc.c-nextc.mag)){
                nextc.c -= nextc.mag;
            }
        }
        if (instructiontype == "R"){
            if (gridvalid(H,W,F,nextc.r, nextc.c+nextc.mag)){
                nextc.c += nextc.mag;
            }
        }
        if (instructiontype == "U"){
            if (gridvalid(H,W,F,nextc.r-nextc.mag,nextc.c)){
                nextc.r -= nextc.mag;
            }
        }
        if (instructiontype == "D"){
            if (gridvalid(H,W,F,nextc.r+nextc.mag,nextc.c)){
                nextc.r += nextc.mag;
            }
        }
        if (instructiontype == "Linf"){
            while ((movecount == 0 || F.grid[nextc.r][nextc.c] == "...") && gridvalid(H,W,F,nextc.r,nextc.c-nextc.mag)){
                nextc.c -= nextc.mag;
                movecount++;
            }
        }
        if (instructiontype == "Rinf"){
            while ((movecount == 0 || F.grid[nextc.r][nextc.c] == "...") && gridvalid(H,W,F,nextc.r,nextc.c+nextc.mag)){
                nextc.c += nextc.mag;
                movecount++;
            }
        }
        if (instructiontype == "Uinf"){
            while ((movecount == 0 || F.grid[nextc.r][nextc.c] == "...") && gridvalid(H,W,F,nextc.r-nextc.mag,nextc.c)){
                nextc.r -= nextc.mag;
                movecount++;
            }
        }
        if (instructiontype == "Dinf"){
            while ((movecount == 0 || F.grid[nextc.r][nextc.c] == "...") && gridvalid(H,W,F,nextc.r+nextc.mag,nextc.c)){
                nextc.r += nextc.mag;
                movecount++;
            }
        }
        G.players[nextc] += d;
        I[c].push_back(nextc);
    }
    return make_pair(G,I);
}

Field PressButton(const Field &F){
    Field G = F;
    G.buttons.clear();
    for (const auto &b : F.buttons){

        bool button_discarded = 0;//ボタンが使用されて、消えたか

        for (auto [c,d] : F.players){
            if (c.r == b.buttonpos[0] && c.c == b.buttonpos[1] && b.react_condition(d)){//ボタン位置にプレイヤーがいるかつ反応条件が満たされているならば、
                if (b.disposable){button_discarded = 1;}
                if (b.doorswitch){
                    //対応するドアを開く
                    for (auto door : b.doors){
                        G.grid[door[0]][door[1]] = "...";
                    }
                }
                if (b.setstep){
                    auto nextc = c;
                    nextc.mag *= -1;
                    G.players.erase(c);
                    G.players[nextc] = d;
                }
            }
        }
        if (!button_discarded){
            G.buttons.push_back(b);//捨てられていないなら、それを次の世界にも追加
        }
        else{
            G.grid[b.buttonpos[0]][b.buttonpos[1]] = "...";//捨てられたら、グリッド上のボタンを消す。
        }
    }
    return G;
}

pair<Field, map<Field::PlayerCondition, vector<Field::PlayerCondition>>> DuplicateandWarpPlayer(const Field &F){
    Field G = F;
    map<Field::PlayerCondition, vector<Field::PlayerCondition>> I;
    G.players.clear();
    map<ll,vector<vector<ll>>> temp;
    temp[0] = {{0,1},{1,0}};
    temp[1] = {{0,1},{0,-1}};
    temp[2] = {{0,1},{-1,0}};
    temp[3] = {{1,0},{0,-1}};
    temp[4] = {{1,0},{-1,0}};
    temp[5] = {{0,-1},{-1,0}};
    for (auto [c,d] : F.players){
        if (F.grid[c.r][c.c][0] == 'B'){
            ll temp2 = F.grid[c.r][c.c][2] - 48;
            G.players[Field::PlayerCondition(c.r+temp[temp2][0][0], c.c+temp[temp2][0][1], c.mag)] += d;
            G.players[Field::PlayerCondition(c.r+temp[temp2][1][0], c.c+temp[temp2][1][1], c.mag)] += d;
            I[c].push_back(Field::PlayerCondition(c.r+temp[temp2][0][0], c.c+temp[temp2][0][1], c.mag));
            I[c].push_back(Field::PlayerCondition(c.r+temp[temp2][1][0], c.c+temp[temp2][1][1], c.mag));
        }
        else if (F.grid[c.r][c.c][0] == 'W'){
            for (auto &tel : F.teleporters){
                if (tel.telpos[0] == c.r && tel.telpos[1] == c.c){
                    G.players[Field::PlayerCondition(tel.dest[0], tel.dest[1], c.mag)] += d;
                    I[c].push_back(Field::PlayerCondition(tel.dest[0], tel.dest[1], c.mag));
                }
            }
        }
        else{
            G.players[c] += d;
            I[c].push_back(c);
        }
    }
    return make_pair(G,I);
}



map<Field::PlayerCondition, vector<Field::PlayerCondition>> ComposeDestinations(map<Field::PlayerCondition, vector<Field::PlayerCondition>> &A, map<Field::PlayerCondition, vector<Field::PlayerCondition>> &B){
    map<Field::PlayerCondition, vector<Field::PlayerCondition>> R;
    for (auto &c : A){
        for (auto &d : c.second){
            for (auto &e : B[d]){
                R[c.first].push_back(e);
            }
        }
    }
    return R;
}



int main(){
    ios::sync_with_stdio(false);
    std::cin.tie(nullptr);

    ll H = 6;
    ll W = 6;


    auto TestField = Field(H,W);

    TestField.players[Field::PlayerCondition(1,1)] = 1;
    //TestField.players[Field::PlayerCondition(2,5)] = 5;

    for (ll i = 1; i <= H; i++){
        for (ll j = 1; j <= W; j++){
            TestField.grid[i][j] = "...";
        }
    }
    
    TestField.grid[3][4] = "W01";
    TestField.grid[1][3] = "W01";
    TestField.grid[2][3] = "###";
    TestField.grid[3][3] = "###";
    TestField.grid[4][3] = "###";
    TestField.grid[5][3] = "###";
    TestField.grid[5][4] = "###";
    TestField.grid[5][5] = "###";
    TestField.grid[4][5] = "###";
    TestField.grid[3][5] = "###";
    TestField.grid[2][5] = "###";
    TestField.grid[6][3] = "S01";
    TestField.grid[6][2] = "B01";
    TestField.grid[6][4] = "Dcl";//Door closed


    

    Field::Button S1;
    S1.buttonpos = {6,3};
    S1.disposable = 1;
    S1.doorswitch = 1;
    S1.doors.push_back({6,4});
    S1.react_condition = [](const ll &n){return n >= 55;};
    TestField.buttons.push_back(S1);

    Field::teleporter T1;
    T1.telpos = {1,3};
    T1.dest = {3,4};
    TestField.teleporters.push_back(T1);
    swap(T1.telpos, T1.dest);
    TestField.teleporters.push_back(T1);

    InstructionArray instructionarray({"Dinf", "Rinf", "Uinf", "Linf"}, {{0,3,10}});
    instructionarray.indicator_init();//操作列インジケーターを初期化


    vector<Field> vf(1,TestField);

    DisplayField(H,W,vf.back());
    vout(instructionarray.indicator);
    cout << instructionarray.generate_indicator() << "↑" << endl;
    cout << flush;
    //
    //
    while (true){
        string temp;
        cin >> temp;
        if (temp == "d"){
            if (instructionarray.step < instructionarray.Iarray.size()){
                auto temp2 = MovePlayer(vf.back(), instructionarray.Iarray[instructionarray.step]);
                auto temp3 = DuplicateandWarpPlayer(temp2.first);
                auto temp4 = ComposeDestinations(temp2.second, temp3.second);
                vf.push_back(PressButton(temp3.first));
                instructionarray.step++;
            }
        }
        else if (vf.size() > 1){
            vf.pop_back();
            instructionarray.step--;
        }
        DisplayField(H,W,vf.back());
        if (instructionarray.step < instructionarray.Iarray.size()){
            vout(instructionarray.indicator);
            cout << instructionarray.generate_indicator() << "↑" << endl;
        }
        cout << flush;
    }
}