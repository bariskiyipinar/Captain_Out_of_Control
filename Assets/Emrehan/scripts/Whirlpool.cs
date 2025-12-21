using UnityEngine;

[RequireComponent(typeof(AudioSource))] // Otomatik ses bileþeni ekler
public class Whirlpool : MonoBehaviour
{
    [Header("Girdap Fizik Ayarlarý")]
    public float pullForce = 100f;    // Çekim gücü
    public float swirlForce = 150f;   // Döndürme gücü
    public float whirlpoolRadius = 20f; // Etki alaný yarýçapý

    [Header("Girdap Ses Ayarlarý")]
    public AudioClip whirlpoolSound;  // Ses dosyasý
    [Range(0, 1)] public float maxVolume = 1f; // Maksimum ses
    public float fadeSpeed = 2f;      // Sesin artýþ hýzý

    private AudioSource audioSource;
    private bool isPlayerInside = false; // Oyuncu içinde mi?

    void Start()
    {
        // Ses ayarlarýný yap
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = whirlpoolSound;
        audioSource.loop = true;
        audioSource.volume = 0f; // Sessiz baþla
        audioSource.spatialBlend = 0.8f; // Sesi biraz 3D yap (Merkezden gelsin)

        if (whirlpoolSound != null)
            audioSource.Play();
    }

    void Update()
    {
        // --- SES YÖNETÝMÝ (FADE IN/OUT) ---
        // Gemi içerdeyse sesi maxVolume yap, deðilse 0 yap
        float targetVol = isPlayerInside ? maxVolume : 0f;

        // Sesi yumuþakça hedefe kaydýr
        audioSource.volume = Mathf.Lerp(audioSource.volume, targetVol, Time.deltaTime * fadeSpeed);
    }

    // --- FÝZÝK KISMI (SENÝN KODUN) ---
    private void OnTriggerStay(Collider other)
    {
        // Rigidbody'yi en güvenli yoldan alýyoruz
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            Vector3 direction = transform.position - other.transform.position;
            float distance = direction.magnitude;

            if (distance < whirlpoolRadius)
            {
                // Uzaklýða göre güç çarpaný (Merkezde 1, kenarda 0)
                float forceIntensity = 1f - (distance / whirlpoolRadius);

                // 1. Merkeze Çekme
                rb.AddForce(direction.normalized * pullForce * forceIntensity, ForceMode.Acceleration);

                // 2. Etrafýnda Döndürme (Cross Product ile dik vektör)
                Vector3 swirlDir = Vector3.Cross(direction, Vector3.up).normalized;
                rb.AddForce(swirlDir * swirlForce * forceIntensity, ForceMode.Acceleration);

                // 3. Batma Etkisi
                rb.AddForce(Vector3.down * pullForce * 0.1f * forceIntensity, ForceMode.Acceleration);
            }
        }
    }

    // --- GÝRÝÞ ÇIKIÞ KONTROLÜ (SES ÝÇÝN) ---
    private void OnTriggerEnter(Collider other)
    {
        // Giren þey bizim gemi mi? (Parent kontrolüyle garantiye alýyoruz)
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