using UnityEngine;

public class ShipController : MonoBehaviour
{
    [Header("Y�zd�rme & Hareket")]
    public float waterLevel = 0f;
    public float buoyancyForce = 15f;
    public float motorForce = 2000f;
    public float steerForce = 200f;
    public float maxSpeed = 20f;
    public Vector3 centerOfMassOffset = new Vector3(0, -1f, 0);

    [Header("Yelken �ovu")]
    public Transform[] sails;
    public float maxSailRotation = 30f;
    public float sailRotationSpeed = 5f;

    [Header("Gemi G�vde Yatmas�")]
    public Transform shipModel; // Geminin 3D modeli (Child)
    public float leanAmount = 5f;

    [Header("Kamera �ovu (Side Shift)")]
    public Transform cameraTransform; // Kamera veya Kamera Pivotu
    public float camLeanAmount = 2f;  // Yan yatma a��s�
    public float camSlideAmount = 50f; // Sa�a-sola kayma mesafesi
    public float camLeanSpeed = 2f;

    private Rigidbody rb;
    private float verticalInput;
    private float horizontalInput;
    private Vector3 defaultCamPos;
    [Header("VFX Ayarlar�")]
    public ParticleSystem waterVFX; // Hata veren de�i�keni burada tan�ml�yoruz
    public float emissionMultiplier = 5f;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMassOffset;

        if (cameraTransform != null)
            defaultCamPos = cameraTransform.localPosition;
    }

    void Update()
    {
        // Girdileri al
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        // G�rsel efektleri �al��t�r
        AnimateSails();
        AnimateShipBody();
        AnimateCamera(); // HATA BURADAYDI, ARTIK TEK B�R TANE VAR
        if (waterVFX == null) return;

        // Partik�l sisteminin emisyon mod�l�ne ula��yoruz
        var emission = waterVFX.emission;

        // Geminin h�z� artt�k�a saniyede ��kan partik�l say�s�n� art�r�yoruz
        // Gemi durdu�unda (h�z 0 oldu�unda) k�p�k ��kmas� durur
        float speed = rb.linearVelocity.magnitude;
        emission.rateOverTime = speed * emissionMultiplier;
    }

    void FixedUpdate()
    {
        ApplyBuoyancy();
        ApplyMovement();
    }

    void ApplyBuoyancy()
    {
        float diff = transform.position.y - waterLevel;
        if (diff < 0)
        {
            rb.AddForceAtPosition(Vector3.up * buoyancyForce * (1f - Mathf.Clamp01(diff / 2f)), transform.position, ForceMode.Acceleration);
        }
    }

    void ApplyMovement()
    {
        // �leri Hareket
        if (verticalInput != 0)
            rb.AddRelativeForce(Vector3.forward * verticalInput * motorForce, ForceMode.Acceleration);

        // H�z S�n�r�
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        // D�n��
        if (rb.linearVelocity.magnitude > 0.1f)
            rb.AddRelativeTorque(Vector3.up * horizontalInput * steerForce * verticalInput * Time.fixedDeltaTime, ForceMode.VelocityChange);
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

        // 1. Rotasyon (Yat��)
        float targetZ = -horizontalInput * camLeanAmount;
        Quaternion targetRot = Quaternion.Euler(25, 0, targetZ);
        cameraTransform.localRotation = Quaternion.Lerp(cameraTransform.localRotation, targetRot, Time.deltaTime * camLeanSpeed);

        // 2. Pozisyon (Yana Kayma)
        float targetX = -horizontalInput * camSlideAmount;
        Vector3 targetPos = new Vector3(defaultCamPos.x + targetX, defaultCamPos.y, defaultCamPos.z);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, targetPos, Time.deltaTime * camLeanSpeed);
    }
}

