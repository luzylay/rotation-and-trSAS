using UnityEngine;
using UnityEditor;
using System.Linq;

public static class PlayerCatAutoCreator
{
    [MenuItem("Tools/Auto Attach/PlayerCat")]
    public static void CreatePlayerCatGO()
    {
        GameObject oldGo = GameObject.Find("PlayerCat");
        if (oldGo != null) Object.DestroyImmediate(oldGo);

        GameObject go = new GameObject("PlayerCat");
        
        string texPath = "Assets/Resources/ImportedSprites/Player.png";
        
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Sprite loadedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(texPath);
        
        if (loadedSprite != null)
        {
            sr.sprite = loadedSprite;
        }
        else
        {
            Debug.LogError("Player.png not found in Assets/Resources/ImportedSprites/");
        }
        sr.sortingOrder = 5;

        go.transform.position = new Vector3(-5f, -3f, 0f);
        go.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        go.transform.localScale = new Vector3(1f, 1f, 1f);

        TagHelper.AddTagIfNotExists("Player");
        go.tag = "Player";
        go.layer = LayerMask.NameToLayer("Default");

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.0f; // Snappy mario-style gravity
        rb.freezeRotation = true; // Prevent rolling
        
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.8f, 1.7f); // Fits the 1.8m height

        PlayerController2D controller = go.AddComponent<PlayerController2D>();

        ReflectionHelper.SetValue(controller, "moveSpeedVal", 8.0f);
        ReflectionHelper.SetValue(controller, "jumpForceVal", 18.0f);
        
        go.AddComponent<DropShadow2D>();

        GameObject chaosTarget = GameObject.Find("ChaosContainer");
        if (chaosTarget != null)
        {
            ReflectionHelper.SetValue(controller, "chaosContainer", chaosTarget.transform);
        }

        Selection.activeGameObject = go;
    }
}