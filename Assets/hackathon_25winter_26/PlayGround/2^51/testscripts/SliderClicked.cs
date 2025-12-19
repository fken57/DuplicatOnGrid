using Unity.VisualScripting;
using UnityEngine;

public class SliderClicked : MonoBehaviour
{

    [SerializeField]
    public CameraPan CP;

    public void OnClickDown(){
        CP.camerastop = true;
    }
    public void OnClickUp(){
        CP.camerastop = false;
    }
}
