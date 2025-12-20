using System;
using UnityEngine;
using System.Collections;

public class PerlinNoiseShaker : MonoBehaviour
{
    // ★ポイント1：構造体（型）の定義は、クラスのすぐ下に書く
    
    [Serializable]
    public struct NoiseParam
    {
        public float amplitude;
        public float speed;
        [NonSerialized] public float offset;
        

        public void SetRandomOffset()
        {
            offset = UnityEngine.Random.Range(0f, 256f);
        }

        public float GetValue(float time)
        {
            var noisePos = speed * time + offset;
            var noiseValue = 2 * (Mathf.PerlinNoise(noisePos, 0) - 0.5f);
            return amplitude * noiseValue;
        }
    }

    [Serializable]
    public struct NoiseTransform
    {
        public NoiseParam x, y, z;

        public void SetRandomOffset()
        {
            x.SetRandomOffset();
            y.SetRandomOffset();
            z.SetRandomOffset();
        }

        public Vector3 GetValue(float time)
        {
            return new Vector3(x.GetValue(time), y.GetValue(time), z.GetValue(time));
        }
    }

    // ★ポイント2：型を定義した「後」で、それを使った変数を作る
    [SerializeField] private NoiseTransform _noisePosition;
    [SerializeField] private NoiseTransform _noiseRotation;

    private Transform _transform;
    private Vector3 _initLocalPosition;
    private Quaternion _initLocalQuaternion;

    private void Awake()
    {
        _transform = transform;
        _initLocalPosition = _transform.localPosition;
        _initLocalQuaternion = _transform.localRotation;
        _noisePosition.SetRandomOffset();
        _noiseRotation.SetRandomOffset();
    }

    // 2秒間揺らすためのコルーチン
    public void StartShaking(float duration)
    {
        StartCoroutine(ShakeRoutine(duration));
    }

    private IEnumerator ShakeRoutine(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float time = Time.time;

            var noisePos = _noisePosition.GetValue(time);
            var noiseRot = _noiseRotation.GetValue(time);

            _transform.localPosition = _initLocalPosition + noisePos;
            _transform.localRotation = Quaternion.Euler(noiseRot) * _initLocalQuaternion;

            yield return null;
        }

        // 終了時に位置を戻す
        _transform.localPosition = _initLocalPosition;
        _transform.localRotation = _initLocalQuaternion;
    }
}
