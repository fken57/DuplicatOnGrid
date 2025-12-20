using UnityEngine;

public class Display_WA : MonoBehaviour
{
    [SerializeField] private Canvas wa;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        HideCanvas_wa();
    }
    public void DisplayWA()
    {
        if(wa != null)
        {
            wa.enabled = true;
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
