using UnityEngine;
using UnityEditor;
using System.Linq;

public static class MainCameraAutoCreator
{
    [MenuItem("Tools/Auto Attach/MainCamera")]
    public static void CreateMainCameraGO()
    {
        GameObject oldGo = GameObject.Find("MainCamera");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("MainCamera");

        go.transform.position = new Vector3(0, 0, -10);
        go.transform.rotation = Quaternion.Euler(0, 0, 0);
        go.transform.localScale = new Vector3(1, 1, 1);

        TagHelper.AddTagIfNotExists("MainCamera");
        go.tag = "MainCamera";

        int layerIndex = LayerMask.NameToLayer("MainCamera");
        if (layerIndex != -1)
        {
            go.layer = layerIndex;
        }

        System.Type cameraType = System.AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == "Camera" && typeof(Component).IsAssignableFrom(t));

        if (cameraType != null)
        {
            Camera cam = go.AddComponent(cameraType) as Camera;
            if (cam != null)
            {
                cam.orthographic = true;
                cam.orthographicSize = 3.5f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.4f, 0.6f, 1f);
            }
            
            // Add AudioListener
            if (go.GetComponent<AudioListener>() == null)
            {
                go.AddComponent<AudioListener>();
            }
        }

        System.Type scriptType = System.AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(a => a.GetTypes())
            .FirstOrDefault(t => t.Name == "CameraFollow2D" && typeof(Component).IsAssignableFrom(t));

        if (scriptType != null)
        {
            Component scriptInstance = go.AddComponent(scriptType);

            GameObject targetGo = GameObject.Find("PlayerCat");
            if (targetGo != null)
            {
                Transform targetTransform = targetGo.transform;
                ReflectionHelper.SetValue(scriptInstance, "target", targetTransform);
            }

            Vector3 offsetValue = new Vector3(2f, 1.5f, -10f);
            ReflectionHelper.SetValue(scriptInstance, "offset", offsetValue);
        }

        Selection.activeGameObject = go;
    }
}