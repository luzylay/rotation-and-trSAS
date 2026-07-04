using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public static class AutoAttachAll
{
    [MenuItem("Tools/Auto Attach/All")]
    public static void AttachAll()
    {
        string[] oldObjects = { "Main Camera", "UIManager", "Canvas", "EventSystem", "Background", "Grid", "SpawnPoint", "ChaosContainer", "PlayerCat", "Tree", "TreeContainer", "EnemyContainer", "Enemy", "Flag", "MainCamera", "GameManager", "AudioManager", "MainMenuSystem" };
        foreach (string objName in oldObjects)
        {
            GameObject oldGo = GameObject.Find(objName);
            if (oldGo != null) Object.DestroyImmediate(oldGo);
        }

        // CRITICAL FIX: If textures exist from previous broken runs, their import settings are corrupted (Default instead of Sprite).
        // We MUST force them to be Sprites before doing anything else.
        string[] texturesToFix = { "Assets/CatTexture.png", "Assets/TreeTexture.png", "Assets/FlagTexture.png", "Assets/SkyTexture.png", "Assets/GrassTexture.png", "Assets/EnemyTexture.png", "Assets/HouseTexture.png" };
        foreach (string texPath in texturesToFix)
        {
            if (System.IO.File.Exists(texPath))
            {
                TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
                if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single; // CRITICAL FIX
                    importer.spritePixelsPerUnit = 32;
                    importer.filterMode = FilterMode.Point;
                    importer.SaveAndReimport();
                }
            }
        }

        TagHelper.CleanUpDefaultTags();
        
        // 1. Core Environment and Characters first
        SpawnPointAutoCreator.CreateSpawnPointGO();
        ChaosContainerAutoCreator.CreateChaosContainerGO();
        PlayerCatAutoCreator.CreatePlayerCatGO();
        TreeAutoCreator.CreateTreeGO();
        EnemyAutoCreator.CreateEnemyGOs();
        FlagAutoCreator.CreateFlagGO();
        HouseAutoCreator.CreateHouseGO();
        
        // 2. Managers that depend on environment
        GameManagerAutoCreator.CreateGameManagerGO();
        AudioManagerAutoCreator.CreateAudioManagerGO();
        MainCameraAutoCreator.CreateMainCameraGO();
        
        // 3. World visuals
        BackgroundAutoCreator.CreateBackgroundGO();
        GroundAutoCreator.CreateGroundGO();
        
        // 4. UI Systems (depend on GameManager)
        UIManagerAutoCreator.CreateUIManagerGO();
        MainMenuAutoCreator.CreateMainMenuGO();
        
        Debug.Log("✅ All GameObjects and components have been created and attached in correct order.");
    }
}