using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Rendering.LookDev;

public class StageConverter : MonoBehaviour
{

    [SerializeField]
    public SODataSenderToSolver DSTS;



    public List<List<int>> Convert(ref GameSolver.Field F){
        var RawStageData = DSTS.SendDataToSolver();
        var playerpos = new List<List<int>>();


        for (int i = 1; i <= 9; i++)//空きマスや壁を設置
        {
            for (int j = 1; j <= 9; j++)
            {
                if (RawStageData.gridRows[i-1].columns[j-1] == GridString.NAN)
                {
                    F.grid[i][j] = "...";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.PPP)
                {
                    F.grid[i][j] = "...";
                    playerpos.Add(new List<int>{i,j,1});
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.WAL)
                {
                    F.grid[i][j] = "###";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.GGG)
                {
                    F.grid[i][j] = "GGG";
                    F.goalpos.Add(new List<int>{i,j});
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BRR)
                {
                    F.grid[i][j] = "B00";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BDD)
                {
                    F.grid[i][j] = "B01";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BLL)
                {
                    F.grid[i][j] = "B02";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BUU)
                {
                    F.grid[i][j] = "B03";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BRD)
                {
                    F.grid[i][j] = "B04";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BRL)
                {
                    F.grid[i][j] = "B05";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BUR)
                {
                    F.grid[i][j] = "B06";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BDL)
                {
                    F.grid[i][j] = "B07";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BUD)
                {
                    F.grid[i][j] = "B08";
                }
                else if (RawStageData.gridRows[i-1].columns[j-1] == GridString.BUL)
                {
                    F.grid[i][j] = "B09";
                }
            }
        }

        foreach (var db in RawStageData.doorButtonData)
        {
            GameSolver.Field.Button tempbutton = new GameSolver.Field.Button();
            tempbutton.buttonpos = new List<int>{db.DoorButtonLocation.y+1, db.DoorButtonLocation.x+1};
            if (tempbutton.buttonpos[0] == 0){continue;}
            F.grid[tempbutton.buttonpos[0]][tempbutton.buttonpos[1]] = "S0" + ((db.DoorButtonId-1)*2 + (db.ButtonCondition == Conditions.MoreAndEqual ? 1 : 0)).ToString();
            foreach (var dr in RawStageData.doorData)//ドアの転移先を定義
            {
                if (dr.DoorButtonId == db.DoorButtonId)
                {
                    tempbutton.doors.Add(new List<int>{dr.DoorLocation.y+1, dr.DoorLocation.x+1});
                }
            }

            tempbutton.doorswitch = true;
            tempbutton.disposable = true;
            tempbutton.lowerlimit = db.WeightThreshold;
            tempbutton.perfectmatch = db.ButtonCondition == Conditions.Equal;
            tempbutton.setstep = false;

            F.buttons.Add(tempbutton);
        }

        foreach (var dr in RawStageData.doorData)//ドアを置く
        {
            F.grid[dr.DoorLocation.y+1][dr.DoorLocation.x+1] = "D0" + (dr.DoorButtonId-1).ToString();
            F.doors.Add(new List<int>{dr.DoorLocation.y+1, dr.DoorLocation.x+1});
        }

        foreach (var ib in RawStageData.inventionButtonData)
        {
            GameSolver.Field.Button tempbutton = new GameSolver.Field.Button();
            tempbutton.buttonpos = new List<int>{ib.InventionButtonLocation.y+1, ib.InventionButtonLocation.x+1};
            if (tempbutton.buttonpos[0] == 0){continue;}
            F.grid[tempbutton.buttonpos[0]][tempbutton.buttonpos[1]] = "S06";
            tempbutton.lowerlimit = ib.WeightThreshold;
            tempbutton.perfectmatch = ib.ButtonCondition == Conditions.Equal;
            tempbutton.doorswitch = false;
            tempbutton.disposable = false;
            tempbutton.setstep = true;

            F.buttons.Add(tempbutton);
        }

        foreach (var wh in RawStageData.warpHoleData)
        {
            if (wh.WarpHoleId < 0){continue;}
            GameSolver.Field.Teleporter tempteleporter = new GameSolver.Field.Teleporter();
            tempteleporter.telpos = new List<int>{wh.WarpHoleLocation.y+1, wh.WarpHoleLocation.x+1};
            if (tempteleporter.telpos[0] == 0){continue;}
            F.grid[tempteleporter.telpos[0]][tempteleporter.telpos[1]] = "W00";
            tempteleporter.warpholeid = wh.WarpHoleId;
            bool foundpair = false;
            foreach (var wh2 in RawStageData.warpHoleData)
            {
                if (wh.WarpHoleId + wh2.WarpHoleId == 0)
                {
                    tempteleporter.dest = new List<int>{wh2.WarpHoleLocation.y+1, wh2.WarpHoleLocation.x+1};
                    if (tempteleporter.dest[0] == 0){continue;}
                    else{foundpair = true;}
                    F.grid[tempteleporter.dest[0]][tempteleporter.dest[1]] = "...";
                    break;
                }
            }
            if (!foundpair)
            {
                F.grid[tempteleporter.telpos[0]][tempteleporter.telpos[1]] = "...";
            }
            else
            {
                F.teleporters.Add(tempteleporter);   
            }
        }
        return playerpos;
    }

    public (List<string>, List<List<int>>, (int, bool, long, long)) GenerateIndicatorandLoop()
    {
        var RawStageData = DSTS.SendDataToSolver();
        var LzIarray = new List<string>();
        var loop = new List<List<int>>();
        
        (int,bool,long,long) gc = (0,true,0,0);
        if (RawStageData.goalConditions.goalConditions == Conditions.Summit)
        {
            //何もしない
        }
        else if (RawStageData.goalConditions.isAllGoalRequired)
        {
            gc.Item1 = 1;
        }
        else
        {
            gc.Item1 = 2;
            gc.Item2 = RawStageData.goalConditions.goalConditions == Conditions.Equal;
            gc.Item3 = RawStageData.goalConditions.goalThreshold;
            gc.Item4 = RawStageData.goalConditions.goalCountThreshold;
        }


        foreach (var c in RawStageData.operationData)
        {
            if (c == OperationType.L)
            {
                LzIarray.Add("L");
            }
            else if (c == OperationType.R)
            {
                LzIarray.Add("R");
            }
            else if (c == OperationType.U)
            {
                LzIarray.Add("U");
            }
            else if (c == OperationType.D)
            {
                LzIarray.Add("D");
            }
            else if (c == OperationType.Linf)
            {
                LzIarray.Add("Linf");
            }
            else if (c == OperationType.Rinf)
            {
                LzIarray.Add("Rinf");
            }
            else if (c == OperationType.Uinf)
            {
                LzIarray.Add("Uinf");
            }
            else if (c == OperationType.Dinf)
            {
                LzIarray.Add("Dinf");
            }
        }

        foreach (var l in RawStageData.brackets)
        {
            loop.Add(new List<int>{l.bracketsBegin-1, l.bracketsEnd-1, (l.bracketsRepeatCount > 100 ? 100 : l.bracketsRepeatCount)});
        }
        return (LzIarray, loop, gc);
    }

}
