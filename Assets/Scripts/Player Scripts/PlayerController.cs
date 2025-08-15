using UnityEngine;

public class PlayerController : MonoBehaviour
{ 
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private FixedJoystick joystick;
    [SerializeField] private float speed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(joystick.Horizontal * speed, joystick.Vertical * speed);
    }
}
