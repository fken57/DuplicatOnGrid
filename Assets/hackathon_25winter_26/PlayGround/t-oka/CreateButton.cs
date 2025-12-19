using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int StageSize = 0;
    [SerializeField] private GameObject buttonPrefab; // 作ったボタンのプレハブ
    [SerializeField] private Transform contentTransform;
    public StageButtonID presentID ;
    void Start()
    {
        for (int i = 0; i < StageSize; i++)
        {
            Instantiate(buttonPrefab, contentTransform);
            if (presentID != null)
            {
                presentID.id = i;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
