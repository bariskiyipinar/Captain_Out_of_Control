using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [Header("Can Ayarlarý")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("Ses Efektleri")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;    
    [SerializeField] private AudioClip deathSound;   

    [Header("UI Referansý")]
    [SerializeField] private Image healthBarFill; 

    private AnimationController animationController;
    private PlayerController playerController;

    private void Start()
    {
        animationController = GetComponent<AnimationController>();
        playerController = GetComponent<PlayerController>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        UpdateUI();

        PlaySound(hitSound);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateUI()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }
    }

    private void Die()
    {
        currentHealth = 0;
        if (playerController != null) playerController.isDead = true;

        PlaySound(deathSound);

        if (animationController != null)
            animationController.SetAnimationState(AnimationState.Death);

        Invoke(nameof(sceneLoad), 2f);
        Debug.Log("Oyuncu Öldü!");
    }

    #region
    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void sceneLoad()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
  
    public void Heal(float amount)
    {
        currentHealth += amount;

     
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateUI(); 
        Debug.Log("Can alýndý! Yeni can: " + currentHealth);
    }
    #endregion
}