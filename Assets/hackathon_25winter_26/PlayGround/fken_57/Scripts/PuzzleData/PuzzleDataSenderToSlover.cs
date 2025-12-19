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

    public void SettingDataToSolver()
    {
        var DataHubInstance = DataHub.Instance;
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
    }

    public DataForSolverPacket SendDataForSolver(DataForSolverPacket data)
    {
        return data;
    }
}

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
        var dataHub = DataHub.Instance;
        gridRows = dataHub.ReturnGridString();
        doorButtonData = dataHub.GetDoorButtons();
        inventionButtonData = dataHub.GetInventionButtons();
        doorData = dataHub.GetDoors();
        warpHoleData = dataHub.GetWarpHoles();
        goalConditions = dataHub.GetGoalConditions();
        brackets = dataHub.ReturnBrackets();
        operationData = dataHub.ReturnOperation();
    }
}
