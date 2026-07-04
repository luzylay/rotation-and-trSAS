using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class UIHelper
{
    // Automatically generate a Text object under the Canvas with a centered font, size, and anchor.
    public static GameObject CreateText(string name, string text, Transform parent, int fontSize = 64, Color? color = null)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var textComp = go.AddComponent<Text>();
        textComp.text = text;
        textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.fontSize = fontSize;
        textComp.alignment = TextAnchor.MiddleCenter;
        textComp.color = color ?? Color.white;
        
        // Add AAA Outline
        var outline = go.AddComponent<UnityEngine.UI.Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);
        
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(800, 240);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        go.SetActive(false); // Hidden by default
        return go;
    }

    public static UnityEngine.UI.Button CreateButton(string name, string text, Transform parent, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject buttonGO = new GameObject(name);
        buttonGO.transform.SetParent(parent, false);
        
        RectTransform rt = buttonGO.AddComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPosition;

        UnityEngine.UI.Image image = buttonGO.AddComponent<UnityEngine.UI.Image>();
        image.color = new Color(0.15f, 0.25f, 0.45f, 1f); // Sleek dark blue base

        UnityEngine.UI.Button button = buttonGO.AddComponent<UnityEngine.UI.Button>();
        button.transition = UnityEngine.UI.Selectable.Transition.ColorTint;
        
        // Dynamic ColorBlock for Hover effects
        UnityEngine.UI.ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.15f, 0.25f, 0.45f, 1f);
        colors.highlightedColor = new Color(0.3f, 0.5f, 0.8f, 1f); // Bright blue hover
        colors.pressedColor = new Color(0.1f, 0.15f, 0.3f, 1f);
        colors.selectedColor = new Color(0.15f, 0.25f, 0.45f, 1f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        // Text child
        GameObject textGO = CreateText(name + "_Text", text, buttonGO.transform, 36, Color.white);
        textGO.SetActive(true); // VERY IMPORTANT: CreateText hides it by default
        
        // Remove outline from button text, keep it clean or make it subtle
        var outline = textGO.GetComponent<UnityEngine.UI.Outline>();
        if (outline != null) {
            outline.effectColor = new Color(0, 0, 0, 0.5f);
            outline.effectDistance = new Vector2(1f, -1f);
        }
        RectTransform textRt = textGO.GetComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;
        textRt.anchoredPosition = Vector2.zero;
        
        return button;
    }
}
