using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplayIarray : MonoBehaviour
{

    [SerializeField, Tooltip("操作列に使う画像を用意する")]
    public GameObject leftbracket;
    public GameObject rightbracket;
    public GameObject left;
    public GameObject right;
    public GameObject up;
    public GameObject down;
    public GameObject linf;
    public GameObject rinf;
    public GameObject uinf;
    public GameObject dinf;
    public GameObject loopnumberdisplayer;


    public void PlaceIarray(List<string> Iarray){
        float initpos = -830f;
        foreach (string ins in Iarray){
            GameObject now_placed;
            if (ins == "L"){
                now_placed = Instantiate(left, transform);
            }
            else if (ins == "R"){
                now_placed = Instantiate(right, transform);
            }
            else if (ins == "U"){
                now_placed = Instantiate(up, transform);
            }
            else if (ins == "D"){
                now_placed = Instantiate(down, transform);
            }
            else if (ins == "Linf"){
                now_placed = Instantiate(linf, transform);
            }
            else if (ins == "Rinf"){
                now_placed = Instantiate(rinf, transform);
            }
            else if (ins == "Uinf"){
                now_placed = Instantiate(uinf, transform);
            }
            else if (ins == "Dinf"){
                now_placed = Instantiate(dinf, transform);
            }
            else if (ins == "("){
                now_placed = Instantiate(leftbracket, transform);
            }
            else{
                now_placed = Instantiate(rightbracket, transform);
                var now_placed_loopcount = Instantiate(loopnumberdisplayer, now_placed.transform);
                now_placed_loopcount.transform.localPosition = new Vector3(32,35,0);
                now_placed_loopcount.GetComponent<TextMeshProUGUI>().text = int.Parse(ins.Substring(1)) >= 2147483647 ? "∞" : ins.Substring(1);
            }
            now_placed.transform.localPosition = new Vector3(initpos, 0, 0);
            initpos += 96f;
        }
    }
}
