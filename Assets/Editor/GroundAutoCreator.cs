using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System.IO;

public static class GroundAutoCreator
{
    [MenuItem("Tools/Auto Attach/Ground")]
    public static void CreateGroundGO()
    {
        GameObject oldGo = GameObject.Find("Grid");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject gridGO = new GameObject("Grid");
        gridGO.AddComponent<Grid>();

        GameObject tilemapGO = new GameObject("Tilemap");
        tilemapGO.transform.SetParent(gridGO.transform);
        Tilemap tilemap = tilemapGO.AddComponent<Tilemap>();
        tilemapGO.AddComponent<TilemapRenderer>();
        tilemapGO.AddComponent<TilemapCollider2D>();
        
        string texPath = "Assets/Resources/ImportedSprites/Ground.png";
        
        Sprite grassSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (grassSprite == null) {
            Debug.LogError("Ground.png not found in Assets/Resources/ImportedSprites/");
        }
        
        string tilePath = "Assets/GrassTile.asset";
        Tile groundTile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
        if (groundTile == null)
        {
            groundTile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(groundTile, tilePath);
        }
        
        // CRITICAL FIX: Always enforce the sprite and collider type, in case the tile was corrupted in a previous run.
        groundTile.sprite = grassSprite;
        groundTile.colliderType = Tile.ColliderType.Sprite;
        EditorUtility.SetDirty(groundTile);

        // Create a basic platforming level
        for (int x = -20; x < 150; x++)
        {
            // Leave gaps for pits
            if (x > 15 && x < 20) continue; // Gap 1
            if (x > 35 && x < 42) continue; // Gap 2
            if (x > 60 && x < 65) continue; // Gap 3
            if (x > 90 && x < 98) continue; // Gap 4
            
            // Ground height varies slightly
            int height = -4;
            if (x > 45 && x < 55) height = -3;
            if (x > 75 && x < 85) height = -2;
            if (x > 105 && x < 115) height = -3;

            for (int y = height; y > -12; y--)
            {
                tilemap.SetTile(new Vector3Int(x, y, 0), groundTile);
            }
        }
        
        // Floating platforms to help jump over huge gaps
        tilemap.SetTile(new Vector3Int(17, -2, 0), groundTile); // Over Gap 1
        tilemap.SetTile(new Vector3Int(38, -1, 0), groundTile); // Over Gap 2
        tilemap.SetTile(new Vector3Int(62, -2, 0), groundTile); // Over Gap 3
        tilemap.SetTile(new Vector3Int(94, 0, 0), groundTile); // High over Gap 4

        // Ground layer so player can jump off it
        tilemapGO.layer = LayerMask.NameToLayer("Default");
        
        // KillZone at the bottom of the map (Expanded for the new 170m world)
        GameObject killZone = new GameObject("KillZone");
        killZone.transform.SetParent(gridGO.transform);
        killZone.transform.position = new Vector3(65, -15, 0); // Centered
        TagHelper.AddTagIfNotExists("Hazard");
        killZone.tag = "Hazard";
        BoxCollider2D kzCol = killZone.AddComponent<BoxCollider2D>();
        kzCol.isTrigger = true;
        kzCol.size = new Vector2(250f, 2f);

        Undo.RegisterCreatedObjectUndo(gridGO, "Create Ground Tilemap");
        Selection.activeGameObject = gridGO;
    }
}