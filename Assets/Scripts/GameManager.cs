using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject maxLives;
    public GameObject roundDuration;
    public GameObject player;
    public GameObject chaosContainer;

    public int maxLivesValue = 3;
    public int currentLives;
    public int score;
    public int targetWinScore = 10;
    public Transform playerSpawnPoint;

    // --- GAMEPLAY REDESIGN: FELINE ENERGY ---
    public float felineEnergy = 8f;
    public float maxFelineEnergy = 8f;

    public void AddLevelTime(float amount)
    {
        felineEnergy = Mathf.Min(maxFelineEnergy, felineEnergy + amount);
    }
    // --------------------------------------

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        currentLives = maxLivesValue;
        score = 0;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLivesText(currentLives, maxLivesValue);
            UIManager.Instance.UpdateScore(score);
        }
        
        MainMenuManager menu = FindAnyObjectByType<MainMenuManager>();
        if (menu == null)
        {
            Time.timeScale = 1f;
        }
    }

    public void AddScore(int points = 1)
    {
        score += points;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(score);
        }
    }

    public void GainLife()
    {
        if (currentLives < maxLivesValue)
        {
            currentLives++;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateLivesText(currentLives, maxLivesValue);
            }
        }
    }

    private float resetDelayTimer = 0f;
    private bool isResetting = false;

    public void LoseLife(string reason = "")
    {
        if (isResetting) return;

        currentLives -= 1;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateLivesText(currentLives, maxLivesValue);
            if (!string.IsNullOrEmpty(reason))
            {
                UIManager.Instance.ShowDamageText(reason);
            }
        }
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosionSound();
        
        CameraFollow2D cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
        if (cam != null) cam.TriggerShake(0.5f, 0.4f);

        if (currentLives <= 0)
        {
            GameOver();
        }
        else
        {
            isResetting = true;
            resetDelayTimer = 1.5f;
            
            // Congelar al jugador para la secuencia de muerte
            if (player != null)
            {
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
                PlayerController2D pc = player.GetComponent<PlayerController2D>();
                if (pc != null) pc.enabled = false;
            }
        }
    }

    public void ResetLevel()
    {
        LoseLife("¡CAÍDA AL VACÍO!");
    }

    public void PerformResetLevel()
    {
        if (currentLives <= 0)
        {
            GameOver();
        }
        else
        {
            if (player != null && playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                }
            }

            // Reset Level Timer
            felineEnergy = maxFelineEnergy;

            // Limpiar objetos del caos y esparcir los nuevos de forma fija
            ItemBase[] items = FindObjectsByType<ItemBase>(FindObjectsInactive.Exclude);
            foreach(ItemBase item in items) 
            {
                Destroy(item.gameObject);
            }
            if (ChaosContainer.Instance != null) 
            {
                ChaosContainer.Instance.ResetAndSpawnLevelItems();
            }

            // Resucitar enemigos (State Reset)
            EnemyPatrol[] enemies = FindObjectsByType<EnemyPatrol>(FindObjectsInactive.Include);
            foreach(EnemyPatrol enemy in enemies) 
            {
                enemy.ResetEnemy();
            }

            // Snap Camera
            CameraFollow2D camFollow = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
            if (camFollow != null) camFollow.SnapToTarget();
        }
    }

    public void WinGame()
    {
        isGameWon = true;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowWinText(true);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWinSound();
        }
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        isGameOver = true;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOverText(true);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOverSound();
        }
        Time.timeScale = 0f;
    }

    private bool isPaused = false;
    private bool isGameOver = false;
    private bool isGameWon = false;

    private void Update()
    {
        if (isResetting)
        {
            resetDelayTimer -= Time.deltaTime;
            if (resetDelayTimer <= 0)
            {
                isResetting = false;
                if (player != null)
                {
                    PlayerController2D pc = player.GetComponent<PlayerController2D>();
                    if (pc != null) pc.enabled = true;
                }
                PerformResetLevel();
            }
            return; // Bloquear inputs mientras mueres
        }

        // --- GAMEPLAY REDESIGN: Decrement level timer ---
        if (!isGameOver && !isGameWon && !isPaused)
        {
            felineEnergy -= Time.deltaTime;
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateTimerBar(felineEnergy / maxFelineEnergy);
            }
            if (felineEnergy <= 0f)
            {
                LoseLife("¡TE ABURRISTE!");
            }
        }
        // ------------------------------------------------

        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame || UnityEngine.InputSystem.Keyboard.current.pKey.wasPressedThisFrame)
            {
                if (!isGameOver && !isGameWon)
                {
                    isPaused = !isPaused;
                    Time.timeScale = isPaused ? 0f : 1f;
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.ShowPauseText(isPaused);
                    }
                }
            }

            if (isPaused && !isGameOver && !isGameWon)
            {
                if (UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
                {
                    // Force a Game Over logic to trigger a restart, or just do the soft reset here directly.
                    // For simplicity, we just trigger Game Over so the user can press Space to go to main menu.
                    // Actually, let's just Soft Restart right here.
                    isPaused = false;
                    Time.timeScale = 1f;
                    if (UIManager.Instance != null) UIManager.Instance.ShowPauseText(false);
                    PerformResetLevel(); // Just lose a life? No, restart the whole game.
                    currentLives = 0;
                    GameOver();
                }
            }

            if (Time.timeScale == 0f && (isGameOver || isGameWon))
            {
                if (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    // Soft Restart
                    currentLives = maxLivesValue;
                    score = 0;
                    felineEnergy = maxFelineEnergy;
                    isGameOver = false;
                    isGameWon = false;
                    isPaused = false;
                    
                    if (UIManager.Instance != null)
                    {
                        UIManager.Instance.UpdateLivesText(currentLives, maxLivesValue);
                        UIManager.Instance.UpdateScore(score);
                        UIManager.Instance.ShowWinText(false);
                        UIManager.Instance.ShowGameOverText(false);
                    }
                    
                    if (player != null && playerSpawnPoint != null)
                    {
                        player.transform.position = playerSpawnPoint.position;
                        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                        if (rb != null) rb.linearVelocity = Vector2.zero;
                    }
                    
                    // Cleanup Chaos Items
                    ItemBase[] items = FindObjectsByType<ItemBase>(FindObjectsInactive.Exclude);
                    foreach(ItemBase item in items) {
                        Destroy(item.gameObject);
                    }
                    if (ChaosContainer.Instance != null) ChaosContainer.Instance.ResetAndSpawnLevelItems();

                    // Resucitar enemigos (State Reset)
                    EnemyPatrol[] enemies = FindObjectsByType<EnemyPatrol>(FindObjectsInactive.Include);
                    foreach(EnemyPatrol enemy in enemies) 
                    {
                        enemy.ResetEnemy();
                    }

                    // Snap Camera
                    CameraFollow2D camFollow = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
                    if (camFollow != null) camFollow.SnapToTarget();
                    
                    MainMenuManager mainMenu = FindAnyObjectByType<MainMenuManager>();
                    if (mainMenu != null) mainMenu.ShowMainMenu();
                    else Time.timeScale = 1f;
                }
            }
        }
    }

    public void OnRestartClicked()
    {
        if (Time.timeScale == 0f && (isGameOver || isGameWon))
        {
            // Soft Restart
            currentLives = maxLivesValue;
            score = 0;
            felineEnergy = maxFelineEnergy;
            isGameOver = false;
            isGameWon = false;
            isPaused = false;
            
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateLivesText(currentLives, maxLivesValue);
                UIManager.Instance.UpdateScore(score);
                UIManager.Instance.ShowWinText(false);
                UIManager.Instance.ShowGameOverText(false);
            }
            
            if (player != null && playerSpawnPoint != null)
            {
                player.transform.position = playerSpawnPoint.position;
                Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
            
            // Cleanup Chaos Items
            ItemBase[] items = FindObjectsByType<ItemBase>(FindObjectsInactive.Exclude);
            foreach(ItemBase item in items) {
                Destroy(item.gameObject);
            }
            if (ChaosContainer.Instance != null) ChaosContainer.Instance.ResetAndSpawnLevelItems();

            // Resucitar enemigos (State Reset)
            EnemyPatrol[] enemies = FindObjectsByType<EnemyPatrol>(FindObjectsInactive.Include);
            foreach(EnemyPatrol enemy in enemies) 
            {
                enemy.ResetEnemy();
            }

            // Snap Camera
            CameraFollow2D camFollow = Camera.main != null ? Camera.main.GetComponent<CameraFollow2D>() : null;
            if (camFollow != null) camFollow.SnapToTarget();
            
            MainMenuManager mainMenu = FindAnyObjectByType<MainMenuManager>();
            if (mainMenu != null) mainMenu.ShowMainMenu();
            else Time.timeScale = 1f;
        }
    }
}