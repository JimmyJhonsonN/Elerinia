using UnityEngine;
using UnityEngine.SceneManagement;

public class TrashSortingPortal : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!other.CompareTag("Player")) return;

		if (GarbageUIManager.Instance.AllGarbageCollected())
		{
    	// Передаем значения в TrashAmountTransfer
    	TrashAmountTransfer.Instance.SetCounts(
        GarbageUIManager.Instance.GetPlasticCount(),
        GarbageUIManager.Instance.GetPaperCount(),
        GarbageUIManager.Instance.GetGlassCount()
    	);

    	SceneManager.LoadScene("TrashSortingScene");
		}

		else
		{
			Debug.Log("Собери весь мусор, прежде чем перейти на уровень сортировки!");
			// Тут можно показать UI-подсказку
		}
	}
}
