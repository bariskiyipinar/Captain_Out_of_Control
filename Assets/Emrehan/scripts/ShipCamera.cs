using UnityEngine;

public class ShipCamera : MonoBehaviour
{
    [Header("Takip Ayarlarý")]
    public Transform target; // Takip edilecek gemi

    [Header("Mesafe ve Yükseklik")]
    public Vector3 offset = new Vector3(0, 5f, -10f); // Gemiye göre nerede duralým?

    [Header("Yumuþaklýk Ayarlarý")]
    public float followSpeed = 5f; // Takip hýzý (Düþük = Daha yumuþak/Gecikmeli)
    public float rotateSpeed = 10f; // Dönüþ hýzý
    public bool isFollowing = true;//final
    void LateUpdate() // Kamera takibi için her zaman LateUpdate kullanýlýr
    {
        if (target == null) return;
        // Eðer takip kapalýysa (oyun bittiyse) hiçbir þey yapma, kamera dursun.
        if (!isFollowing) return;
        // --- 1. POZÝSYON TAKÝBÝ ---
        // Geminin arkasýndaki hedef noktayý hesapla
        // TransformPoint: Geminin o anki dönüþüne göre arkasýný bulur
        Vector3 targetPosition = target.TransformPoint(offset);

        // Kamerayý o noktaya yumuþakça kaydýr (Lerp)
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * followSpeed);

        // --- 2. ROTASYON TAKÝBÝ (BAKIÞ) ---
        // Kameranýn bakmasý gereken yönü bul (Gemiye bak)
        // Geminin biraz yukarýsýna (target.up * 2) bakmasýný saðlýyoruz ki gemi ortada kalsýn
        Vector3 lookDirection = (target.position + target.up * 2f) - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

        // Yumuþakça o yöne dön
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotateSpeed);
    }
}