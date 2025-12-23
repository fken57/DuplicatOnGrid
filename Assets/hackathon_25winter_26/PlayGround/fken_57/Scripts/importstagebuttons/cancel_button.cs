using UnityEngine;

public class cancel_button : MonoBehaviour
{
    [SerializeField] public Canvas inportcanvas;
    private AudioSource audioSource;
    [SerializeField] AudioClip clicksound;

    void Start()
    {
        inportcanvas.enabled = false;
        audioSource = GetComponent<AudioSource>();
    }

    public void clickedcancelbutton()
    {
        inportcanvas.enabled = false;
        audioSource.PlayOneShot(clicksound);
    }
}
