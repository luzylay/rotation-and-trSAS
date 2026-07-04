using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public enum ModoControl
    {
        Traslacion,
        Rotacion
    }

    [Header("Modo de Control")]
    public ModoControl modo = ModoControl.Traslacion;

    [Header("Velocidad")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 100f;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (modo == ModoControl.Traslacion)
        {
            // --- TRASLACION con W, A, S, D ---
            Vector3 movement = Vector3.zero;
            if (Keyboard.current.wKey.isPressed) movement += Vector3.up;
            if (Keyboard.current.sKey.isPressed) movement += Vector3.down;
            if (Keyboard.current.aKey.isPressed) movement += Vector3.left;
            if (Keyboard.current.dKey.isPressed) movement += Vector3.right;

            transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);
        }
        else if (modo == ModoControl.Rotacion)
        {
            // --- ROTACION con Flechas Izquierda / Derecha ---
            float rotationAmount = 0f;
            if (Keyboard.current.leftArrowKey.isPressed) rotationAmount += 1f;
            if (Keyboard.current.rightArrowKey.isPressed) rotationAmount -= 1f;

            transform.Rotate(Vector3.forward * rotationAmount * rotationSpeed * Time.deltaTime);
        }
    }
}
