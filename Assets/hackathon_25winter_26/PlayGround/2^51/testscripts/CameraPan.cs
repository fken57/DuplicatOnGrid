using UnityEngine;

/// <summary>
/// マウスドラッグでカメラを移動させるスクリプト
/// </summary>
public class CameraPan : MonoBehaviour
{
    [SerializeField, Tooltip("移動速度")]
    private float panSpeed = 1.0f;

    [SerializeField, Tooltip("ズームの感度")]
    private float zoomSpeed = 2.0f;

    [SerializeField, Tooltip("ズームの最小制限")]
    private float minZoom = 2f;

    [SerializeField, Tooltip("ズームの最大制限")]
    private float maxZoom = 168f;

    // 前フレームのマウス位置
    private Vector3 lastMousePosition;
    public Camera cam;

    public bool camerastop = false;

    public bool cameratraQing = true;

    public float camerasize = 3f;
    public Vector3 traQer = new Vector3(0,0,-10);

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        cam.orthographicSize -= scroll * zoomSpeed;
            
        // サイズを制限範囲内に収める
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);

        //もしスライダー操作中なら、カメラを動かさない
        if (camerastop){return;}
        // マウスの右クリック（0:左, 1:右, 2:中）を押した瞬間
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
        }

        // マウスの左クリックを押している間
        if (!cameratraQing && Input.GetMouseButton(0))
        {
            // 現在のマウス位置との差分を計算
            Vector3 delta = Input.mousePosition - lastMousePosition;
            
            // カメラを移動させる（差分の逆方向に動かすと「掴んで引っ張る」感覚になる）
            // X軸とY軸の移動。3Dトップビューの場合は transform.Translate(-delta.x * panSpeed, 0, -delta.y * panSpeed) など調整が必要
            transform.Translate(-delta.x * panSpeed * Time.deltaTime * cam.orthographicSize, -delta.y * panSpeed * Time.deltaTime * cam.orthographicSize, 0);

            // 現在の位置を更新
            lastMousePosition = Input.mousePosition;
        }
        if (cameratraQing)
        {
            transform.position = traQer;
            cam.orthographicSize = Mathf.Clamp(camerasize, minZoom, maxZoom);
        }
    }
}