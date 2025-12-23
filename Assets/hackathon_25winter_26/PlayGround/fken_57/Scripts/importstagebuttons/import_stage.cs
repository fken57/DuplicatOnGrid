using UnityEngine;

public class import_stage : MonoBehaviour
{
    [SerializeField] public Canvas inportcanvas;
    private AudioSource audioSource;
    [SerializeField] AudioClip clicksound;

    void Start()
    {
        inportcanvas.enabled = false;
        audioSource = GetComponent<AudioSource>();
    }

    public void clickedimportbutton()
    {
        inportcanvas.enabled = true;
        audioSource.PlayOneShot(clicksound);
    }
}
