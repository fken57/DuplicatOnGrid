using UnityEngine;

public class Display_WA : MonoBehaviour
{
    [SerializeField] private Canvas wa;
    [SerializeField] private PerlinNoiseShaker shaker; // ★追加：揺らし担当を登録

    void Awake()
    {
        HideCanvas_wa();
    }

    public void DisplayWA()
    {
        if(wa != null)
        {
            wa.enabled = true;
            
            // ★追加：Canvasを表示した瞬間に2秒間揺らす
            if(shaker != null)
            {
                shaker.StartShaking(0.5f);
            }
        }
    }

    public void HideCanvas_wa()
    {
        if (wa != null)
        {
            wa.enabled = false;
        }
    }
}
