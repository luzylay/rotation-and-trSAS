using UnityEngine;

public class ChaosContainer : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject gameManager;
    public GameObject destroyEffectPrefab;

    public static ChaosContainer Instance;

    // Prefabs to spawn, will be set in editor or created dynamically
    public GameObject heartPrefab;
    public GameObject cloudPrefab;
    public GameObject applePrefab;
    public GameObject candlePrefab;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private float rainInterval = 1.6f;
    private float rainTimer = 0f;

    private void Start()
    {
        ResetAndSpawnLevelItems();
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.enabled) return;

        // Lluvia dinámica de juguetes sobre el jugador
        rainTimer += Time.deltaTime;
        if (rainTimer >= rainInterval)
        {
            rainTimer = 0f;
            SpawnFallingToy();
        }
    }

    private void SpawnFallingToy()
    {
        GameObject player = GameObject.Find("PlayerCat");
        if (player == null) return;

        float spawnX = player.transform.position.x + Random.Range(-3f, 3f);
        float spawnY = player.transform.position.y + 6.0f; // Justo arriba del rango de la cámara
        Vector3 spawnPosition = new Vector3(Mathf.Clamp(spawnX, -10f, 130f), spawnY, 0f);

        string[] toyTypes = { "Apple", "Heart", "Sandglass", "Shield", "Candle", "Bomb" };
        string chosenType = toyTypes[Random.Range(0, toyTypes.Length)];

        GameObject toy = SpawnItemAt(chosenType, spawnPosition);
        
        // Hacer que flote lentamente
        Rigidbody2D rb = toy.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0.35f; 
        }

        // Se destruye solo tras 6 segundos si el gato lo ignora
        Destroy(toy, 6.0f);
    }

    public void ResetAndSpawnLevelItems()
    {
        // Limpiar cualquier objeto existente
        ItemBase[] items = FindObjectsByType<ItemBase>(FindObjectsInactive.Exclude);
        foreach(ItemBase item in items) 
        {
            Destroy(item.gameObject);
        }

        // --- DISEÑO DE NIVEL ESTÁTICO ---
        // 1. Manzanas debajo de los árboles
        float[] appleX = { 20f, 24f, 50f, 54f, 70f, 74f, 83f, 87f, 103f, 107f };
        foreach(float x in appleX)
        {
            float y = (x > 75 && x < 85) ? -1.5f : -2.5f; // Ajustado a la altura del terreno
            SpawnItemAt("Apple", new Vector3(x, y, 0f));
        }

        // 2. Corazones en plataformas altas
        SpawnItemAt("Heart", new Vector3(17f, -1.0f, 0f)); // Plataforma Gap 1
        SpawnItemAt("Heart", new Vector3(62f, -1.0f, 0f)); // Plataforma Gap 3

        // 3. Relojes en zonas de salto
        SpawnItemAt("Sandglass", new Vector3(38f, 0f, 0f));  // Plataforma Gap 2
        SpawnItemAt("Sandglass", new Vector3(94f, 1f, 0f));  // Plataforma Gap 4

        // 4. Escudos antes de los Slimes
        SpawnItemAt("Shield", new Vector3(12f, -2.5f, 0f)); // Antes de Slime 1 (X=28)
        SpawnItemAt("Shield", new Vector3(46f, -1.5f, 0f)); // Antes de Slime 2 (X=55)

        // 5. Velas explosivas cerca de los Slimes
        SpawnItemAt("Candle", new Vector3(25f, -2.5f, 0f)); // Cerca de Slime 1 (X=28)
        SpawnItemAt("Candle", new Vector3(51f, -1.5f, 0f)); // Cerca de Slime 2 (X=55)
        SpawnItemAt("Candle", new Vector3(75f, -1.0f, 0f)); // Cerca de Slime 3 (X=78)

        // 6. Bombas (minas de proximidad) en el camino
        SpawnItemAt("Bomb", new Vector3(31f, -2.5f, 0f));
        SpawnItemAt("Bomb", new Vector3(67f, -2.5f, 0f));
        SpawnItemAt("Bomb", new Vector3(89f, -1.5f, 0f));
        SpawnItemAt("Bomb", new Vector3(100f, -2.5f, 0f));
    }

    public GameObject SpawnItemAt(string type, Vector3 position)
    {
        GameObject newObj = new GameObject(type + "Item");
        newObj.transform.position = position;
        newObj.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
        
        Rigidbody2D itemRb = newObj.AddComponent<Rigidbody2D>();
        itemRb.gravityScale = 0f;
        itemRb.linearVelocity = Vector2.zero;

        BoxCollider2D col = newObj.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.8f, 1.8f);
        col.isTrigger = true;

        SpriteRenderer sr = newObj.AddComponent<SpriteRenderer>();
        newObj.AddComponent<DropShadow2D>();

        Sprite importedSprite = Resources.Load<Sprite>("ImportedSprites/" + type);
        if (importedSprite != null)
        {
            sr.sprite = importedSprite;
            sr.sortingOrder = 5;
        }

        if (type == "Heart") newObj.AddComponent<HeartItem>();
        else if (type == "Cloud") newObj.AddComponent<CloudItem>();
        else if (type == "Apple") newObj.AddComponent<AppleItem>();
        else if (type == "Candle") newObj.AddComponent<CandleItem>();
        else if (type == "Bomb") newObj.AddComponent<BombItem>();
        else if (type == "Shield") newObj.AddComponent<ShieldItem>();
        else if (type == "Sandglass") newObj.AddComponent<SandglassItem>();

        return newObj;
    }

    // Mantener la firma vieja por compatibilidad con scripts antiguos de GameManager/Items
    public void OnItemDestroyed() {}
    public void SpawnRandomObject() {}
    public void DestroyCurrentObject() {}
}