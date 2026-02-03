using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MusarioHealthManager : MonoBehaviour
{
    [Header("Сердечки здоровья")]
    public GameObject[] hearts; // 5 сердечек Musario

    [Header("Настройки урона")]
    public float flashDuration = 0.2f;
    public int maxHealth = 5;

    private int currentHealth;
    private SpriteRenderer sr;

    public int damageAmount = 1;

    [Header("Имя сцены победы")]
    public string victorySceneName = "VictoryScene";

    private void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();

        UpdateHearts();
    }

    public void TakeDamage()
    {
        if (currentHealth <= 0) return;

        currentHealth--;
        UpdateHearts();
        StartCoroutine(FlashDamage());

        if (currentHealth <= 0)
        {
            OnBossDefeat();
        }
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(i < currentHealth);
        }
    }

    private IEnumerator FlashDamage()
    {
        if (sr == null) yield break;

        Color originalColor = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        sr.color = originalColor;
    }

    private void OnBossDefeat()
    {
        Destroy(gameObject);

        if (!string.IsNullOrEmpty(victorySceneName))
        {
            SceneManager.LoadScene(victorySceneName);
        }
    }
}
