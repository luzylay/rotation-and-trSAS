using UnityEngine;
using UnityEditor;
using System.IO;

public static class HouseAutoCreator
{
    [MenuItem("Tools/Auto Attach/House")]
    public static void CreateHouseGO()
    {
        // Anti-Clone mechanism
        GameObject oldGo = GameObject.Find("House");
        if (oldGo != null)
        {
            Object.DestroyImmediate(oldGo);
        }

        GameObject go = new GameObject("House");
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        
        string texPath = "Assets/HouseTexture.png";
        
        if (!File.Exists(texPath))
        {
            Texture2D tex = new Texture2D(64, 64);
            Color wallColor = new Color(0.8f, 0.7f, 0.6f); // Beige
            Color roofColor = new Color(0.6f, 0.2f, 0.2f); // Reddish roof
            Color doorColor = new Color(0.4f, 0.2f, 0.1f); // Brown
            Color windowColor = new Color(0.2f, 0.6f, 0.8f); // Blue glass

            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    Color c = Color.clear;
                    
                    // Main Wall
                    if (y >= 0 && y <= 32 && x >= 8 && x <= 56)
                    {
                        c = wallColor;
                    }
                    // Roof (Triangle)
                    if (y > 32 && y <= 56)
                    {
                        int height = y - 32;
                        int widthAtHeight = 24 - height;
                        if (x >= 32 - widthAtHeight && x <= 32 + widthAtHeight)
                        {
                            c = roofColor;
                        }
                    }
                    // Door
                    if (y >= 0 && y <= 16 && x >= 28 && x <= 36)
                    {
                        c = doorColor;
                    }
                    // Windows
                    if (y >= 16 && y <= 24)
                    {
                        if (x >= 12 && x <= 20) c = windowColor; // Left window
                        if (x >= 44 && x <= 52) c = windowColor; // Right window
                    }
                    // Window Frames (cross)
                    if (y >= 16 && y <= 24)
                    {
                        if (x == 16 || y == 20 && x >= 12 && x <= 20) c = Color.white;
                        if (x == 48 || y == 20 && x >= 44 && x <= 52) c = Color.white;
                    }

                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();

            System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
            AssetDatabase.Refresh();
            AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);
            
            TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16; // 64x64 sprite = 4x4 units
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
        sr.sprite = loadedSprite;
        
        // Position it as background decoration near the flag (Flag is at X=120)
        go.transform.position = new Vector3(124f, -1.5f, 4f); 
        sr.sortingOrder = -5; // Behind the flag and player
        
        Selection.activeGameObject = go;
    }
}
