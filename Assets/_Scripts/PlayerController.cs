using UnityEngine;
using UnityEngine.SceneManagement; // Required for switching between levels

/// <summary>
/// Handles player movement, jumping, and interaction with game objects.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jumpForce = 12f;
    
    [Header("Collision Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Game Progression")]
    public int score = 0;
    private bool hasCup = false; // Winning condition
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Force physics engine to wake up to prevent initial "freeze"
        rb.WakeUp(); 
    }

    private void Update()
    {
        // Ground check using a small overlap circle at player's feet
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        // Get horizontal input (A/D or Arrow keys)
        moveInput = 0;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveInput = -1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveInput = 1;

        // Flip sprite based on direction
        if (moveInput > 0) transform.localScale = new Vector3(3, 3, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-3, 3, 1);

        // Jump logic
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void FixedUpdate() 
    {
        // Apply velocity in FixedUpdate for consistent physics behavior
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Collectible items logic
        if (other.gameObject.CompareTag("Item"))
        {
            score += 10;
            Destroy(other.gameObject);
            Debug.Log("Score: " + score);
        }

        // Winning item logic (The Cup)
        if (other.gameObject.CompareTag("Key"))
        {
            hasCup = true;
            Destroy(other.gameObject);
            
            // Switch to the Win Scene
            Debug.Log("Victory! Transitioning to WinScene...");
            SceneManager.LoadScene("WinScene"); 
        }
    }
}
