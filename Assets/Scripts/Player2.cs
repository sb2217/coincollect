using UnityEngine;

public class Player2 : MonoBehaviour
{
    public float movespeed = 5f;
    public float jumpforce = 6f;
    public float extraGravity = 3f;
    private Rigidbody rb;
    private Vector3 movement;
    private bool isGrounded = true;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        movement.x = 0;
        movement.z = 0;
        if (Input.GetKey(KeyBindings.p2Left))
            movement.x = -1;
        if (Input.GetKey(KeyBindings.p2Right))
            movement.x = 1;
        if (Input.GetKey(KeyBindings.p2Forward))
            movement.z = 1;
        if (Input.GetKey(KeyBindings.p2Back))
            movement.z = -1;

        if (Input.GetKeyDown(KeyBindings.p2Jump) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpforce, ForceMode.Impulse);
            isGrounded = false;
        }
        if (rb.linearVelocity.y < 0)
        {
            rb.AddForce(Physics.gravity * extraGravity, ForceMode.Acceleration);
        }
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * movespeed * Time.fixedDeltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}