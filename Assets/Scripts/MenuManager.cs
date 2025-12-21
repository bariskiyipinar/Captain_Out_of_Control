using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("UI Elemanlarý")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject quitButton;
    [SerializeField] private GameObject title;
    [SerializeField] private GameObject howToPlay;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject UICanvas;

    [Header("Kamera Ayarlarý")]
    [SerializeField] private Camera mainCamera; // Menüde kullanýlan kamera
    [SerializeField] private Camera gameCamera; // Oyun baþladýðýnda aktif olacak kamera
    [SerializeField] private Transform gameCameraLocation; // Geçiþ yapýlacak hedef nokta
    [SerializeField] private float transitionSpeed = 2f;

    private bool isTransitioning = false;
    private bool isHowToPlayActive = false;

    public void PlayGame()
    {
        playButton.SetActive(false);
        quitButton.SetActive(false);
        title.SetActive(false);
        howToPlay.SetActive(false);
        UICanvas.SetActive(true);
        isTransitioning = true;
    }

    private void Update()
    {
        if (isTransitioning)
        {
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                gameCameraLocation.position,
                Time.deltaTime * transitionSpeed
            );

            mainCamera.transform.rotation = Quaternion.Slerp(
                mainCamera.transform.rotation,
                gameCameraLocation.rotation,
                Time.deltaTime * transitionSpeed
            );

            if (Vector3.Distance(mainCamera.transform.position, gameCameraLocation.position) < 0.1f)
            {
                mainCamera.transform.position = gameCameraLocation.position;
                mainCamera.transform.rotation = gameCameraLocation.rotation;
                isTransitioning = false;
                StartGame();
            }
        }
    }

    private void StartGame()
    {
        Debug.Log("Kamera yerine ulaþtý, menü kamerasý kapatýlýyor...");

        // 1. Menü kamerasýný kapat
        if (mainCamera != null) mainCamera.gameObject.SetActive(false);

        // 2. Oyun kamerasýný aç
        if (gameCamera != null) gameCamera.gameObject.SetActive(true);

        // 3. Karakter veya gemi kontrollerini burada açabilirsin
    }

    public void HowToPlayButton()
    {
        isHowToPlayActive = !isHowToPlayActive;
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(isHowToPlayActive);

        playButton.SetActive(!isHowToPlayActive);
        quitButton.SetActive(!isHowToPlayActive);
        title.SetActive(!isHowToPlayActive);
    }

    public void QuitGame() => Application.Quit();
}