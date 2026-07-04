using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 10f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    private float shakeDuration = 0f;
    private float shakeMagnitude = 0f;
    
    public void TriggerShake(float duration, float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }

    private float currentLookAhead = 0f;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // --- GAME FEEL: LOOK AHEAD CAMERA SMOOTHING ---
        float targetDir = Mathf.Sign(target.localScale.x); // Mirar hacia donde apunta el jugador
        float targetLookAhead = targetDir * 3.5f; // Cuánto mira hacia adelante
        
        currentLookAhead = Mathf.Lerp(currentLookAhead, targetLookAhead, Time.deltaTime * 3f);
        
        Vector3 dynamicOffset = offset;
        dynamicOffset.x += currentLookAhead;
        // ------------------------------------

        Vector3 desiredPosition = target.position + dynamicOffset;
        desiredPosition.z = transform.position.z;
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, -5f, 125f); // Limits from spawn to flag
        desiredPosition.y = Mathf.Max(desiredPosition.y, -1f); // Evitar que la cámara baje al abismo

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        
        // --- GAME FEEL: SCREEN SHAKE ---
        if (shakeDuration > 0)
        {
            smoothedPosition += (Vector3)Random.insideUnitCircle * shakeMagnitude;
            shakeDuration -= Time.deltaTime;
        }
        // -------------------------------
        
        transform.position = smoothedPosition;
    }

    public void SnapToTarget()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            desiredPosition.z = transform.position.z;
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, -5f, 125f);
            desiredPosition.y = Mathf.Max(desiredPosition.y, -1f);
            transform.position = desiredPosition;
        }
    }
}