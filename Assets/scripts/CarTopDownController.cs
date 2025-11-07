using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarTopDownController : MonoBehaviour
{
    [Header("Movimiento")]
    public float acceleration = 12f;
    public float maxSpeed = 9f;
    public float steering = 180f;
    [Range(0f, 1f)] public float drift = 0.85f;

    [Header("Audio")]
    public AudioSource engineAudio;   // arrastra aquí el AudioSource del motor
    public float minPitch = 0.9f;
    public float maxPitch = 1.6f;
    public float engineStartSpeed = 0.2f; // velocidad mínima para sonar

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        if (engineAudio == null)
            engineAudio = GetComponent<AudioSource>();

        if (engineAudio != null)
        {
            engineAudio.loop = true;
            engineAudio.playOnAwake = false;
            engineAudio.Stop();
        }
    }

    void FixedUpdate()
    {
        float inputV = Input.GetAxis("Vertical");
        float inputH = Input.GetAxis("Horizontal");

        // Fuerza hacia adelante/atrás
        Vector2 force = transform.up * (inputV * acceleration);
        rb.AddForce(force, ForceMode2D.Force);

        // Girar según velocidad
        float speedFactor = 0f;
        if (maxSpeed > 0.01f)
            speedFactor = Mathf.Clamp01(rb.linearVelocity.magnitude / maxSpeed);

        float rotateAmount = inputH * steering * speedFactor;
        rb.MoveRotation(rb.rotation - rotateAmount * Time.fixedDeltaTime);

        // Limitar velocidad
        if (maxSpeed > 0.01f && rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        // Reducir deslizamiento lateral
        Vector2 forward = transform.up;
        Vector2 right = transform.right;
        float forwardVel = Vector2.Dot(rb.linearVelocity, forward);
        float sideVel = Vector2.Dot(rb.linearVelocity, right);
        rb.linearVelocity = forward * forwardVel + right * sideVel * (1f - drift);

        UpdateEngineSound();
    }

    void UpdateEngineSound()
    {
        if (engineAudio == null) return;

        float speed = rb.linearVelocity.magnitude;

        if (speed > engineStartSpeed)
        {
            if (!engineAudio.isPlaying)
                engineAudio.Play();

            float t = (maxSpeed > 0.01f) ? Mathf.Clamp01(speed / maxSpeed) : 0f;
            engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, t);
        }
        else
        {
            if (engineAudio.isPlaying)
                engineAudio.Stop();
        }
    }
}
