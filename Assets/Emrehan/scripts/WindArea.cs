using UnityEngine;

[RequireComponent(typeof(AudioSource))] // Otomatik olarak AudioSource ekler
public class WindArea : MonoBehaviour
{
    [Header("Bölge Ayarlarý")]
    public Vector3 direction = Vector3.forward;
    public float strength = 10f;

    [Header("Görsel Efekt")]
    public ParticleSystem windParticles;

    [Header("Ses Efekti")]
    public AudioClip windSound; // Rüzgar sesi dosyasý
    public float maxVolume = 0.5f; // Ses en fazla ne kadar çýksýn?
    public float fadeSpeed = 2f;   // Sesin artýþ/azalýþ hýzý

    private AudioSource audioSource;
    private bool isPlayerInside = false; // Gemi içeride mi?

    void Start()
    {
        // AudioSource bileþenini al ve ayarla
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = windSound;
        audioSource.loop = true; // Ses sürekli dönsün
        audioSource.volume = 0f; // Baþlangýçta sessiz olsun
        audioSource.playOnAwake = false;

        // Eðer ses dosyasý atandýysa çalmaya baþla (ama sesi 0 olduðu için duyulmaz)
        if (windSound != null) audioSource.Play();
    }

    void Update()
    {
        // --- GÖRSEL KISIM ---
        if (windParticles != null)
        {
            if (direction != Vector3.zero)
                windParticles.transform.rotation = Quaternion.LookRotation(direction);

            var main = windParticles.main;
            main.startSpeed = strength * 2f;
            var emission = windParticles.emission;
            emission.rateOverTime = strength * 0.5f;
        }

        // --- SES KISMI (FADE IN / FADE OUT) ---
        if (audioSource != null)
        {
            // Hedef ses seviyesi: Gemi içerideyse maxVolume, dýþarýdaysa 0
            float targetVol = isPlayerInside ? maxVolume : 0f;

            // Mevcut sesi hedefe doðru yumuþakça kaydýr (Lerp)
            audioSource.volume = Mathf.Lerp(audioSource.volume, targetVol, Time.deltaTime * fadeSpeed);

            // Performans için: Ses tamamen kýsýldýysa ve gemi dýþarýdaysa durdurabiliriz
            // Ama sürekli loop olmasý daha pürüzsüz geçiþ saðlar, o yüzden Play() kalýyor.
        }
    }

    // --- GEMÝ GÝRÝÞ ÇIKIÞ KONTROLÜ ---

    private void OnTriggerEnter(Collider other)
    {
        // Önce çarpan objenin kendisine bak, yoksa ebeveynlerine (Parent) bak
        ShipController ship = other.GetComponentInParent<ShipController>();

        if (ship != null)
        {
            isPlayerInside = true;
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Çýkarken de ayný kontrolü yapýyoruz
        ShipController ship = other.GetComponentInParent<ShipController>();

        if (ship != null)
        {
            isPlayerInside = false;
            
        }
    }

    // --- GIZMOS ---
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 1, 0.2f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);

        Gizmos.color = Color.blue;
        Vector3 center = transform.position;
        Vector3 dir = transform.TransformDirection(direction.normalized) * 3f;
        Gizmos.DrawRay(center, dir);
        Gizmos.DrawSphere(center + dir, 0.5f);
    }

    public Vector3 GetWorldDirection()
    {
        return transform.TransformDirection(direction).normalized;
    }
}