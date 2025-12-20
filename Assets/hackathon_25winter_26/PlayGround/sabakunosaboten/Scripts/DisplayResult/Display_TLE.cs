using UnityEngine;

public class Display_TLE : MonoBehaviour
{
    [SerializeField] private Canvas tle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        HideCanvas_tle();
    }
    public void DisplayTLE()
    {
        if(tle != null)
        {
            tle.enabled = true;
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
