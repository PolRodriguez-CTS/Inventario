using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D _rb;
    private float movementSpeed = 10;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * movementSpeed, _rb.linearVelocityY);
    }
}
