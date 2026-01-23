using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems; // for EventSystem.XXX

public class DifficultyDisplayer : MonoBehaviour
{


    [SerializeField] public string difficulty;

    public float offsetX = 1.4f;
    public float offsetY = 0.7f;

    private GameObject DisplayWindow;

    private TextMeshProUGUI diff;


    void Start()
    {
        DisplayWindow = GameObject.FindWithTag("diffdisplayer");
        
        diff = DisplayWindow.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
    }

    public void InitDisplayer(long difficulty_atcoder)
    {
        difficulty = difficulty_atcoder.ToString();
    }

    void OnMouseEnter()
    {
        diff.text = difficulty;
        Debug.Log("difficulty is " + difficulty);
    }
    void OnMouseOver()
    {
        //マウス座標の取得
        var mousePos = Input.mousePosition;
        //スクリーン座標をワールド座標に変換
        var worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
        worldPos.x += offsetX;
        worldPos.y += offsetY;
        //ワールド座標を自身の座標に設定
        DisplayWindow.transform.position = worldPos;
    }
    void OnMouseExit(){
        DisplayWindow.transform.position = new Vector3(10000000,0,0);
    }
}
