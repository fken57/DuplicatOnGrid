using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class title_to_StageSelect : MonoBehaviour
{
   public void change_button()
    {
        SceneManager.LoadScene("t-oka_StageSelect");
    }
}
