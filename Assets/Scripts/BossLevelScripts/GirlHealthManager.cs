using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GirlHealthManager : MonoBehaviour
{
    public GameObject[] hearts;           // Сердечки UI
    public GameObject gameOverPanel;     // Панель Game Over

    public float invincibilityDuration = 2f;
    public float flashInterval = 0.2f;

    private int currentHealth;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        currentHealth = hearts.Length;
        UpdateHearts();
        gameOverPanel.SetActive(false);

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void TakeDamage()
    {
        if (isInvincible || currentHealth <= 0) return;

        currentHealth--;
        UpdateHearts();

        if (currentHealth <= 0)
        {
            GameOver();
        }
        else
        {
            StartCoroutine(InvincibilityFlash());
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(i < currentHealth);
        }
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    IEnumerator InvincibilityFlash()
    {
        isInvincible = true;

        float elapsed = 0f;
        bool toggle = false;

        while (elapsed < invincibilityDuration)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = toggle ? Color.red : Color.white;

            toggle = !toggle;
            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        isInvincible = false;
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }
}
