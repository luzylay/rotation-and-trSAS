using UnityEngine;

public abstract class ItemBase : MonoBehaviour
{
    public bool isMainChaosObject = false;

    public abstract void OnDestroyedByPlayer();
    public abstract void OnPlayerTouched(PlayerController2D player);
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController2D pc = collision.GetComponent<PlayerController2D>();
        if (pc != null)
        {
            OnPlayerTouched(pc);
        }
    }
    
    protected virtual void DestroySelf()
    {
        if (isMainChaosObject && ChaosContainer.Instance != null)
        {
            ChaosContainer.Instance.OnItemDestroyed();
        }
        
        if (!(this is BombItem) && AudioManager.Instance != null)
        {
            if (this is HeartItem || this is AppleItem || this is ShieldItem || this is SandglassItem)
            {
                AudioManager.Instance.PlayPickupSound();
            }
        }
        
        Destroy(gameObject);
    }
}

public class HeartItem : ItemBase
{
    private float time;
    void Update()
    {
        // Latido continuo
        time += Time.deltaTime;
        float scale = 1f + Mathf.Sin(time * 10f) * 0.1f;
        transform.localScale = new Vector3(scale, scale, 1f);
        
        // Flota con suavidad
        transform.position += new Vector3(0, Mathf.Cos(time * 2f) * 0.5f * Time.deltaTime, 0);
    }

    public override void OnDestroyedByPlayer()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.GainLife();
            GameManager.Instance.AddScore(2);
        }
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // El gato ignora el corazón si solo camina sobre él, requiere zarpazo
    }
}

public class CloudItem : ItemBase
{
    private float moveSpeed = 2f;
    private float currentDirX = 0f;

    void Start()
    {
        InvokeRepeating("ChangeDirection", 0f, 0.5f);
    }

    void ChangeDirection()
    {
        currentDirX = Random.Range(-2f, 2f);
    }

    void Update()
    {
        transform.position += new Vector3(currentDirX * moveSpeed * Time.deltaTime, 0, 0);
    }

    public override void OnDestroyedByPlayer()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
        
        // Efecto de niebla momentáneo
        GameObject fog = new GameObject("FogEffect");
        SpriteRenderer sr = fog.AddComponent<SpriteRenderer>();
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, new Color(1f, 1f, 1f, 0.7f));
        tex.Apply();
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        fog.transform.localScale = new Vector3(100f, 100f, 1f);
        fog.transform.position = Camera.main != null ? Camera.main.transform.position + new Vector3(0,0,5) : transform.position;
        sr.sortingOrder = 10;
        Destroy(fog, 2.0f); // Se disipa en 2 segundos
        
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Requiere zarpazo
    }
}

public class AppleItem : ItemBase
{
    private float moveSpeed = 8f;
    private Transform playerTransform;
    private float lifeTimer = 10f; // Para evitar que se acumulen si el jugador no las agarra

    void Start()
    {
        GameObject p = GameObject.Find("PlayerCat");
        if (p != null) playerTransform = p.transform;
    }

    void Update()
    {
        if (playerTransform != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);
        }

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0)
        {
            DestroySelf();
        }
    }

    public override void OnDestroyedByPlayer()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(3);
        if (GameManager.Instance != null) GameManager.Instance.AddLevelTime(5f);
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Requiere zarpazo
    }
}

public class CandleItem : ItemBase
{
    void Start()
    {
        InvokeRepeating("Flicker", 0f, 0.2f);
    }

    void Flicker()
    {
        float scale = Random.Range(0.8f, 1.2f);
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public override void OnDestroyedByPlayer()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
        
        // Explosión en área
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, 5f);
        foreach (Collider2D hit in hitEnemies)
        {
            EnemyPatrol enemy = hit.GetComponent<EnemyPatrol>();
            if (enemy != null)
            {
                enemy.Die();
            }
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosionSound();
        
        // Temblor de pantalla al detonar vela
        CameraFollow2D cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
        if (cam != null) cam.TriggerShake(0.3f, 0.2f);
        
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Requiere zarpazo
    }
}

public class BombItem : ItemBase
{
    private float fuseTime = 2.0f;
    private SpriteRenderer sr;
    private Transform playerTrans;
    private bool isTicking = false;
    private float time;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        GameObject p = GameObject.Find("PlayerCat");
        if (p != null) playerTrans = p.transform;
    }

    void Update()
    {
        if (!isTicking && playerTrans != null && Vector2.Distance(transform.position, playerTrans.position) < 3.5f)
        {
            isTicking = true;
        }

        if (isTicking)
        {
            fuseTime -= Time.deltaTime;
            if (sr != null) sr.color = (fuseTime % 0.2f < 0.1f) ? Color.red : Color.black;
            
            time += Time.deltaTime;
            float scale = 1f + Mathf.Sin(time * 20f) * 0.15f;
            transform.localScale = new Vector3(scale, scale, 1f);
            
            if (fuseTime <= 0)
            {
                Explode();
            }
        }
    }

    private void Explode()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayExplosionSound();
        }

        CameraFollow2D cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
        if (cam != null) cam.TriggerShake(0.5f, 0.4f);

        // El escudo protege contra la bomba
        PlayerController2D pc = FindAnyObjectByType<PlayerController2D>();
        if (pc != null && pc.isInvincible)
        {
            // Protegido!
        }
        else if (GameManager.Instance != null) 
        {
            GameManager.Instance.LoseLife("¡EXPLOSIÓN DE BOMBA!");
        }
        DestroySelf();
    }

    public override void OnDestroyedByPlayer()
    {
        // Se desactiva con éxito desde lejos
        if (GameManager.Instance != null) GameManager.Instance.AddScore(2);
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Explotar inmediatamente al tocar
        Explode();
    }
}

public class SandglassItem : ItemBase
{
    void Update()
    {
        transform.Rotate(0, 0, -180f * Time.deltaTime);
    }

    public override void OnDestroyedByPlayer()
    {
        if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
        if (GameManager.Instance != null) GameManager.Instance.AddLevelTime(15f); // Adds 15 seconds to the level timer
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Requiere zarpazo
    }
}

public class ShieldItem : ItemBase
{
    private float time;

    void Update()
    {
        time += Time.deltaTime;
        transform.position += new Vector3(0, Mathf.Cos(time * 3f) * 0.5f * Time.deltaTime, 0);
        transform.Rotate(0, 0, 90f * Time.deltaTime);
    }

    public override void OnDestroyedByPlayer()
    {
        PlayerController2D pc = FindAnyObjectByType<PlayerController2D>();
        if (pc != null)
        {
            pc.ActivateShield(5f);
        }
        if (GameManager.Instance != null) GameManager.Instance.AddScore(1);
        DestroySelf();
    }

    public override void OnPlayerTouched(PlayerController2D player)
    {
        // Requiere zarpazo
    }
}
