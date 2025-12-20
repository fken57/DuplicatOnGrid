using UnityEngine;

public class Display_TLE : MonoBehaviour
{
    [SerializeField] private Canvas tle;
    [SerializeField] private PerlinNoiseShaker shaker; // ★追加：揺らし担当を登録

    void Awake()
    {
        HideCanvas_tle();
    }

    public void DisplayTLE()
    {
        if(tle != null)
        {
            tle.enabled = true;
            
            // ★追加：Canvasを表示した瞬間に2秒間揺らす
            if(shaker != null)
            {
                shaker.StartShaking(0.5f);
            }
        }
    }

    public void HideCanvas_tle()
    {
        if (tle != null)
        {
            tle.enabled = false;
        }
    }
}
