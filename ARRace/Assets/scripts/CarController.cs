using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Движение")]
    public float maxSpeed = 2f;
    public float acceleration = 1.5f;
    public float braking = 2f;
    public float turnSpeed = 30f;

    [Header("Звук")]
    public AudioSource engineSource;
    public AudioClip startSound;
    public AudioClip engineLoop;
    public float minPitch = 0.7f;
    public float maxPitch = 1.5f;
    public float maxSpeedForPitch = 10f;

    private Rigidbody rb;
    private FixedJoystick joystick;
    private float currentSpeed = 0f;
    private bool isEngineStarted = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        joystick = FindAnyObjectByType<FixedJoystick>();

        if (engineSource == null)
            engineSource = GetComponent<AudioSource>();

        if (engineSource != null)
        {
            engineSource.clip = engineLoop;
            engineSource.loop = true;
            engineSource.playOnAwake = false;
        }

        PlayStartSound();
    }

    void PlayStartSound()
    {
        if (engineSource == null || startSound == null) return;
        engineSource.PlayOneShot(startSound);
        Invoke(nameof(StartEngine), startSound.length);
    }

    void StartEngine()
    {
        if (engineSource == null || engineLoop == null) return;
        isEngineStarted = true;
        engineSource.clip = engineLoop;
        engineSource.Play();
    }

    void FixedUpdate()
    {
        if (joystick == null) return;

        float moveInput = joystick.Vertical;
        float turnInput = joystick.Horizontal;

        if (Mathf.Abs(moveInput) > 0.1f)
        {
            currentSpeed += moveInput * acceleration * Time.fixedDeltaTime;
            currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);
        }
        else
        {
            if (Mathf.Abs(currentSpeed) > 0.1f)
            {
                currentSpeed -= Mathf.Sign(currentSpeed) * braking * Time.fixedDeltaTime;
            }
            else
            {
                currentSpeed = 0f;
            }
        }

        Vector3 movement = transform.forward * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

        float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, turnAmount, 0));

        UpdateEngineSound(moveInput);
    }

    void UpdateEngineSound(float moveInput)
    {
        if (!isEngineStarted || engineSource == null) return;

        float speed = rb.linearVelocity.magnitude;
        float t = Mathf.Clamp01(speed / maxSpeedForPitch);
        engineSource.pitch = Mathf.Lerp(minPitch, maxPitch, t);

        float volume = Mathf.Lerp(0.15f, 0.7f, Mathf.Abs(moveInput));
        engineSource.volume = volume;
    }

    // ====== УДАЛЕНИЕ ПО КООРДИНАТЕ Y ======
    void Update()
    {
        // Если машина упала ниже -1 по Y — удаляем
        if (transform.position.y < -15f)
        {
            Destroy(gameObject);
        }
    }
}