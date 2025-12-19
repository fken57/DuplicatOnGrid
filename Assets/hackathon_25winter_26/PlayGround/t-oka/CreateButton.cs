using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int StageSize = 0;
    [SerializeField] private Transform contentTransform;
    [SerializeField] StageButtonID presentID ;
    void Start()
    {
        for (int i = 0; i < StageSize; i++)
        {
            var _stageButtonID = Instantiate(presentID,contentTransform);
            if (presentID != null)
            {
                presentID.id = i+1;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
