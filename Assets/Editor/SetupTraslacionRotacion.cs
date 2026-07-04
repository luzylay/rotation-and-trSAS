using UnityEngine;
using UnityEditor;

public static class SetupTraslacionRotacion
{
    [MenuItem("Tools/Setup Traslacion y Rotacion")]
    public static void Setup()
    {
        // --- Limpiar objetos anteriores si existen ---
        GameObject oldCat = GameObject.Find("Gato");
        if (oldCat != null) Object.DestroyImmediate(oldCat);
        GameObject oldGrass = GameObject.Find("Grass");
        if (oldGrass != null) Object.DestroyImmediate(oldGrass);
        GameObject oldController = GameObject.Find("Controller");
        if (oldController != null) Object.DestroyImmediate(oldController);

        // --- 1. Crear el GATO (Traslacion con W/A/S/D) ---
        GameObject gato = new GameObject("Gato");
        SpriteRenderer srGato = gato.AddComponent<SpriteRenderer>();
        
        Sprite catSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/ImportedSprites/Player.png");
        if (catSprite != null)
        {
            srGato.sprite = catSprite;
        }
        srGato.sortingOrder = 5;
        gato.transform.position = new Vector3(-3f, 0f, 0f);
        gato.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        // Agregar script en modo TRASLACION
        NewMonoBehaviourScript scriptGato = gato.AddComponent<NewMonoBehaviourScript>();
        scriptGato.modo = NewMonoBehaviourScript.ModoControl.Traslacion;
        scriptGato.moveSpeed = 5f;

        // --- 2. Crear el GRASS (Rotacion con Flechas) ---
        GameObject grass = new GameObject("Grass");
        SpriteRenderer srGrass = grass.AddComponent<SpriteRenderer>();
        
        Sprite grassSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/ImportedSprites/Ground.png");
        if (grassSprite != null)
        {
            srGrass.sprite = grassSprite;
        }
        srGrass.sortingOrder = 5;
        grass.transform.position = new Vector3(3f, 0f, 0f);
        grass.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        // Agregar script en modo ROTACION
        NewMonoBehaviourScript scriptGrass = grass.AddComponent<NewMonoBehaviourScript>();
        scriptGrass.modo = NewMonoBehaviourScript.ModoControl.Rotacion;
        scriptGrass.rotationSpeed = 100f;

        // --- 3. Ajustar la camara ---
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.53f, 0.81f, 0.92f);
        }

        Undo.RegisterCreatedObjectUndo(gato, "Crear Gato");
        Undo.RegisterCreatedObjectUndo(grass, "Crear Grass");

        Debug.Log("=== LISTO! ===");
        Debug.Log("W/A/S/D = Mueve al GATO (Traslacion)");
        Debug.Log("Flecha Izq/Der = Gira al GRASS (Rotacion)");
        Debug.Log("Presiona PLAY para probar!");
    }
}
