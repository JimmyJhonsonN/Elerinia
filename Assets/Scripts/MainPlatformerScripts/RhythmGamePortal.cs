using UnityEngine;
using UnityEngine.SceneManagement;

public class RhythmGamePortal : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!other.CompareTag("Player")) return;

		if (GarbageUIManager.Instance.AllGarbageCollected())
		{
			SceneManager.LoadScene("RhythmGameScene");
		}
		else
		{
			Debug.Log("Собери весь мусор, прежде чем перейти на ритм-уровень!");
		}
	}
}
