using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyPatrol : MonoBehaviour
{
    public float patrolSpeed = 3f;
    public float chaseSpeed = 5.5f;
    public float aggroRadius = 8f;
    private int direction = -1;
    private Rigidbody2D rb;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public Transform wallCheck;
    public float checkRadius = 0.2f;
    private Vector3 startPos;
    
    private bool isChasing = false;
    private Transform playerTarget;
    private SpriteRenderer sr;

    void Start()
    {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.gravityScale = 3f;
        
        if (groundLayer.value == 0) groundLayer = LayerMask.GetMask("Default");
        
        sr = GetComponent<SpriteRenderer>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (playerTarget == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTarget = p.transform;
        }

        // 1. AI Logic (Sensors & State Machine)
        if (playerTarget != null)
        {
            float dist = Vector2.Distance(transform.position, playerTarget.position);
            if (dist < aggroRadius && Mathf.Abs(playerTarget.position.y - transform.position.y) < 3f)
            {
                if (!isChasing)
                {
                    isChasing = true;
                    if (sr != null) sr.color = new Color(1f, 0.6f, 0.6f); // Se vuelve rojo enfadado
                }
                
                int targetDir = (playerTarget.position.x > transform.position.x) ? 1 : -1;
                if (direction != targetDir)
                {
                    direction = targetDir;
                    Vector3 s = transform.localScale;
                    s.x = Mathf.Abs(s.x) * -direction;
                    transform.localScale = s;
                }
            }
            else
            {
                if (isChasing)
                {
                    isChasing = false;
                    if (sr != null) sr.color = Color.white; // Se calma
                }
            }
        }

        float currentSpeed = isChasing ? chaseSpeed : patrolSpeed;

        // 2. Physics & Safety (Edge detection)
        Vector3 groundPos = groundCheck != null ? groundCheck.position : transform.position + new Vector3(direction * 0.5f, -0.6f, 0);
        bool isGroundAhead = Physics2D.OverlapCircle(groundPos, checkRadius, groundLayer);

        Vector3 wallPos = wallCheck != null ? wallCheck.position : transform.position + new Vector3(direction * 0.6f, 0, 0);
        bool isWallAhead = Physics2D.OverlapCircle(wallPos, checkRadius, groundLayer);

        if (!isGroundAhead || isWallAhead)
        {
            if (isChasing && !isGroundAhead)
            {
                // Modo Caza: Se detiene en el borde del abismo (no se suicida)
                currentSpeed = 0f;
            }
            else
            {
                // Modo Patrulla: Da la vuelta
                direction *= -1;
                Vector3 scaler = transform.localScale;
                scaler.x = Mathf.Abs(scaler.x) * -direction;
                transform.localScale = scaler;
            }
        }

        rb.linearVelocity = new Vector2(direction * currentSpeed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // If player falls on top, enemy dies
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    PlayerController2D playerScript = collision.gameObject.GetComponent<PlayerController2D>();
                    if (playerScript != null) playerScript.Bounce();
                    Die();
                    return;
                }
            }
            
            // Otherwise, player takes damage
            PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
            if (player != null && !player.isInvincible)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoseLife("¡GOLPE FATAL!");
                }
            }
        }
    }

    public void Die()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(5);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosionSound();
        gameObject.SetActive(false);
    }

    public void ResetEnemy()
    {
        transform.position = startPos;
        direction = -1;
        isChasing = false;
        if (sr != null) sr.color = Color.white;
        gameObject.SetActive(true);
        if (rb != null) rb.linearVelocity = Vector2.zero;
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
}
