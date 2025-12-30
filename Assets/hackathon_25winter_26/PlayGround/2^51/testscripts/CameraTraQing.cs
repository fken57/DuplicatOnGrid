using UnityEngine;
using UnityEngine.UI;

public class CameraTraQing : MonoBehaviour
{
    public CameraPan cpn;

    private Toggle tg1;

    void Start()
    {
        tg1 = GetComponent<Toggle>();
    }

    void Update()
    {
        cpn.cameratraQing = tg1.isOn;
    }

}
