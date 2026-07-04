using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Text livesText;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject winTextObject;
    [SerializeField] private GameObject gameOverTextObject;
    [SerializeField] private GameObject pauseTextObject;
    [SerializeField] private Image timerBarImage;

    public GameObject winText;
    public GameObject failText;
    public GameObject pauseText;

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
        if (winTextObject != null)
        {
            winTextObject.SetActive(false);
        }
        if (gameOverTextObject != null)
        {
            gameOverTextObject.SetActive(false);
        }
        if (winText != null)
        {
            winText.SetActive(false);
        }
        if (failText != null)
        {
            failText.SetActive(false);
        }

        if (timerBarImage != null)
        {
            timerBarImage.fillAmount = 1.0f;
        }
    }

    private float targetLivesScale = 1f;
    private float currentLivesScale = 1f;

    public void UpdateLivesText(int currentLives, int maxLives = 3)
    {
        if (livesText != null)
        {
            string hearts = "";
            for (int i = 0; i < maxLives; i++)
            {
                if (i < currentLives)
                    hearts += "♥"; // Lleno
                else
                    hearts += "♡"; // Vacío/Oscurecido
            }
            livesText.text = "LIVES: <color=#ff0000>" + hearts + "</color>";
            targetLivesScale = 1.5f; // Jump effect
        }
    }

    private float targetScoreScale = 1f;
    private float currentScoreScale = 1f;

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE: " + score.ToString();
            targetScoreScale = 1.5f; // Jump effect
        }
    }

    public void UpdateTimerBar(float fillValue)
    {
        if (timerBarImage != null)
        {
            timerBarImage.fillAmount = Mathf.Clamp01(fillValue);
            
            // GDD Colors: Green (>2s), Yellow (#FFD166 <=2s), Red (#EF476F <=1s)
            Color greenColor = new Color(0.2f, 0.8f, 0.2f);
            Color yellowColor = Color.yellow;
            Color redColor = Color.red;

            ColorUtility.TryParseHtmlString("#FFD166", out yellowColor);
            ColorUtility.TryParseHtmlString("#EF476F", out redColor);

            if (fillValue > 0.5f)
            {
                timerBarImage.color = greenColor;
            }
            else if (fillValue > 0.25f)
            {
                timerBarImage.color = yellowColor;
            }
            else
            {
                timerBarImage.color = redColor;
            }
        }
    }

    private void Update()
    {
        // 1. Text Juice (Bop effect)
        if (livesText != null)
        {
            targetLivesScale = Mathf.Lerp(targetLivesScale, 1f, Time.unscaledDeltaTime * 10f);
            currentLivesScale = Mathf.Lerp(currentLivesScale, targetLivesScale, Time.unscaledDeltaTime * 15f);
            livesText.transform.localScale = new Vector3(currentLivesScale, currentLivesScale, 1f);
        }

        if (scoreText != null)
        {
            targetScoreScale = Mathf.Lerp(targetScoreScale, 1f, Time.unscaledDeltaTime * 10f);
            currentScoreScale = Mathf.Lerp(currentScoreScale, targetScoreScale, Time.unscaledDeltaTime * 15f);
            scoreText.transform.localScale = new Vector3(currentScoreScale, currentScoreScale, 1f);
        }

        // 2. Timer Bar Anxiety (Shake and Pulse)
        if (timerBarImage != null)
        {
            float fill = timerBarImage.fillAmount;
            RectTransform rt = timerBarImage.GetComponent<RectTransform>();
            Vector2 basePos = new Vector2(0, -20);
            
            if (fill < 0.25f && fill > 0f) // Rojo: Shake extremo
            {
                float shakeX = Random.Range(-5f, 5f);
                float shakeY = Random.Range(-5f, 5f);
                rt.anchoredPosition = new Vector2(basePos.x + shakeX, basePos.y + shakeY);
                timerBarImage.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
            }
            else if (fill < 0.5f && fill > 0f) // Amarillo: Palpitación
            {
                float pulse = 1f + Mathf.Sin(Time.unscaledTime * 20f) * 0.05f;
                rt.anchoredPosition = basePos;
                timerBarImage.transform.localScale = new Vector3(pulse, pulse, 1f);
            }
            else // Verde: Normal
            {
                rt.anchoredPosition = basePos;
                timerBarImage.transform.localScale = Vector3.one;
            }
        }
    }

    public void ShowWinText(bool active)
    {
        if (winTextObject != null)
        {
            winTextObject.SetActive(active);
        }
        if (winText != null)
        {
            winText.SetActive(active);
        }
    }

    public void ShowGameOverText(bool active)
    {
        if (gameOverTextObject != null)
        {
            gameOverTextObject.SetActive(active);
        }
        if (failText != null)
        {
            failText.SetActive(active);
        }
    }

    public void ShowPauseText(bool active)
    {
        if (pauseTextObject != null)
        {
            pauseTextObject.SetActive(active);
        }
        if (pauseText != null)
        {
            pauseText.SetActive(active);
        }
    }

    private GameObject damageTextObject;
    public void ShowDamageText(string message)
    {
        if (damageTextObject == null && transform.parent != null)
        {
            damageTextObject = new GameObject("DamageText");
            damageTextObject.transform.SetParent(transform.parent, false);
            Text txt = damageTextObject.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 64;
            txt.color = Color.red;
            txt.alignment = TextAnchor.MiddleCenter;
            RectTransform rt = damageTextObject.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
        }

        if (damageTextObject != null)
        {
            damageTextObject.GetComponent<Text>().text = message;
            damageTextObject.SetActive(true);
            Invoke("HideDamageText", 1.2f);
        }
    }

    private void HideDamageText()
    {
        if (damageTextObject != null)
        {
            damageTextObject.SetActive(false);
        }
    }

    public void ShowWin()
    {
        ShowWinText(true);
    }

    public void ShowFail()
    {
        ShowGameOverText(true);
    }
}