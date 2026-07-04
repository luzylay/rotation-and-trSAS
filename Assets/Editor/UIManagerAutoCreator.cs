using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class UIManagerAutoCreator
{
    public static void CreateUIManagerGO()
    {
        // Create Canvas (if it doesn't exist)
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            // Create a new Canvas
            GameObject canvasObject = new GameObject("Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;  // Set to Screen Space
            UnityEngine.UI.CanvasScaler scaler = canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();  // Add GraphicRaycaster component
            canvasGO = canvasObject;
        }

        if (GameObject.Find("EventSystem") == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            System.Type inputModuleType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputModuleType != null) {
                eventSystem.AddComponent(inputModuleType);
            } else {
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        // Use TagHelper to add the tag for Canvas
        TagHelper.AddTagIfNotExists("Canvas");



        // Create UIManager (if it doesn't exist)
        GameObject uiManagerGO = GameObject.Find("UIManager");
        if (uiManagerGO == null)
        {
            uiManagerGO = new GameObject("UIManager");
            uiManagerGO.AddComponent<UIManager>();  // Add UIManager script
            uiManagerGO.tag = "UIManager";  // Add UIManager tag
            uiManagerGO.layer = LayerMask.NameToLayer("UI");
            Selection.activeGameObject = uiManagerGO;  // Select the created UIManager
        }

        // Set WinText and FailText for the UIManager component
        UIManager uiManagerScript = uiManagerGO.GetComponent<UIManager>();
        if (uiManagerScript != null)
        {
            GameObject winTextGO = GameObject.Find("WinText");
            if (winTextGO == null)
            {
                winTextGO = new GameObject("WinText");
                winTextGO.transform.SetParent(canvasGO.transform, false);
                RectTransform rt = winTextGO.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
                
                Image winBg = winTextGO.AddComponent<Image>();
                winBg.color = new Color(0, 0.1f, 0, 0.6f); // Greenish cinematic tint
                
                GameObject actualText = UIHelper.CreateText("WinText_Text", "¡VICTORIA!\n<size=32>Has sobrevivido al caos</size>", winTextGO.transform, 64, Color.green);
                actualText.SetActive(true);
                
                UnityEngine.UI.Button restartBtnWin = UIHelper.CreateButton("RestartWinBtn", "REINTENTAR", winTextGO.transform, new Vector2(0, -150), new Vector2(250, 60));
                
                GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
                if (gm != null) {
                    UnityEngine.Events.UnityAction restartAction = new UnityEngine.Events.UnityAction(gm.OnRestartClicked);
                    UnityEditor.Events.UnityEventTools.AddPersistentListener(restartBtnWin.onClick, restartAction);
                }
                winTextGO.SetActive(false);
            }
            uiManagerScript.winText = winTextGO;
            ReflectionHelper.SetValue(uiManagerScript, "winTextObject", winTextGO);

            GameObject failTextGO = GameObject.Find("FailText");
            if (failTextGO == null)
            {
                failTextGO = new GameObject("FailText");
                failTextGO.transform.SetParent(canvasGO.transform, false);
                RectTransform rt = failTextGO.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero;
                
                Image failBg = failTextGO.AddComponent<Image>();
                failBg.color = new Color(0.2f, 0, 0, 0.6f); // Reddish cinematic tint
                
                GameObject actualText = UIHelper.CreateText("FailText_Text", "GAME OVER\n<size=32>El caos te consumió</size>", failTextGO.transform, 64, Color.red);
                actualText.SetActive(true);
                
                UnityEngine.UI.Button restartBtnFail = UIHelper.CreateButton("RestartFailBtn", "REINTENTAR", failTextGO.transform, new Vector2(0, -150), new Vector2(250, 60));
                
                GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
                if (gm != null) {
                    UnityEngine.Events.UnityAction restartAction = new UnityEngine.Events.UnityAction(gm.OnRestartClicked);
                    UnityEditor.Events.UnityEventTools.AddPersistentListener(restartBtnFail.onClick, restartAction);
                }
                failTextGO.SetActive(false);
            }
            uiManagerScript.failText = failTextGO;
            ReflectionHelper.SetValue(uiManagerScript, "gameOverTextObject", failTextGO);

            // Create PauseText
            GameObject pauseTextGO = GameObject.Find("PauseText");
            if (pauseTextGO == null)
            {
                pauseTextGO = UIHelper.CreateText("PauseText", "PAUSA\n<size=32>[P o ESC para reanudar] | [R para Reiniciar]</size>", canvasGO.transform, 64, Color.yellow);
                pauseTextGO.SetActive(false);
            }
            uiManagerScript.pauseText = pauseTextGO;
            ReflectionHelper.SetValue(uiManagerScript, "pauseTextObject", pauseTextGO);
            
            // Create Lives Text
            GameObject livesTextGO = GameObject.Find("LivesText");
            if (livesTextGO == null)
            {
                livesTextGO = UIHelper.CreateText("LivesText", "LIVES: ♥♥♥", canvasGO.transform, 32, Color.white);
                RectTransform rect = livesTextGO.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.anchoredPosition = new Vector2(20, -20);
                rect.sizeDelta = new Vector2(400, 50);
                livesTextGO.GetComponent<Text>().alignment = TextAnchor.MiddleLeft;
                livesTextGO.SetActive(true);
            }
            ReflectionHelper.SetValue(uiManagerScript, "livesText", livesTextGO.GetComponent<Text>());
            
            // Create Score Text
            GameObject scoreTextGO = GameObject.Find("ScoreText");
            if (scoreTextGO == null)
            {
                scoreTextGO = UIHelper.CreateText("ScoreText", "SCORE: 0", canvasGO.transform, 32, Color.white);
                RectTransform rect = scoreTextGO.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(1, 1);
                rect.anchorMax = new Vector2(1, 1);
                rect.pivot = new Vector2(1, 1);
                rect.anchoredPosition = new Vector2(-20, -20);
                rect.sizeDelta = new Vector2(400, 50);
                scoreTextGO.GetComponent<Text>().alignment = TextAnchor.MiddleRight;
                scoreTextGO.SetActive(true);
            }
            ReflectionHelper.SetValue(uiManagerScript, "scoreText", scoreTextGO.GetComponent<Text>());
            
            // Create Timer Bar
            GameObject timerBarGO = GameObject.Find("TimerBar");
            if (timerBarGO == null)
            {
                timerBarGO = new GameObject("TimerBar");
                timerBarGO.transform.SetParent(canvasGO.transform, false);
                Image img = timerBarGO.AddComponent<Image>();
                img.color = Color.green;
                
                RectTransform rect = timerBarGO.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 1);
                rect.anchorMax = new Vector2(0.5f, 1);
                rect.pivot = new Vector2(0.5f, 1);
                rect.anchoredPosition = new Vector2(0, -20);
                rect.sizeDelta = new Vector2(300, 20);
            }
            ReflectionHelper.SetValue(uiManagerScript, "timerBarImage", timerBarGO.GetComponent<Image>());

            // Create Tutorial Text
            GameObject tutTextGO = GameObject.Find("TutorialText");
            if (tutTextGO == null)
            {
                tutTextGO = UIHelper.CreateText("TutorialText", "¡MANTÉN TU ENERGÍA FELINA!\nDale zarpazos [E] o [Z] o [Click] a los juguetes que caen para rellenar tu barra de diversión.\nControles: Mover [A][D] | Saltar [Espacio] | Ataca velas para explotar slimes, o bombas para desarmarlas.", canvasGO.transform, 24, new Color(1, 1, 1, 0.9f));
                RectTransform rectTut = tutTextGO.GetComponent<RectTransform>();
                rectTut.anchorMin = new Vector2(0.5f, 0);
                rectTut.anchorMax = new Vector2(0.5f, 0);
                rectTut.pivot = new Vector2(0.5f, 0);
                rectTut.anchoredPosition = new Vector2(0, 20);
                rectTut.sizeDelta = new Vector2(800, 30);
                tutTextGO.GetComponent<Text>().alignment = TextAnchor.MiddleCenter;
                tutTextGO.SetActive(true);
            }
        }

        // Set Canvas tag
        canvasGO.tag = "Canvas";
        canvasGO.layer = LayerMask.NameToLayer("UI");

        // Select the generated Canvas
        Selection.activeGameObject = canvasGO;
    }

    private static void CreateTextGO(string textName, string displayText, Transform parent)
    {
        GameObject textGO = GameObject.Find(textName);
        if (textGO == null)
        {
            textGO = UIHelper.CreateText(textName, displayText, parent);
            textGO.tag = textName;
            textGO.layer = LayerMask.NameToLayer("UI");
            textGO.SetActive(true);  // Ensure text is visible when created
        }
        else
        {
            // If text already exists, select it
            Selection.activeGameObject = textGO;
        }
    }
}
