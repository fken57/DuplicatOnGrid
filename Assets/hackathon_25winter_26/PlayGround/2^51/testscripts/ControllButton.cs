using System;
using UnityEngine;

public class ControllButton : MonoBehaviour
{

    [SerializeField] 
    GameSolver G;//GameSolverにアクセスする

    public void NextStep(){
        G.NextStep();
    }
    public void PreviousStep(){
        G.Undo();
    }
    public void Auto(){
        G.AutoMoving();
    }
    public void Stop(){
        G.ForceStop();
    }
}
