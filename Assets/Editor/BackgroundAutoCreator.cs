using UnityEngine;
using UnityEditor;
using System.Linq;

public static class BackgroundAutoCreator
{
    [MenuItem("Tools/Auto Attach/Background")]
    public static void CreateBackgroundGO()
    {
        GameObject oldGo = GameObject.Find("Background");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("Background");
        
        string texPath = "Assets/SkyTexture.png";
        if (!System.IO.File.Exists(texPath))
        {
            Texture2D tex = new Texture2D(32, 64); // Taller texture for better gradient
            for (int y = 0; y < 64; y++)
            {
                // Simple gradient from dark blue bottom to sky blue top
                Color color = Color.Lerp(new Color(0.1f, 0.2f, 0.4f), new Color(0.4f, 0.7f, 1f), y / 64f);
                for (int x = 0; x < 32; x++)
                {
                    tex.SetPixel(x, y, color);
                }
            }
            tex.Apply();
            System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
            AssetDatabase.Refresh(); // CRITICAL: Force Unity to discover the new file
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);
            
            TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 32;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
        }
        
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        if (loadedSprite == null) {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texPath);
            foreach (var asset in assets) {
                if (asset is Sprite) { loadedSprite = (Sprite)asset; break; }
            }
        }
        sr.sprite = loadedSprite;
        sr.sortingOrder = -10;

        go.transform.position = new Vector3(65, 5, 5); // Center of the 150m map
        go.transform.rotation = Quaternion.Euler(0, 0, 0);
        go.transform.localScale = new Vector3(200, 30, 1); // Covers everything

        string targetTag = "Untagged";
        TagHelper.AddTagIfNotExists(targetTag);
        go.tag = targetTag;

        ParallaxBackground parallax = go.AddComponent<ParallaxBackground>();
        parallax.parallaxEffectMultiplier = 1.0f; // Sky follows camera 100%

        // Spawn decorative floating clouds in the background
        GameObject cloudsContainer = new GameObject("CloudsContainer");
        cloudsContainer.transform.SetParent(go.transform);
        
        string cloudSpritePath = "Assets/Resources/ImportedSprites/Cloud.png";
        Sprite cloudSprite = AssetDatabase.LoadAssetAtPath<Sprite>(cloudSpritePath);
        
        if (cloudSprite != null)
        {
            float[] cloudPositionsX = { -10f, 15f, 40f, 65f, 90f, 115f };
            for (int i = 0; i < cloudPositionsX.Length; i++)
            {
                GameObject cloudGo = new GameObject("CloudBg_" + i);
                cloudGo.transform.SetParent(cloudsContainer.transform);
                
                float randomY = Random.Range(2f, 7f);
                cloudGo.transform.position = new Vector3(cloudPositionsX[i], randomY, 2f); // Behind player, in front of sky
                
                SpriteRenderer cloudSr = cloudGo.AddComponent<SpriteRenderer>();
                cloudSr.sprite = cloudSprite;
                cloudSr.color = new Color(1f, 1f, 1f, 0.7f); // Transparent cloud
                cloudSr.sortingOrder = -8; 
                
                ParallaxBackground p = cloudGo.AddComponent<ParallaxBackground>();
                p.parallaxEffectMultiplier = 0.85f; // Moves almost with camera for depth

                cloudGo.AddComponent<FloatingCloud>();
            }
        }

        int layerIndex = LayerMask.NameToLayer("Default");
        if (layerIndex != -1)
        {
            go.layer = layerIndex;
        }

        Undo.RegisterCreatedObjectUndo(go, "Create Background");
        Selection.activeGameObject = go;
    }
}