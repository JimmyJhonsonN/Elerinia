using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class HealthManager : MonoBehaviour
{
	public GameObject[] hearts; // 5 сердец
	public GameObject gameOverPanel; // Панель Game Over

	private int currentHealth;
	private CharacterPossessionManager possessionManager;

	private bool isInvincible = false;
	public float invincibilityDuration = 3f;
	public float flashInterval = 0.2f;

	[System.Obsolete]
	void Start()
	{
		currentHealth = hearts.Length;
		UpdateHearts();
		gameOverPanel.SetActive(false);

		possessionManager = FindObjectOfType<CharacterPossessionManager>();
	}

	[System.Obsolete]
	public void TakeDamage()
	{
		if (currentHealth <= 0 || isInvincible) return;

		currentHealth--;
		UpdateHearts();

		if (possessionManager != null)
		{
			GameObject currentCharacter = possessionManager.GetCurrentCharacter();
			IHurtable hurtable = currentCharacter.GetComponent<IHurtable>();
			if (hurtable != null)
			{
				hurtable.OnHurt();
			}
		}

		if (currentHealth <= 0)
		{
			GameOver();
		}
		else
		{
			StartCoroutine(InvincibilityCoroutine());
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

	private IEnumerator InvincibilityCoroutine()
	{
		isInvincible = true;

		GameObject currentChar = possessionManager.GetCurrentCharacter();
		SpriteRenderer sr = currentChar.GetComponentInChildren<SpriteRenderer>();

		if (sr != null)
		{
			float elapsed = 0f;
			bool toggle = false;

			while (elapsed < invincibilityDuration)
			{
				sr.color = toggle ? Color.white : Color.red;
				toggle = !toggle;

				yield return new WaitForSeconds(flashInterval);
				elapsed += flashInterval;
			}

			sr.color = Color.white;
		}

		isInvincible = false;
	}

	public bool IsInvincible()
	{
		return isInvincible;
	}
}
