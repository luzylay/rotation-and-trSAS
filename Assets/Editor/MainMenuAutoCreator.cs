using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public static class MainMenuAutoCreator
{
    [MenuItem("Tools/Auto Attach/Main Menu")]
    public static void CreateMainMenuGO()
    {
        // Anti-Clone mechanism
        GameObject oldGo = GameObject.Find("MainMenuSystem");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("MainMenuSystem");
        MainMenuManager manager = go.AddComponent<MainMenuManager>();

        // Ensure we have a Canvas
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            UnityEngine.UI.CanvasScaler scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }

        // Ensure EventSystem exists for UI Clicks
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

        // Create Main Menu Panel
        GameObject mainMenuUI = new GameObject("MainMenuUI");
        mainMenuUI.transform.SetParent(canvasGO.transform, false);
        RectTransform rtMain = mainMenuUI.AddComponent<RectTransform>();
        rtMain.anchorMin = Vector2.zero;
        rtMain.anchorMax = Vector2.one;
        rtMain.offsetMin = Vector2.zero;
        rtMain.offsetMax = Vector2.zero;

        // Background dark overlay (Cinematic)
        Image bg = mainMenuUI.AddComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.1f, 0.4f); // More transparent to see the world behind

        // Title Text
        Color goldColor = new Color(1f, 0.85f, 0.2f); // Vibrant gold
        GameObject titleText = UIHelper.CreateText("TitleText", "TÁCTICAS DEL CAOS", mainMenuUI.transform, 100, goldColor);
        titleText.SetActive(true);
        RectTransform titleRt = titleText.GetComponent<RectTransform>();
        titleRt.anchoredPosition = new Vector2(0, 150); // Move title up
        
        // Play Button
        UnityEngine.UI.Button playBtn = UIHelper.CreateButton("PlayButton", "JUGAR", mainMenuUI.transform, new Vector2(0, -20), new Vector2(350, 90));
        
        // Instructions Button
        UnityEngine.UI.Button instBtn = UIHelper.CreateButton("InstButton", "INSTRUCCIONES", mainMenuUI.transform, new Vector2(0, -130), new Vector2(350, 90));
        
        // Setup onClick
        MainMenuManager menuScript = go.GetComponent<MainMenuManager>();
        if (menuScript != null)
        {
            UnityEngine.Events.UnityAction playAction = new UnityEngine.Events.UnityAction(menuScript.OnPlayClicked);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(playBtn.onClick, playAction);
            
            UnityEngine.Events.UnityAction instAction = new UnityEngine.Events.UnityAction(menuScript.OnInstructionsClicked);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(instBtn.onClick, instAction);
        }

        // Create Credits Panel
        GameObject creditsUI = new GameObject("CreditsUI");
        creditsUI.transform.SetParent(canvasGO.transform, false);
        RectTransform rtCredits = creditsUI.AddComponent<RectTransform>();
        rtCredits.anchorMin = Vector2.zero;
        rtCredits.anchorMax = Vector2.one;
        rtCredits.offsetMin = Vector2.zero;
        rtCredits.offsetMax = Vector2.zero;

        Image bgCredits = creditsUI.AddComponent<Image>();
        bgCredits.color = new Color(0.1f, 0.1f, 0.2f, 0.9f);

        // Instructions Text
        string descText = "CÓMO JUGAR:\n\n" +
                          "• Objetivo: Llega a la bandera/casa al final del nivel manteniendo tu barra de diversión llena.\n" +
                          "• Barra de Diversión: Se vacía constantemente (8s). ¡Si se agota, el gato se duerme (pierde vida)!\n" +
                          "• Lluvia de Juguetes: Juguetes (Manzanas/Ovillos/Lana) caen del cielo constantemente.\n" +
                          "• Recolección: Debes darles un Zarpazo ([E] o [Z] o [Click]) en el aire para rellenar tu diversión.\n" +
                          "• Velas: Atácalas para explotar y desintegrar a los Slimes cercanos.\n" +
                          "• Bombas: Si te acercas pitarán. ¡Atácalas para desarmarlas antes de tocarlas!\n\n" +
                          "<size=30>[Haz clic en CERRAR o presiona ESC]</size>";
                          
        GameObject creditsText = UIHelper.CreateText("InstructionsText", descText, creditsUI.transform, 32, Color.white);
        creditsText.SetActive(true);

        // Close Button
        UnityEngine.UI.Button closeBtn = UIHelper.CreateButton("CloseButton", "CERRAR", creditsUI.transform, new Vector2(0, -250), new Vector2(200, 60));
        if (menuScript != null)
        {
            UnityEngine.Events.UnityAction closeAction = new UnityEngine.Events.UnityAction(menuScript.OnCloseInstructionsClicked);
            UnityEditor.Events.UnityEventTools.AddPersistentListener(closeBtn.onClick, closeAction);
        }

        manager.mainMenuUI = mainMenuUI;
        manager.creditsUI = creditsUI;

        Selection.activeGameObject = go;
    }
}
