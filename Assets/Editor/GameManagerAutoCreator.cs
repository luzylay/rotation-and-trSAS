using UnityEngine;
using UnityEditor;
using System.Linq;
using System;

public static class GameManagerAutoCreator
{
    [MenuItem("Tools/Auto Attach/GameManager")]
    public static void CreateGameManagerGO()
    {
        string tag = "Untagged";
        if (tag != "Untagged" && tag != "Respawn" && tag != "Finish" && tag != "EditorOnly" && tag != "MainCamera" && tag != "Player" && tag != "GameController")
        {
            TagHelper.AddTagIfNotExists(tag);
        }

        GameObject go = new GameObject("GameManager");
        go.transform.position = new Vector3(0f, 0f, 0f);
        go.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        go.transform.localScale = new Vector3(1f, 1f, 1f);

        go.tag = tag;
        go.layer = LayerMask.NameToLayer("Default");

        Type gameManagerType = FindType("GameManager");
        Component gameManagerComp = null;
        if (gameManagerType != null)
        {
            gameManagerComp = go.AddComponent(gameManagerType);
        }

        if (gameManagerComp != null)
        {
            ReflectionHelper.SetValue(gameManagerComp, "maxLivesValue", 3);
            ReflectionHelper.SetValue(gameManagerComp, "targetWinScore", 10);

            GameObject playerGo = GameObject.Find("PlayerCat");
            if (playerGo != null)
            {
                ReflectionHelper.SetValue(gameManagerComp, "player", playerGo);
            }

            GameObject spawnGo = GameObject.Find("SpawnPoint");
            if (spawnGo != null)
            {
                ReflectionHelper.SetValue(gameManagerComp, "playerSpawnPoint", spawnGo.transform);
            }

            GameObject chaosGo = GameObject.Find("ChaosContainer");
            if (chaosGo != null)
            {
                ReflectionHelper.SetValue(gameManagerComp, "chaosContainer", chaosGo);
            }
        }

        Selection.activeGameObject = go;
        Undo.RegisterCreatedObjectUndo(go, "Create GameManager");
    }

    private static Type FindType(string typeName)
    {
        return AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == typeName);
    }
}