using UnityEngine;
using System.Collections;

public class SpawnPoint : MonoBehaviour
{
    [Header("Referanslar")]
    [SerializeField] private GameObject shipObject;
    [SerializeField] private CameraController camControl;
    [SerializeField] private Animator spawnAnimator;

    [Header("Ayarlar")]
    [SerializeField] private float waitTime = 1f;
    [SerializeField] private GameObject timer;

    [Header("Noktalar")]
    [SerializeField] private Transform disembarkPoint;

    // STATÝK DEÐÝÞKENLER
    private static GameObject globalPlayerRef;
    private static bool globalIsPlayerOnShip = false;

    // Bu deðiþken SADECE bu liman objesinin içindeysek true olur
    private bool isObjectInside = false;

    private void Update()
    {
        // Sadece isObjectInside TRUE ise F tuþu çalýþýr
        if (isObjectInside && Input.GetKeyDown(KeyCode.F))
        {
            if (globalIsPlayerOnShip)
            {
                DisembarkFromShip();
            }
            else
            {
                if (globalPlayerRef == null) return;
                StartCoroutine(BoardingProcess());
            }
        }

        // GÜVENLÝK ÖNLEMÝ: Eðer gemiyle gidiyorsan ve hiçbir liman tetikleyicisi 
        // çalýþmýyorsa isObjectInside'ý bir sonraki karede kapatmasý için 
        // her kare sonunda false'a çekebiliriz (veya Exit'i güçlendirebiliriz).
    }

    private IEnumerator BoardingProcess()
    {
        // Binme baþladýðýnda buradaki 'içeride olma' durumunu zorla kapatýyoruz 
        // ki gemi hareket etmeden önce F'e basýlýrsa tekrar inmesin.
        isObjectInside = false;

        if (spawnAnimator != null)
            spawnAnimator.SetTrigger("Spawn");

        yield return new WaitForSeconds(waitTime);

        if (globalPlayerRef != null)
        {
            globalPlayerRef.SetActive(false);
            globalIsPlayerOnShip = true;
        }

        shipObject.SetActive(true);
        ShipController2 shipScript = shipObject.GetComponent<ShipController2>();
        if (shipScript != null) shipScript.enabled = true;

        if (timer != null) timer.SetActive(false);

        if (camControl != null)
        {
            camControl.ChangeTarget(shipObject.transform, -40f, 40f, 30f, true);
        }

        Debug.Log("Gemiye binildi. Artýk denizin ortasýnda inemezsin.");
    }

    private void DisembarkFromShip()
    {
        if (globalPlayerRef == null) return;

        // Gemiyi durdur
        ShipController2 shipScript = shipObject.GetComponent<ShipController2>();
        if (shipScript != null) shipScript.enabled = false;

        Rigidbody shipRb = shipObject.GetComponent<Rigidbody>();
        if (shipRb != null)
        {
            shipRb.linearVelocity = Vector3.zero;
            shipRb.angularVelocity = Vector3.zero;
        }

        // Karakteri bu limanýn iniþ noktasýna taþý ve aç
        globalPlayerRef.transform.position = disembarkPoint.position;
        globalPlayerRef.SetActive(true);

        if (camControl != null)
        {
            camControl.ChangeTarget(globalPlayerRef.transform, -15f, 30f, 50f, false);
        }

        if (timer != null) timer.SetActive(true);

        globalIsPlayerOnShip = false;

        // Ýndikten sonra liman alanýnda olduðumuz için isObjectInside tekrar kontrol edilecek
        Debug.Log("Liman alanýna inildi: " + gameObject.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Temas olduðu sürece her karede bu deðiþkeni true tutar
        if (other.CompareTag("Player") || other.gameObject == shipObject)
        {
            isObjectInside = true;

            if (other.CompareTag("Player") && globalPlayerRef == null)
                globalPlayerRef = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Alandan uzaklaþtýðýn AN kesinlikle false yap
        if (other.CompareTag("Player") || other.gameObject == shipObject)
        {
            isObjectInside = false;
            Debug.Log(gameObject.name + " alanýndan çýkýldý. F tuþu pasif.");
        }
    }
}