using UnityEngine;
using UnityEditor;
using System.Linq;

public static class SpawnPointAutoCreator
{
    [MenuItem("Tools/Auto Attach/SpawnPoint")]
    public static void CreateSpawnPointGO()
    {
        GameObject oldGo = GameObject.Find("SpawnPoint");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("SpawnPoint");

        go.transform.position = new Vector3(0f, -2.5f, 0f);
        go.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        go.transform.localScale = new Vector3(1f, 1f, 1f);

        TagHelper.AddTagIfNotExists("Untagged");
        go.tag = "Untagged";
        
        int layerIndex = LayerMask.NameToLayer("Default");
        if (layerIndex != -1)
        {
            go.layer = layerIndex;
        }

        Selection.activeGameObject = go;
        Undo.RegisterCreatedObjectUndo(go, "Create SpawnPoint");
    }
}