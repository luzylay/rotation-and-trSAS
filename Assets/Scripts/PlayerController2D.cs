using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    public float moveSpeedVal = 9f;
    public float jumpForceVal = 12f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public float attackRange = 1.5f;
    public LayerMask attackableLayer;

    public float coyoteTime = 0.08f;
    private float coyoteTimeCounter;

    public float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;

    public float fallMultiplier = 2.5f;
    private Vector2 visualScale = Vector2.one;
    private bool wasGrounded;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private bool attackRequested;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 3f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.freezeRotation = true;
        }
        sr = GetComponent<SpriteRenderer>();
        
        if (groundLayer.value == 0) groundLayer = ~0; // Default to all layers
        if (attackableLayer.value == 0) attackableLayer = ~0; // Default to all layers
    }

    public bool isInvincible = false;
    private float invincibilityTimer = 0f;

    void Update()
    {
        if (Time.timeScale == 0f) return;

        horizontalInput = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) horizontalInput += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) horizontalInput -= 1f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                PerformAttack();
            }

            // Variable jump height
            if ((Keyboard.current.spaceKey.wasReleasedThisFrame || Keyboard.current.wKey.wasReleasedThisFrame) && rb != null && rb.linearVelocity.y > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                coyoteTimeCounter = 0f;
            }
        }
        
        // Ground check for coyote time
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        }
        else
        {
            // Fallback dynamically calculated from collider size
            BoxCollider2D myCol = GetComponent<BoxCollider2D>();
            float bottomOffset = (myCol != null) ? (myCol.size.y * 0.5f) : 0.85f;
            isGrounded = Physics2D.OverlapCircle(transform.position + Vector3.down * bottomOffset, 0.15f, groundLayer);
        }

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // Apply jump immediately in Update for perfect responsiveness
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f && rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForceVal);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
            
            // Squash and Stretch: Stretch on jump
            visualScale = new Vector2(0.6f, 1.4f);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayJumpSound();
            }
        }

        // --- GAME FEEL: SQUASH & STRETCH LOGIC ---
        if (!wasGrounded && isGrounded)
        {
            // Landed! Squash!
            visualScale = new Vector2(1.4f, 0.6f);
        }
        
        if (!isGrounded && rb != null)
        {
            if (rb.linearVelocity.y > 0)
                visualScale = Vector2.Lerp(visualScale, new Vector2(0.8f, 1.2f), Time.deltaTime * 5f);
            else
                visualScale = Vector2.Lerp(visualScale, new Vector2(1.1f, 0.9f), Time.deltaTime * 5f);
        }

        wasGrounded = isGrounded;

        // Recover visual scale to normal
        visualScale = Vector2.Lerp(visualScale, Vector2.one, Time.deltaTime * 12f);

        // Apply flip and scale
        float currentDir = Mathf.Sign(transform.localScale.x);
        if (horizontalInput > 0) currentDir = 1f;
        else if (horizontalInput < 0) currentDir = -1f;
        
        transform.localScale = new Vector3(visualScale.x * currentDir, visualScale.y, 1f);
        
        // --- GAME FEEL: PROCEDURAL WOBBLE (Walk Animation) ---
        if (isGrounded && Mathf.Abs(rb.linearVelocity.x) > 0.5f)
        {
            float wobble = Mathf.Sin(Time.time * 15f) * 12f; // Rotate back and forth 12 degrees
            if (sr != null) sr.transform.localRotation = Quaternion.Euler(0, 0, wobble);
        }
        else
        {
            if (sr != null) sr.transform.localRotation = Quaternion.Lerp(sr.transform.localRotation, Quaternion.identity, Time.deltaTime * 15f);
        }
        // -----------------------------------------------------

        if (Keyboard.current.eKey.wasPressedThisFrame || 
            (Keyboard.current.zKey != null && Keyboard.current.zKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame))
        {
            PerformAttack();
        }

        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            // Parpadeo azul para el escudo
            if (sr != null) sr.color = (invincibilityTimer % 0.2f < 0.1f) ? Color.cyan : Color.white;
            
            IgnoreEnemyCollisions(true);

            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
                if (sr != null) sr.color = Color.white;
                IgnoreEnemyCollisions(false);
            }
        }

        // Kill Z - if player falls out of bounds
        if (transform.position.y < -15f)
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetLevel();
        }
    }

    public void ActivateShield(float duration)
    {
        isInvincible = true;
        invincibilityTimer = duration;
    }

    private void IgnoreEnemyCollisions(bool ignore)
    {
        Collider2D myCol = GetComponent<Collider2D>();
        if (myCol == null) return;
        
        EnemyPatrol[] enemies = FindObjectsByType<EnemyPatrol>(FindObjectsInactive.Exclude);
        foreach (var e in enemies)
        {
            Collider2D enemyCol = e.GetComponent<Collider2D>();
            if (enemyCol != null)
            {
                Physics2D.IgnoreCollision(myCol, enemyCol, ignore);
            }
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Progressive Movement (Aceleración progresiva)
        float targetSpeed = horizontalInput * moveSpeedVal;
        float currentSpeed = rb.linearVelocity.x;
        float accelRate = 40f; // Aceleración
        rb.linearVelocity = new Vector2(Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.fixedDeltaTime), rb.linearVelocity.y);
        
        // GAME FEEL: Fall Multiplier
        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = 3f * fallMultiplier;
        }
        else
        {
            rb.gravityScale = 3f; // Gravedad base
        }
    }

    public void Bounce()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForceVal * 0.8f);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJumpSound();
        }
    }

    void PerformAttack()
    {
        float dirX = Mathf.Sign(transform.localScale.x);
        Vector3 attackPos = transform.position + new Vector3(dirX * 0.8f, 0, 0); // Más cerca del jugador

        // Efecto visual de zarpazo
        GameObject slash = new GameObject("SlashEffect");
        slash.transform.position = attackPos;
        SpriteRenderer srSlash = slash.AddComponent<SpriteRenderer>();
        Texture2D tex = new Texture2D(4, 16);
        for(int y=0;y<16;y++) for(int x=0;x<4;x++) tex.SetPixel(x,y,new Color(1f, 1f, 1f, 0.8f));
        tex.Apply();
        srSlash.sprite = Sprite.Create(tex, new Rect(0,0,4,16), new Vector2(0.5f,0.5f), 32);
        srSlash.sortingOrder = 10;
        slash.transform.rotation = Quaternion.Euler(0, 0, dirX < 0 ? 15f : -15f);
        Destroy(slash, 0.15f);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayPickupSound();

        // OverlapCircle abarca un radio mucho más grande (attackRange * 1.2f) para que golpear sea cómodo
        Collider2D[] targets = Physics2D.OverlapCircleAll(attackPos, attackRange * 1.2f, attackableLayer);
        foreach (Collider2D target in targets)
        {
            EnemyPatrol enemy = target.GetComponent<EnemyPatrol>();
            if (enemy != null)
            {
                enemy.Die();
                continue;
            }

            // Destroy specific items or objects tagged as Chaos
            ItemBase item = target.GetComponent<ItemBase>();
            if (target.name.Contains("Chaos") || item != null)
            {
                if (item != null)
                {
                    item.OnDestroyedByPlayer();
                }
                else if (ChaosContainer.Instance != null)
                {
                    ChaosContainer.Instance.DestroyCurrentObject();
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Hazard"))
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetLevel();
        }
        else if (collision.CompareTag("Goal"))
        {
            if (GameManager.Instance != null) GameManager.Instance.WinGame();
        }
    }
}