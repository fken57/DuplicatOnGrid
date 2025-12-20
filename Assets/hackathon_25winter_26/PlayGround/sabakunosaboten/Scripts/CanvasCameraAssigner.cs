using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasCameraAssigner : MonoBehaviour
{
    private Canvas myCanvas;

    void Awake()
    {
        myCanvas = GetComponent<Canvas>();
        // シーンが読み込まれた時に実行されるイベントに登録
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // シーンが切り替わるたびに呼ばれる
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (myCanvas != null && myCanvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            // 新しいシーンのメインカメラを探して割り当て直す
            myCanvas.worldCamera = Camera.main;
        }
    }

    void OnDestroy()
    {
        // オブジェクトが破棄されるときはイベント登録を解除（メモリリーク防止）
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}