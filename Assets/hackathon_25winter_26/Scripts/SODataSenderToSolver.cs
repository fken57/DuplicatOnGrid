using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "SODataSender", menuName = "Scriptable Objects/SODataSender")]
public class SODataSenderToSolver : ScriptableObject
{
    [SerializeField] DataForSolverPacket _solverData;
    public void GetSolverData(DataForSolverPacket data)
    {
        _solverData = data;
    }

    public DataForSolverPacket SendDataToSolver()
    {
        return _solverData;
    }   

}
