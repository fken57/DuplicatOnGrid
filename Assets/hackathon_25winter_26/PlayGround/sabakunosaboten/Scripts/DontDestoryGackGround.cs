using Unity.VisualScripting;
using UnityEngine;

public class DontDestoryGackGround : MonoBehaviour
{
    public static DontDestoryGackGround instance;
    void Awake()
    {
        if(instance == null)
        {
        DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
}
