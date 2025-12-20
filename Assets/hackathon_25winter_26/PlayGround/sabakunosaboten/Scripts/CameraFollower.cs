using UnityEngine;

public class BackgroundFollower : MonoBehaviour
{
    private Vector3 _offset;
    private Camera _mainCamera;
    private float _initialOrthoSize;
    private Vector3 _initialScale;

    void Start()
    {
        FindAndSetupCamera();
    }

    // カメラを探して初期設定をするメソッド
    void FindAndSetupCamera()
    {
        _mainCamera = Camera.main;

        if (_mainCamera != null)
        {
            // カメラとの距離を保存
            _offset = transform.position - _mainCamera.transform.position;

            if (_mainCamera.orthographic)
            {
                _initialOrthoSize = _mainCamera.orthographicSize;
            }
            else
            {
                _initialOrthoSize = _mainCamera.fieldOfView;
            }
            _initialScale = transform.localScale;
        }
    }

    void LateUpdate()
    {
        // ★カメラが壊れている（Missing）か、まだ見つかっていない場合
        if (_mainCamera == null)
        {
            FindAndSetupCamera(); // 新しいカメラを探し直す
            if (_mainCamera == null) return; // それでもいなければ何もしない
        }

        // 1. 追従処理
        transform.position = _mainCamera.transform.position + _offset;

        // 2. スケール調整処理
        if (_mainCamera.orthographic)
        {
            float sizeRatio = _mainCamera.orthographicSize / _initialOrthoSize;
            transform.localScale = _initialScale * sizeRatio;
        }
        else
        {
            float fovRatio = _mainCamera.fieldOfView / _initialOrthoSize;
            transform.localScale = _initialScale * fovRatio;
        }
    }
}