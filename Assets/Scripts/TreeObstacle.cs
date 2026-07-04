using UnityEngine;

public class TreeObstacle : MonoBehaviour
{
    public float dropInterval = 10f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= dropInterval)
        {
            timer = 0f;
            DropApple();
        }
    }

    private void DropApple()
    {
        // Simple visual shake
        transform.position += new Vector3(Mathf.Sin(Time.time * 20f) * 0.1f, 0, 0);

        // Drop apple at Z=0
        GameObject apple = new GameObject("AppleItem");
        apple.transform.position = new Vector3(transform.position.x, transform.position.y + 1f, 0f);
        
        SpriteRenderer sr = apple.AddComponent<SpriteRenderer>();
        Sprite importedSprite = Resources.Load<Sprite>("ImportedSprites/Apple");
        if (importedSprite != null)
        {
            sr.sprite = importedSprite;
            sr.sortingOrder = 5;
        }
        else
        {
            sr.color = Color.red;
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        }
        
        BoxCollider2D col = apple.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        
        apple.AddComponent<AppleItem>();
        apple.AddComponent<DropShadow2D>();
    }
}
