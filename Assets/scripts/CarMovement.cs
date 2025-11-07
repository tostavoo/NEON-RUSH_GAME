using UnityEngine;

public class CarMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float acceleration = 10f;

    [Header("Límites")]
    public float limitX = 7.5f;
    public float limitYTop = 4f;
    public float limitYBottom = -4f;

    private Vector3 currentVelocity;

    void Update()
    {
        // Lee WASD + Flechas usando los ejes (ya activamos Both en Input Handling)
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");

        // Dirección deseada
        Vector3 targetVelocity = new Vector3(inputX, inputY, 0f).normalized * moveSpeed;

        // Suavizado (lerp) para que no sea brusco
        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);

        // Mover
        transform.Translate(currentVelocity * Time.deltaTime, Space.World);

        // Limitar dentro de la cámara
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        pos.y = Mathf.Clamp(pos.y, limitYBottom, limitYTop);
        transform.position = pos;
    }
}
