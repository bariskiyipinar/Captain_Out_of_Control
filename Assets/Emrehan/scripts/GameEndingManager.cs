using UnityEngine;
using UnityEngine.UI; // UI iþlemleri için
using UnityEngine.SceneManagement; // Restart butonu için

public class GameEndingManager : MonoBehaviour
{
    [Header("Baðlantýlar")]

    public ShipController2 shipController; // Oyuncunun kontrolünü kapatmak için
    public Rigidbody shipRigidbody;     // Gemiyi otomatik yürütmek için

    [Header("UI Ayarlarý")]
    public CanvasGroup endScreenUI;     // Görünür olacak menü (Canvas Group olmalý)
    public float fadeSpeed = 1f;        // Menünün geliþ hýzý

    private bool isGameOver = false;

    void Start()
    {
        // Baþlangýçta bitiþ ekraný görünmesin ve etkileþime kapalý olsun
        if (endScreenUI != null)
        {
            endScreenUI.alpha = 0f;
            endScreenUI.interactable = false;
            endScreenUI.blocksRaycasts = false;
        }
    }

    void Update()
    {
        // Oyun bittiyse UI yavaþça belirsin (Fade In)
        if (isGameOver && endScreenUI != null)
        {
            endScreenUI.alpha += Time.deltaTime * fadeSpeed;
        }
    }

    void FixedUpdate()
    {
        // Oyun bittiyse gemiyi otomatik olarak sonsuzluða sür
        if (isGameOver && shipRigidbody != null)
        {
            // Gemiyi ileri doðru ittir (Motor gücünün yarýsý kadar yeterli)
            shipRigidbody.AddRelativeForce(Vector3.forward * 1000f, ForceMode.Acceleration);
        }
    }

    // --- BU FONKSÝYONU ÇAÐIRINCA OYUN BÝTER ---
    public void EndGame()
    {
        if (isGameOver) return; // Zaten bittiyse tekrar çalýþma
        isGameOver = true;

        

        // 2. Oyuncu Kontrolünü Kapat (Artýk yön veremesin)
        if (shipController != null) shipController.enabled = false;

        // 3. UI Etkileþimini Aç
        if (endScreenUI != null)
        {
            endScreenUI.interactable = true;
            endScreenUI.blocksRaycasts = true;
        }

        Debug.Log("Oyun Bitti! Gemi uzaklaþýyor...");
    }

    // Butonlara baðlayacaðýn fonksiyonlar
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Oyundan Çýkýldý");
    }
}