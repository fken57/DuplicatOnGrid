using UnityEngine;

public class BGM_maker_solver : MonoBehaviour
{
    AudioSource aass;
    public AudioClip makersolverBMG;


    void Start()
    {
        DontDestroyOnLoad(this);
    }
}
