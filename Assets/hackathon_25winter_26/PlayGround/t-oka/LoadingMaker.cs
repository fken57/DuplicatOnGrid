using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using R3;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;

using UnityEngine.SceneManagement;
using UnityEngine.U2D.IK;
public class LoadingMaker : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] AudioClip clicksound;

    AudioSource aass;
    void Start()
    {
        aass = GetComponent<AudioSource>();
        _button.onClick.AddListener(()=>
        {
            StartCoroutine(sOlVe());
        });
    }
    IEnumerator sOlVe(){
        aass.PlayOneShot(clicksound);
            yield return new WaitForSeconds(0.22f);
        SceneManager.LoadScene("fken_57_dev");
    }
}
