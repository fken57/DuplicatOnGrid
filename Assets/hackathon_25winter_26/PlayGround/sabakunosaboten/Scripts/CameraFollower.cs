using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    private Vector3 offset;

    void Start()
    {
        // ゲーム開始時のカメラとの距離を覚えさせる
        offset = transform.position - Camera.main.transform.position;
    }

    void LateUpdate() // カメラの移動が終わった後に実行するのがコツ
    {
        // カメラの位置に初期の距離（offset）を足して移動させる
        transform.position = Camera.main.transform.position + offset;
    }
}
