using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class IslandMusicArea : MonoBehaviour
{
    [Header("Müzik Ayarlarý")]
    public AudioClip islandMusic;   // Adada çalacak müzik
    [Range(0, 1)] public float maxVolume = 0.5f; // Müzik ne kadar yüksek çýksýn?
    public float fadeSpeed = 1f;    // Müziðin giriþ/çýkýþ hýzý

    private AudioSource audioSource;
    private bool isPlayerInside = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = islandMusic;
        audioSource.loop = true;        // Müzik sürekli dönsün
        audioSource.volume = 0f;        // Baþlangýçta sessiz
        audioSource.playOnAwake = true;

        // ÖNEMLÝ: Müzik genelde "Atmosfer" olduðu için 2D (Her yerden) duyulmalý.
        // Eðer adanýn merkezinden gelsin istiyorsan bunu 0.8f yapabilirsin.
        audioSource.spatialBlend = 0f;  // 0 = 2D (Kafanýn içinde), 1 = 3D (Uzaklaþýnca azalýr)

        if (islandMusic != null) audioSource.Play();
    }

    void Update()
    {
        // Gemi içerideyse sesi aç, dýþarýdaysa kýs
        float targetVol = isPlayerInside ? maxVolume : 0f;
        audioSource.volume = Mathf.Lerp(audioSource.volume, targetVol, Time.deltaTime * fadeSpeed);
    }

    // --- GEMÝ GÝRÝÞ / ÇIKIÞ ---
    private void OnTriggerEnter(Collider other)
    {
        // Gemiyi babasýndan (Parent) taný (Garanti yöntem)
        if (other.GetComponentInParent<ShipController>() != null)
        {
            isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<ShipController>() != null)
        {
            isPlayerInside = false;
        }
    }
}