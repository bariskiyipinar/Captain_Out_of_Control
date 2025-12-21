using UnityEngine;

public class ShipController2 : MonoBehaviour
{
    [Header("Y�zd�rme & Hareket")]
    public float waterLevel = 0f;
    public float buoyancyForce = 15f;
    public float motorForce = 2000f;
    public float steerForce = 500f; // D�n�� g�c�n� biraz art�rd�m
    public float maxSpeed = 20f;
    public Vector3 centerOfMassOffset = new Vector3(0, -1f, 0);

    [Header("R�zgar Etkile�imi")]
    public float windEfficiency = 2f;
    public float windForwardPower = 1f;    // Arkadan esince ne kadar itecek?
    public float windSideDrift = 0.5f;     // Yandan esince ne kadar kayd�racak?

    [Header("Yelken Animasyonu")]
    public Transform[] sails;
    public float maxSailRotation = 30f;
    public float sailRotationSpeed = 5f;

    [Header("G�vde Animasyonu")]
    public Transform shipModel;
    public float leanAmount = 5f;

    [Header("Kamera Efektleri")]
    public Transform cameraTransform;
    public float camLeanAmount = 2f;
    public float camSlideAmount = 5f;
    public float camLeanSpeed = 2f;

    [Header("VFX (K�p�k vs.)")]
    public ParticleSystem waterVFX;
    public float emissionMultiplier = 5f;

    // --- �ZEL DE���KENLER ---
    private Rigidbody rb;
    private float verticalInput;
    private float horizontalInput;
    private Vector3 defaultCamPos;
    private WindArea currentWindZone; // �u an i�inde oldu�umuz r�zgar alan�

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMassOffset;

        if (cameraTransform != null)
            defaultCamPos = cameraTransform.localPosition;
    }

    void Update()
    {
        // Girdiler her zaman Update'te alınır
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        // Görsel animasyonlar
        AnimateSails();
        AnimateShipBody();
        UpdateVFX();
    }

    void FixedUpdate()
    {
        // Bütün kuvvet uygulama işlemleri FixedUpdate'te olmalı
        ApplyBuoyancy();
        ApplyMovement();
        ApplyWindForce();
        LimitVerticalVelocity();
        KeepUpright();
    }
    void LateUpdate()
    {
        // Kamera titrememesi i�in burada �al��mal�
        AnimateCamera();
    }

    void KeepUpright()
    {
        // Gemiyi dik tutma fiziği
        Quaternion uprightRot = Quaternion.Euler(0, transform.eulerAngles.y, 0);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, uprightRot, Time.fixedDeltaTime * 10f));
    }

    // --- HAREKET S�STEM� ---
    void ApplyMovement()
    {
        if (Mathf.Abs(verticalInput) > 0.1f)
        {
            float currentMotor = (verticalInput < 0) ? motorForce * 0.5f : motorForce;
            rb.AddRelativeForce(Vector3.forward * verticalInput * currentMotor, ForceMode.Acceleration);
        }

        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            rb.AddRelativeTorque(Vector3.up * horizontalInput * steerForce * Time.fixedDeltaTime, ForceMode.VelocityChange);
        }
    }

    void LimitVerticalVelocity()
    {
        if (rb.linearVelocity.y > 1f)
        {
            Vector3 vel = rb.linearVelocity;
            vel.y = 1f;
            rb.linearVelocity = vel;
        }
    }
    // --- R�ZGAR S�STEM� (ALAN BAZLI) ---
    void ApplyWindForce()
    {
        if (currentWindZone == null) return; // R�zgar alan�nda de�ilsek ��k

        Vector3 windDir = currentWindZone.GetWorldDirection();
        float strength = currentWindZone.strength;

        // R�zgar arkadan m� geliyor? (Dot Product)
        float windDot = Vector3.Dot(transform.forward, windDir);

        // �leri �ti� G�c� (Negatifse yava�lat�r, Pozitifse h�zland�r�r)
        Vector3 forwardForce = transform.forward * windDot * strength * windEfficiency * windForwardPower;
        rb.AddForce(forwardForce, ForceMode.Acceleration);

        // Yana Savrulma (Drift)
        Vector3 driftForce = Vector3.Project(windDir, transform.right) * strength * windEfficiency * windSideDrift;
        rb.AddForce(driftForce, ForceMode.Acceleration);
    }

    // --- TET�KLEY�C�LER (TRIGGER) ---
    private void OnTriggerEnter(Collider other)
    {
        WindArea area = other.GetComponent<WindArea>();
        if (area != null)
        {
            currentWindZone = area;
            // Debug.Log("R�zgara Girdi: " + area.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        WindArea area = other.GetComponent<WindArea>();
        if (area != null && currentWindZone == area)
        {
            currentWindZone = null;
            // Debug.Log("R�zgardan ��kt�");
        }
    }

    // --- D��ER YARDIMCI FONKS�YONLAR ---
    void ApplyBuoyancy()
    {
        float diff = transform.position.y - waterLevel;
        if (diff < 0)
        {
            rb.AddForceAtPosition(Vector3.up * buoyancyForce * (1f - Mathf.Clamp01(diff / 2f)), transform.position, ForceMode.Acceleration);
        }
    }

    void AnimateSails()
    {
        float targetAngle = -horizontalInput * maxSailRotation;
        foreach (Transform sail in sails)
        {
            if (sail != null)
            {
                Quaternion targetRot = Quaternion.Euler(0, targetAngle, 0);
                sail.localRotation = Quaternion.Lerp(sail.localRotation, targetRot, Time.deltaTime * sailRotationSpeed);
            }
        }
    }

    void AnimateShipBody()
    {
        if (shipModel == null) return;
        float targetLean = -horizontalInput * leanAmount;
        Quaternion targetRot = Quaternion.Euler(0, 0, targetLean);
        shipModel.localRotation = Quaternion.Lerp(shipModel.localRotation, targetRot, Time.deltaTime * 3f);
    }

    void AnimateCamera()
    {
        if (cameraTransform == null) return;
        float targetZ = -horizontalInput * camLeanAmount;
        Quaternion targetRot = Quaternion.Euler(25, 0, targetZ);
        cameraTransform.localRotation = Quaternion.Lerp(cameraTransform.localRotation, targetRot, Time.deltaTime * camLeanSpeed);

        float targetX = -horizontalInput * camSlideAmount;
        Vector3 targetPos = new Vector3(defaultCamPos.x + targetX, defaultCamPos.y, defaultCamPos.z);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetPos, Time.deltaTime * camLeanSpeed);
    }

    void UpdateVFX()
    {
        if (waterVFX == null) return;
        var emission = waterVFX.emission;
        float speed = rb.linearVelocity.magnitude;
        emission.rateOverTime = speed * emissionMultiplier;
    }
}