using UnityEngine;
using UnityEngine.UI;

public class CameraTraQing : MonoBehaviour
{
    public CameraPan cpn;

    private Toggle tg;

    void Start()
    {
        tg = GetComponent<Toggle>();
    }

    void Update()
    {
        cpn.cameratraQing = tg.isOn;
    }

}
