using UnityEngine;

public class Display_AC : MonoBehaviour
{
    [SerializeField] private Canvas ac;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        HideCanvas_ac();
    }
    public void DisplayAC()
    {
        if(ac != null)
        {
            ac.enabled = true;
        }
    }
    public void HideCanvas_ac()
    {
        if (ac != null)
        {
            ac.enabled = false;
        }
    }
}
