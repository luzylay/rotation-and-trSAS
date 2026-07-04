using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuUI;
    public GameObject creditsUI;

    private bool isGameStarted = false;
    private bool showingCredits = false;
    private float inputCooldown = 0f;

    private void Start()
    {
        // Pause the game initially
        Time.timeScale = 0f;
        
        if (mainMenuUI != null) mainMenuUI.SetActive(true);
        if (creditsUI != null) creditsUI.SetActive(false);
    }

    private void Update()
    {
        if (isGameStarted) return;

        if (inputCooldown > 0f)
        {
            inputCooldown -= Time.unscaledDeltaTime;
            return; // Prevent immediate inputs after showing menu
        }

        if (Keyboard.current != null)
        {
            if (!showingCredits)
            {
                if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    StartGame();
                }
                else if (Keyboard.current.cKey.wasPressedThisFrame)
                {
                    ToggleCredits();
                }
            }
            else
            {
                if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.cKey.wasPressedThisFrame)
                {
                    ToggleCredits();
                }
            }
        }
    }

    private void StartGame()
    {
        isGameStarted = true;
        
        if (mainMenuUI != null) mainMenuUI.SetActive(false);
        if (creditsUI != null) creditsUI.SetActive(false);
        
        Time.timeScale = 1f;
    }

    public void OnPlayClicked()
    {
        if (inputCooldown <= 0f) StartGame();
    }

    public void OnInstructionsClicked()
    {
        if (inputCooldown <= 0f) ToggleCredits();
    }

    public void OnCloseInstructionsClicked()
    {
        if (inputCooldown <= 0f) ToggleCredits();
    }

    private void ToggleCredits()
    {
        showingCredits = !showingCredits;
        if (creditsUI != null) creditsUI.SetActive(showingCredits);
        if (mainMenuUI != null) mainMenuUI.SetActive(!showingCredits);
    }

    public void ShowMainMenu()
    {
        isGameStarted = false;
        showingCredits = false;
        inputCooldown = 0.5f; // Wait half a second before accepting inputs again
        if (mainMenuUI != null) mainMenuUI.SetActive(true);
        if (creditsUI != null) creditsUI.SetActive(false);
        Time.timeScale = 0f;
    }
}
