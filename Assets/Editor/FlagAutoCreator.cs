using UnityEngine;
using UnityEditor;

public static class FlagAutoCreator
{
    [MenuItem("Tools/Auto Attach/Flag")]
    public static void CreateFlagGO()
    {
        GameObject oldGo = GameObject.Find("Flag");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        TagHelper.AddTagIfNotExists("Goal");

        GameObject go = new GameObject("Flag");
        go.transform.position = new Vector3(120f, -2f, 0f); // Placed at the end of the new map
        
        string texPath = "Assets/Resources/ImportedSprites/Flag.png";
        
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (loadedSprite != null)
        {
            sr.sprite = loadedSprite;
        }
        else
        {
            Debug.LogError("Flag.png not found in Assets/Resources/ImportedSprites/");
        }
        sr.sprite = loadedSprite;
        sr.color = Color.white;
        
        go.transform.localScale = new Vector3(1f, 1f, 1f);
        
        // Add physics
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        
        go.AddComponent<DropShadow2D>();
        col.isTrigger = true; // Important: Must be trigger for OnTriggerEnter2D
        
        go.tag = "Goal";
        
        Selection.activeGameObject = go;
    }
}
