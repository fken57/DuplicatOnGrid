using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Grow_UI : MonoBehaviour
{
    // Start is called once before the first execution 
    // of Update after the MonoBehaviour is created
    [SerializeField] private Image targetImage;
    [SerializeField] private float glowDuration = 2.0f;
    [ColorUsage(true,true)]
    [SerializeField] private Color growColor = new Color(2f,2f,2f,1f);

    private Color originalColor;
    private bool isGlowing = false;
    void Start()
    {
        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
        }
        originalColor = targetImage.color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGlow()
    {
        if (!isGlowing)
        {
            StartCoroutine(GlowRoutine());
        }
    }

    private IEnumerator GlowRoutine()
    {
        isGlowing = true;
        targetImage.color = growColor;
        yield return new WaitForSeconds(glowDuration);
        targetImage.color = originalColor;
        isGlowing = false;
        Debug.Log("a");
    }
}
