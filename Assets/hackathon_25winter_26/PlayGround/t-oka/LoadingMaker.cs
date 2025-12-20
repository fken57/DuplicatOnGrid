using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using R3;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;
public class LoadingMaker : MonoBehaviour
{
    [SerializeField] Button _button;
    void Start()
    {
        _button.onClick.AddListener(()=>
        {
            SceneManager.LoadScene("fken_57_dev");
        });
    }
}
