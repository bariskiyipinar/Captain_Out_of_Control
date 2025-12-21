using UnityEngine;

public class FinishLine : MonoBehaviour
{
    [Header("Yönetici Baðlantýsý")]
    public GameEndingManager gameManager; // Bitiþ emrini kime verecek?

    private bool hasTriggered = false; // Sadece bir kere çalýþsýn

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return; // Zaten bittiyse tekrar çalýþma

        // Çarpan þeyin Gemi olup olmadýðýný kontrol et (Garanti yöntem)
        if (other.GetComponentInParent<ShipController>() != null)
        {
            hasTriggered = true;
            Debug.Log("Bitiþ Çizgisine Ulaþýldý!");

            // Yöneticiye oyunu bitirmesini söyle
            if (gameManager != null)
            {
                gameManager.EndGame();
            }
            else
            {
                Debug.LogError("FinishLine scriptine GameManager atanmamýþ!");
            }
        }
    }

    // Editörde çizgiyi görebilmek için kýrmýzý bir kutu çizelim
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f); // Kýrmýzý þeffaf
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
    }
}