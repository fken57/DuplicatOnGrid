using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class DifficultyCircle : MonoBehaviour
{

    private List<Color> diffcolor = new List<Color>(){new Color(0.5f,0.5f,0.5f,1.0f), new Color(120f/256f,60f/256f,15f/256f,1f), new Color(0,195/256f,14/256f,1.0f), new Color(0,1,1,1), Color.blue, new Color(214/256f, 214/256f, 0, 1f), new Color(1f,0.5f,0f,1f), Color.red, new Color(255/256f, 0, 191/256f, 1f), new Color(149/256f, 0f, 256/256f, 1f), Color.black};
    public long stage_difficulty = 1321;

    public GameObject target;
    public void SetUp(long difficulty)
    {
        Debug.Log(target);
        stage_difficulty = difficulty;
        GameObject circle = target.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject;
        GameObject height = target.transform.GetChild(0).gameObject.transform.GetChild(0).gameObject;

        long coloridx = Math.Min(stage_difficulty/400, diffcolor.Count-1);
        long propotion = (stage_difficulty%400)/4;

        circle.GetComponent<Image>().color = diffcolor[(int)coloridx];
        height.GetComponent<Image>().color = diffcolor[(int)coloridx];
        height.transform.localPosition = new Vector3(0,propotion-100, 0);

        target.transform.GetChild(2).GetComponent<DifficultyDisplayer>().InitDisplayer(stage_difficulty);
    }
}
