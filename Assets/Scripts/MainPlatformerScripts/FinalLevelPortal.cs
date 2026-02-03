using UnityEngine;
using UnityEngine.SceneManagement;

public class FimalLevelPortal : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!other.CompareTag("Player")) return;

		if (GarbageUIManager.Instance.AllGarbageCollected())
		{
			SceneManager.LoadScene("BossLevel");
		}
		else
		{
			Debug.Log("Собери весь мусор, прежде чем перейти на ритм-уровень!");

		}
	}
}
