using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;


public class PuzzleDataSenderToSlover : MonoBehaviour
{
    private GridRow[] _sendGridRows;
    [SerializeField] List<ForDoorButtonData> _sendDoorButtonData;
    [SerializeField] List<ForInventionButtonData> _sendInventionButtonData;
    [SerializeField] List<DoorData> _sendDoorData;
    [SerializeField] List<WarpHoleData> _sendWarpHoleData;

    [SerializeField] GoalConditions _sendGoalConditions;
    [SerializeField] List<Brackets> _sendBrackets;
    [SerializeField] List<OperationType> _sendOperationData;
    public DataForSolverPacket _solverData;

    [SerializeField] private SODataSenderToSolver _dataSenderSO;

    public void SettingDataToSolver()
    {
        var DataHubInstance = DataHub.Instance;
        _sendGoalConditions = DataHubInstance.GetGoalConditions();
        _sendBrackets = DataHubInstance.ReturnBrackets();
        _sendOperationData = DataHubInstance.ReturnOperation();

    // ★ここでデバッグ！
    Debug.Log($"[Debug] Goal: {_sendGoalConditions != null}, Brackets: {_sendBrackets.Count}, Ops: {_sendOperationData.Count}");
        _sendGridRows = DataHubInstance.ReturnGridString();
        _sendDoorButtonData = DataHubInstance.GetDoorButtons();
        _sendInventionButtonData = DataHubInstance.GetInventionButtons();
        _sendDoorData = DataHubInstance.GetDoors();
        _sendWarpHoleData = DataHubInstance.GetWarpHoles();
        _sendGoalConditions = DataHubInstance.GetGoalConditions();
        _sendBrackets = DataHubInstance.ReturnBrackets();
        _sendOperationData = DataHubInstance.ReturnOperation();

        DataForSolverPacket solverData = new DataForSolverPacket();
        solverData.gridRows = _sendGridRows;
        solverData.doorButtonData = _sendDoorButtonData;
        solverData.inventionButtonData = _sendInventionButtonData;
        solverData.doorData = _sendDoorData;
        solverData.warpHoleData = _sendWarpHoleData;
        solverData.goalConditions = _sendGoalConditions;
        solverData.brackets = _sendBrackets;
        solverData.operationData = _sendOperationData;
        _solverData = solverData;
        if (_dataSenderSO != null)
        {
            _dataSenderSO.GetSolverData(_solverData);
            Debug.Log("ScriptableObject にデータを転送しました");
        }
    }

    public DataForSolverPacket SendDataForSolver()
    {

        DataForSolverPacket solverData = new DataForSolverPacket();
        solverData.gridRows = _sendGridRows;
        solverData.doorButtonData = _sendDoorButtonData;
        solverData.inventionButtonData = _sendInventionButtonData;
        solverData.doorData = _sendDoorData;
        solverData.warpHoleData = _sendWarpHoleData;
        solverData.goalConditions = _sendGoalConditions;
        solverData.brackets = _sendBrackets;
        solverData.operationData = _sendOperationData;

        return solverData;
    }
}

[System.Serializable]
public class DataForSolverPacket
{
    public GridRow[] gridRows;
    public List<ForDoorButtonData> doorButtonData;
    public List<ForInventionButtonData> inventionButtonData;
    public List<DoorData> doorData;
    public List<WarpHoleData> warpHoleData;
    public GoalConditions goalConditions;
    public List<Brackets> brackets;
    public List<OperationType> operationData;

    public DataForSolverPacket()
    {
    }
}
