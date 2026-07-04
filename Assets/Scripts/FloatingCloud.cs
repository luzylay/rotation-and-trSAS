using UnityEngine;

public class FloatingCloud : MonoBehaviour
{
    public float minSpeed = 0.2f;
    public float maxSpeed = 0.8f;
    
    private float speed;
    private float boundsX = 25f; // Boundary to wrap around
    
    void Start()
    {
        speed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Move left
        transform.position += Vector3.left * speed * Time.deltaTime;
        
        // Wrap around relative to camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            float camX = mainCam.transform.position.x;
            if (transform.position.x < camX - boundsX)
            {
                // Move to the right side of the screen
                float randomY = Random.Range(2f, 7f);
                transform.position = new Vector3(camX + boundsX, randomY, transform.position.z);
                speed = Random.Range(minSpeed, maxSpeed);
            }
        }
    }
}
