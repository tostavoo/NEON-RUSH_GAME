using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;      // A quién seguir (Player_car)
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = new Vector3(
            target.position.x,
            target.position.y,
            0f
        ) + offset;

        // Suavizado para que no vibre
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
