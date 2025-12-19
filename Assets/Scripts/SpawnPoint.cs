using UnityEngine;
using System.Collections;

public class SpawnPoint : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private GameObject shipObject;       // Sahnedeki Gemi objesi
    [SerializeField] private CameraController camControl;  // Kamera scripti
    [SerializeField] private Animator spawnAnimator;      // Gemi/Liman animatörü

    [Header("Ayarlar")]
    [SerializeField] private float waitTime = 1f;             // Animasyonun bitiþ süresi
    [SerializeField] private float shipCamOffset = -65f;        // Gemideyken kamera uzaklýðý

    [SerializeField] private GameObject timer;

    private bool isPlayerInside = false;
    private GameObject playerRef;

    private void Update()
    {
        if (isPlayerInside && Input.GetKeyDown(KeyCode.F))
        {
            StartCoroutine(BoardingProcess());
        }
    }

    private IEnumerator BoardingProcess()
    {
        if (spawnAnimator != null)
            spawnAnimator.SetTrigger("Spawn");

        yield return new WaitForSeconds(waitTime);

        playerRef.SetActive(false);
        shipObject.SetActive(true);
        
        ShipController shipScript = shipObject.GetComponent<ShipController>();
        if (shipScript != null) shipScript.enabled = true;
        timer.SetActive(false);

        // GEMÝYE GEÇÝÞ AYARLARI:
        // -60: Arka mesafe, 60: Yükseklik, 50: Kameranýn aþaðý bakýþ açýsý (X rotation)
        // SpawnPoint.cs içindeki BoardingProcess Coroutine'i içinde:
        if (camControl != null)
        {
            // Son parametre 'true' -> Gemi için rotasyonlu takip baþlar
            camControl.ChangeTarget(shipObject.transform, -100f, 100f, 30f, true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = true;
            playerRef = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
        }
    }
}