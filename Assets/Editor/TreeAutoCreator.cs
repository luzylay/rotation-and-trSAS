using UnityEngine;
using UnityEditor;

public static class TreeAutoCreator
{
    [MenuItem("Tools/Auto Attach/Tree")]
    public static void CreateTreeGO()
    {
        GameObject oldContainer = GameObject.Find("TreeContainer");
        if (oldContainer != null) Object.DestroyImmediate(oldContainer);

        GameObject container = new GameObject("TreeContainer");

        string texPath = "Assets/Resources/ImportedSprites/Tree.png";
        
        Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (loadedSprite == null) {
            Debug.LogError("Tree.png not found in Assets/Resources/ImportedSprites/");
        }

        // Spawn multiple trees
        float[] treePositions = { 22f, 52f, 72f, 85f, 105f };
        for (int i = 0; i < treePositions.Length; i++)
        {
            GameObject go = new GameObject("Tree_" + i);
            go.transform.SetParent(container.transform);
            go.transform.position = new Vector3(treePositions[i], -1f, 3f); // Higher up and at Z=3 (background)
            
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = loadedSprite;
            sr.color = new Color(0.9f, 0.9f, 0.9f, 1f); // Slightly darker for distance effect
            sr.sortingOrder = -5; // Behind player, in front of clouds
            go.transform.localScale = new Vector3(1f, 1f, 1f);
            
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true; // Won't block the player
            
            ParallaxBackground p = go.AddComponent<ParallaxBackground>();
            p.parallaxEffectMultiplier = 0.65f; // Middle ground parallax
            
            go.AddComponent<DropShadow2D>();
            go.AddComponent<TreeObstacle>();
        }
        
        Selection.activeGameObject = container;
    }
}
