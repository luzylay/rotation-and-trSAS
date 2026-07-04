using UnityEngine;
using UnityEditor;
using System.IO;

public static class SpriteAdapter
{
    [MenuItem("Tools/Adapt Imported Sprites")]
    public static void AdaptSprites()
    {
        string folderPath = "Assets/Resources/ImportedSprites";
        if (!Directory.Exists(folderPath))
        {
            Debug.LogError("No ImportedSprites folder found.");
            return;
        }

        string[] files = Directory.GetFiles(folderPath, "*.png");
        foreach (string file in files)
        {
            string assetPath = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;

                // Para leer el tamaño, necesitamos que sea legible momentáneamente
                importer.isReadable = true;
                importer.SaveAndReimport();

                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                if (tex != null)
                {
                    float height = tex.height;
                    string name = Path.GetFileNameWithoutExtension(file).ToLower();

                    float targetHeightInUnits = 1f;

                    if (name.Contains("player")) targetHeightInUnits = 1.8f;
                    else if (name.Contains("ground")) targetHeightInUnits = 1f;
                    else if (name.Contains("flag")) targetHeightInUnits = 2f;
                    else if (name.Contains("tree")) targetHeightInUnits = 4f;
                    else targetHeightInUnits = 0.8f; // Items (Apple, Bomb, Shield, etc)

                    // PPU = Altura en Píxeles / Altura Deseada en Metros
                    importer.spritePixelsPerUnit = height / targetHeightInUnits;
                    
                    importer.isReadable = false; // Ya no lo necesitamos legible
                    importer.SaveAndReimport();
                    Debug.Log($"Adapted {name}: PPU = {importer.spritePixelsPerUnit}");
                }
            }
        }
        AssetDatabase.Refresh();
        Debug.Log("All sprites adapted successfully!");
    }
}
