using UnityEditor.Callbacks;
using UnityEngine;

public class HorizontalMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] public float speed = 2f;
    [SerializeField] private float rotationForce = 2f;
    private Rigidbody2D rd;
    void Start()
    {
        rd = GetComponent<Rigidbody2D>();
        rd.AddTorque(-rotationForce, ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
        rd.linearVelocity = new Vector2(speed,rd.linearVelocity.y);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
