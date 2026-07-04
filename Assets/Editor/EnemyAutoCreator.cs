using UnityEngine;
using UnityEditor;
using System.IO;

public static class EnemyAutoCreator
{
    [MenuItem("Tools/Auto Attach/Enemies")]
    public static void CreateEnemyGOs()
    {
        GameObject oldContainer = GameObject.Find("EnemyContainer");
        if (oldContainer != null) Object.DestroyImmediate(oldContainer);

        GameObject container = new GameObject("EnemyContainer");

        string texPath = "Assets/EnemyTexture.png";
        if (!File.Exists(texPath))
        {
            Texture2D tex = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 32; x++)
                {
                    Color c = Color.clear;
                    // Body (red slime shape)
                    if (y >= 0 && y <= 20)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), new Vector2(16, 0));
                        if (dist < 14) c = Color.red;
                    }
                    // Eyes (yellow)
                    if ((x == 10 || x == 22) && y == 12) c = Color.yellow;
                    
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            File.WriteAllBytes(texPath, tex.EncodeToPNG());
            AssetDatabase.Refresh();
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);
            
            TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }
        
        Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (loadedSprite == null) {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texPath);
            foreach (var asset in assets) {
                if (asset is Sprite) { loadedSprite = (Sprite)asset; break; }
            }
        }

        TagHelper.AddTagIfNotExists("Enemy");

        // Spawn multiple enemies across the map
        float[] enemyPositions = { 28f, 55f, 78f, 110f };
        for (int i = 0; i < enemyPositions.Length; i++)
        {
            GameObject go = new GameObject("Enemy_" + i);
            go.transform.SetParent(container.transform);
            go.transform.position = new Vector3(enemyPositions[i], -3f, 0f);
            
            go.tag = "Enemy";
            go.layer = LayerMask.NameToLayer("Default");

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = loadedSprite;
            sr.color = Color.white;
            sr.sortingOrder = 4;
            
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.9f, 0.6f);
            col.offset = new Vector2(0f, -0.2f); // bottom aligned slime
            
            go.AddComponent<DropShadow2D>();
            go.AddComponent<EnemyPatrol>();
        }
        
        Selection.activeGameObject = container;
    }
}
