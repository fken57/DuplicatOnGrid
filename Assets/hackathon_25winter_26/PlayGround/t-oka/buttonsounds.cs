using UnityEngine;

public class buttonsounds : MonoBehaviour
{
    AudioSource aass;
    public AudioClip clicksound;

    void Start()
    {
        aass = GetComponent<AudioSource>();
    }
    public void onCkick()
    {
        aass.PlayOneShot(clicksound);
    }
}
