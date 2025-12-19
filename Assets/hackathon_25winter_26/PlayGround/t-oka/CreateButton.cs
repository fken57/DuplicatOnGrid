using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject prefab;
    [SerializeField] int StageSize = 0;
    void Start()
    {
        for (int i = 0; i < StageSize; i++)
        {
            // 生成したい位置（x=0, y=2, z=0など）
            Vector3 spawnPosition = new Vector3(0, -300 - 30*i, 0);

            // 生成時の回転（Quaternion.identity は「回転なし」）
            Quaternion spawnRotation = Quaternion.identity;

            // オブジェクトを生成！
            var tmp = Instantiate(prefab, gameObject.transform);
            tmp.transform.localPosition = spawnPosition;

            StageButtonID script = tmp.GetComponent<StageButtonID>();
            if (script != null)
            {
                script.id = i;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
