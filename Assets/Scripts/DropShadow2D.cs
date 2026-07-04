using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DropShadow2D : MonoBehaviour
{
    public Vector2 shadowOffset = new Vector2(0.15f, -0.15f);
    public Color shadowColor = new Color(0, 0, 0, 0.5f);
    
    private SpriteRenderer shadowRenderer;
    private SpriteRenderer mainRenderer;
    private GameObject shadowGameObject;

    void Start()
    {
        mainRenderer = GetComponent<SpriteRenderer>();
        
        shadowGameObject = new GameObject("Shadow");
        shadowGameObject.transform.SetParent(transform);
        shadowGameObject.transform.localPosition = shadowOffset;
        shadowGameObject.transform.localScale = Vector3.one;
        shadowGameObject.transform.localRotation = Quaternion.identity;

        shadowRenderer = shadowGameObject.AddComponent<SpriteRenderer>();
        shadowRenderer.sprite = mainRenderer.sprite;
        shadowRenderer.color = shadowColor;
        shadowRenderer.sortingLayerName = mainRenderer.sortingLayerName;
        shadowRenderer.sortingOrder = mainRenderer.sortingOrder - 1;
    }

    void LateUpdate()
    {
        if (mainRenderer != null && shadowRenderer != null)
        {
            shadowRenderer.sprite = mainRenderer.sprite;
            shadowRenderer.flipX = mainRenderer.flipX;
            shadowRenderer.flipY = mainRenderer.flipY;
        }
    }
}
