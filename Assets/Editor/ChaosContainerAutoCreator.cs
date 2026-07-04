using UnityEngine;
using UnityEditor;
using System.Linq;

public static class ChaosContainerAutoCreator
{
    [MenuItem("Tools/Auto Attach/ChaosContainer")]
    public static void CreateChaosContainerGO()
    {
        GameObject oldGo = GameObject.Find("ChaosContainer");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("ChaosContainer");

        go.transform.position = new Vector3(0, 0, 0);
        go.transform.rotation = Quaternion.Euler(0, 0, 0);
        go.transform.localScale = new Vector3(1, 1, 1);

        TagHelper.AddTagIfNotExists("Untagged");
        go.tag = "Untagged";
        go.layer = LayerMask.NameToLayer("Default");

        System.Type scriptType = System.AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == "ChaosContainer");

        if (scriptType != null)
        {
            Component scriptInstance = go.AddComponent(scriptType);

            GameObject spawnPointGO = GameObject.Find("SpawnPoint");
            if (spawnPointGO != null)
            {
                ReflectionHelper.SetValue(scriptInstance, "spawnPoint", spawnPointGO.transform);
            }

            GameObject gameManagerGO = GameObject.Find("GameManager");
            if (gameManagerGO != null)
            {
                ReflectionHelper.SetValue(scriptInstance, "gameManager", gameManagerGO);
            }
        }

        Selection.activeGameObject = go;
    }
}