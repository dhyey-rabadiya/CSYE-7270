using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement; 
using System.Collections; 

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    public int count; 
    private int totalPickups; 

    [Header("Audio Sources")]
    public AudioSource jumpSource;
    public AudioSource dashSource;
    public AudioSource pickupSource;
    public AudioSource damageSource;
    public AudioSource respawnSource;
    public AudioSource loseSource;
    public AudioSource winSource;

    [Header("UI Settings")]
    public TextMeshProUGUI countText;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI healthText; 

    [Header("Health Settings")]
    public int maxHealth = 3;
    private int currentHealth;
    private Vector3 startPosition;

    [Header("Movement Settings")]
    public float speed = 10f;
    public float jumpForce = 5.0f;
    public float dashForce = 20.0f;
    public float dashCooldown = 1.0f;
    public float groundCheckDistance = 0.6f;

    public float fallThreshold = -10.0f; 

    // Private State Variables
    private bool jumpRequest;
    private bool dashRequest;
    private float lastDashTime;
    private bool isGrounded;
    
    // --- NEW: Track if the game has been won ---
    private bool isGameWon = false;

    void Start()
    {
        Time.timeScale = 1f;

        rb = GetComponent<Rigidbody>();
        count = 0;
        
        startPosition = transform.position;
        currentHealth = maxHealth;
        UpdateHealthUI();

        totalPickups = GameObject.FindGameObjectsWithTag("Pick Up").Length;
        SetCountText();

        if (winText != null) winText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            // --- NEW FEATURE: Restart upon winning ---
            if (isGameWon)
            {
                // If the game is won and the player presses 'R', reload the scene
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                
                // Return early so we don't process movement inputs while frozen
                return; 
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame) jumpRequest = true;
            if (Keyboard.current.leftShiftKey.wasPressedThisFrame) dashRequest = true;

            bool isCtrlHeld = Keyboard.current.leftCommandKey.isPressed || Keyboard.current.leftCtrlKey.isPressed;
            if (isCtrlHeld && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Respawn();
            }
        }

        if (transform.position.y < fallThreshold)
        {
            TakeDamage();
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);

        float moveX = 0f; float moveZ = 0f;
        if (Keyboard.current != null && !isGameWon) // Prevent movement tracking if won
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX = 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveZ = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveZ = -1f;
        }

        Vector3 movement = new Vector3(moveX, 0.0f, moveZ);
        rb.AddForce(movement * speed);

        if (jumpRequest && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequest = false;

            if (jumpSource != null) jumpSource.Play();
        }

        if (dashRequest && Time.time >= lastDashTime + dashCooldown)
        {
            rb.AddForce(movement.normalized * dashForce, ForceMode.Impulse);
            lastDashTime = Time.time;
            dashRequest = false;

            if (dashSource != null) dashSource.Play();
        }
    }

    // --- COLLISION LOGIC ---

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Pick Up"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            CheckWin();

            if (pickupSource != null) pickupSource.Play();
        }
        else if (other.gameObject.CompareTag("Trap"))
        {
            TakeDamage();
        }
    }

    // --- GAMEPLAY FUNCTIONS ---

    void TakeDamage()
    {
        currentHealth--;

        if (damageSource != null) damageSource.Play();
        UpdateHealthUI();

        if (currentHealth > 0)
        {
            Debug.Log("Hurt! Respawning...");
            Respawn();
        }
        else
        {
            Debug.Log("Out of lives!");
            Die(); 
        }
    }

    void Respawn()
    {
        if (respawnSource != null)
        {
            respawnSource.Play();
        }
        
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero; 
        rb.angularVelocity = Vector3.zero;
    }

    public void Die()
    {
        StartCoroutine(PlayLoseAndRestart());
    }

    IEnumerator PlayLoseAndRestart()
    {
        Debug.Log("GAME OVER - Playing Sound...");

        if (loseSource != null)
        {
            loseSource.Play();
        }

        rb.linearVelocity = Vector3.zero; 
        rb.isKinematic = true;            
        
        float waitTime = 1.0f; 
        if (loseSource != null && loseSource.clip != null)
        {
            waitTime = loseSource.clip.length; 
        }

        yield return new WaitForSeconds(waitTime);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void CheckWin()
    {
        if (count >= totalPickups)
        {
            // --- NEW: Toggle the win state ---
            isGameWon = true;

            if (winText != null)
            {
                winText.gameObject.SetActive(true);
                // --- NEW: Added instruction for the player ---
                winText.text = "YOU WIN!\nPress 'R' to Restart"; 
                if (winSource != null) winSource.Play();
            }
            Time.timeScale = 0f;
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString() + " / " + totalPickups.ToString();
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
            healthText.text = "Health: " + currentHealth.ToString();
    }
}