using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InstructionIndicator : MonoBehaviour
{
    Image III;
    void Start(){
        III = GetComponent<Image>();
    }
    public void MoveFromTo(float to){
        StartCoroutine(MoveFromTo_coroutine(to));
    }
    public void PopIndicator(){StartCoroutine(Pop());}

    IEnumerator MoveFromTo_coroutine(float to){
        for (int i = 0; i < 100; i++){
            var RelativeVector = new Vector3(to, transform.localPosition.y, transform.localPosition.z) - transform.localPosition;
            transform.localPosition += RelativeVector*0.3f;
            yield return new WaitForSeconds(0.001f);
        }
    }
    IEnumerator Pop(){
        for (int i = 0; i < 8; i++){
            III.color = new Color(III.color.r, III.color.g, III.color.b, (20+10*i)/256f);
            yield return new WaitForSeconds(0.01f);
        }
        for (int i = 1; i <= 8; i++){
            III.color = new Color(III.color.r, III.color.g, III.color.b, (20+10*(8-i))/256f);
            yield return new WaitForSeconds(0.01f);
        }
    }

}
