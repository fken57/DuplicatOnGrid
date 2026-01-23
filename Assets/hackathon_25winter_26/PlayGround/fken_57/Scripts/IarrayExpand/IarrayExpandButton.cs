using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IarrayExpandButton : MonoBehaviour
{
    const int maxloop = 20;
    [SerializeField] GameObject IarrayDisplayer;
    GameObject buttontxt;
    List<string> txtlist = new List<string>{"EXPAND", "FOLD"};
    int now = 0;
    Button temp;
    RectTransform temp2;
    RectTransform temp3;

    [SerializeField] Image temp8, temp9;


    void Start()
    {
        buttontxt = transform.GetChild(0).gameObject;
        temp = GetComponent<Button>();
        temp2 = IarrayDisplayer.GetComponent<RectTransform>();
        temp3 = IarrayDisplayer.transform.GetChild(0).gameObject.GetComponent<RectTransform>();
    }

    public void pressed()
    {
        StartCoroutine(Flip(now==0));
    }

    IEnumerator Flip(bool expanding)
    {
        temp.interactable = false;
        for (int i = 0; i <= 2*maxloop; i++)
        {
            transform.localScale = new Vector3((float)(expanding ? 1 : -1)*(maxloop - i)/maxloop, 1, 1);
            if (expanding){
                temp8.color = new Color(0.5f,0.5f,0.5f,(float)(2*maxloop-i)/(4*maxloop));
                temp9.color = new Color(1,1,1,(float)(2*maxloop-i)/(8*maxloop));
                temp2.anchoredPosition = new Vector2(-450 - 510*(float)i/(2*maxloop), temp2.anchoredPosition.y);
                temp2.sizeDelta = new Vector2(800+1080*(float)i/(2*maxloop), temp2.sizeDelta.y);
                temp3.sizeDelta = new Vector2(840+1080*(float)i/(2*maxloop), temp3.sizeDelta.y);
            }
            else{
                temp8.color = new Color(0.5f,0.5f,0.5f,(float)i/(4*maxloop));
                temp9.color = new Color(1,1,1,(float)i/(8*maxloop));
                temp2.anchoredPosition = new Vector2(-450 - 510*(float)(2*maxloop-i)/(2*maxloop), temp2.anchoredPosition.y);
                temp2.sizeDelta = new Vector2(800+1080*(float)(2*maxloop-i)/(2*maxloop), temp2.sizeDelta.y);
                temp3.sizeDelta = new Vector2(840+1080*(float)(2*maxloop-i)/(2*maxloop), temp3.sizeDelta.y);
            }
            if (i == maxloop)
            {
                now ^= 1;
                buttontxt.GetComponent<TextMeshProUGUI>().text = txtlist[now];
                buttontxt.transform.localScale = new Vector3(now == 1 ? -1 : 1, 1, 1);
            }
            yield return new WaitForSeconds(0.005f);
        }
        temp.interactable = true;
    }

}
