using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpeedContoroller : MonoBehaviour
{
    [SerializeField]
    public GameSolver G;//GameSolver
    [SerializeField]
    public GameObject SpeedDisplayer;

    Slider speedslider;

    void Start(){
        speedslider = GetComponent<Slider>();
    }

    public void ChangeSpeed(){
        SpeedDisplayer.GetComponent<TextMeshProUGUI>().text = "×" + (speedslider.value.ToString()) + ".0";
        G.speed = speedslider.value;
    }
}