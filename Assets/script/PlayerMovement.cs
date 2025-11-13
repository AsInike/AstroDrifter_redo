using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;
    
    [Header("Smoothness")]
    [Range(5f, 20f)] public float acceleration = 12f;  // How fast it responds
    
    [Header("Boundaries")]
    public float xMin = -10f, xMax = 10f;
    public float yMin = -6f, yMax = 6f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Input
        float h = Input.GetAxisRaw("Horizontal");  // A/D Left/Right
        float v = Input.GetAxisRaw("Vertical");    // W/S Up/Down

        // SMOOTH TARGET VELOCITY
        Vector2 targetVelocity = new Vector2(h, v) * moveSpeed;
        
        // BUTTERY SMOOTH TRANSITION (Lerp = magic!)
        rb.velocity = Vector2.Lerp(rb.velocity, targetVelocity, Time.fixedDeltaTime * acceleration);
    }

    void LateUpdate()
    {
        // Screen clamp
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, xMin, xMax);
        pos.y = Mathf.Clamp(pos.y, yMin, yMax);
        transform.position = pos;
    }
}