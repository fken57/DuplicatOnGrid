using System.Diagnostics;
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

    //カメラを探して初期設定をするメソッド
    void FindAndSetupCamera()
    {
        _mainCamera = Camera.main;

        if (_mainCamera != null)
        {
            _mainCamera.orthographicSize = 7f;
            //transform.parent = Camera.main.transform;
        }
    }

    void Update()
    {
        // ★カメラが壊れている（Missing）か、まだ見つかっていない場合
        if (_mainCamera == null)
        {
            FindAndSetupCamera(); // 新しいカメラを探し直す
            if (_mainCamera == null) return; // それでもいなければ何もしない
        }


        //var temppos = _mainCamera.transform.position;
        //temppos.z = 20;
        //// 1. 追従処理
        //transform.position = temppos;
//
        //// 2. スケール調整処理
        //transform.localScale = _mainCamera.orthographicSize/6.8f * new Vector3(1,1,7f/_mainCamera.orthographicSize);
        
    }
}