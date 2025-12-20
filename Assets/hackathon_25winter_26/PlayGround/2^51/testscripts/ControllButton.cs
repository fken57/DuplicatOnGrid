using System;
using UnityEngine;
using UnityEngine.UI;

public class ControllButton : MonoBehaviour
{

    [SerializeField] 
    GameSolver G;//GameSolverにアクセスする
    Button BB;

    ColorBlock stopbuttondefalut, stopbuttonpressed, automovingbuttondefault, automovingbuttonpressed;

    void Start(){
        BB = GetComponent<Button>();
        stopbuttondefalut = BB.colors;
        stopbuttonpressed = BB.colors;
        stopbuttonpressed.normalColor = Color.red;
        stopbuttonpressed.selectedColor = Color.red;
        automovingbuttondefault = BB.colors;
        automovingbuttonpressed = BB.colors;
        automovingbuttonpressed.normalColor = Color.green;
        automovingbuttonpressed.selectedColor = Color.green;
    }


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

    void Update(){
        if (gameObject.tag == "stopbutton"){
            if (G.interrupted){
                BB.colors = stopbuttonpressed;
            }
            else{
                BB.colors = stopbuttondefalut;
            }
        }
        if (gameObject.tag == "autoplaybutton"){
            if (G.automoving){
                BB.colors = automovingbuttonpressed;
            }
            else{
                BB.colors = automovingbuttondefault;
            }
        }
    }

}
