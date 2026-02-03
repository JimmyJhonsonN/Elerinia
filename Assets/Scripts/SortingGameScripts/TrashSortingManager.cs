using UnityEngine;
using UnityEngine.SceneManagement;

public class TrashSortingManager : MonoBehaviour
{
	public static TrashSortingManager Instance;

	public int totalTrashCount;
	private int sortedCorrectly = 0;

	public GameObject plasticPrefab;
	public GameObject paperPrefab;
	public GameObject glassPrefab;
	public Transform spawnArea;
	public Vector2 spawnAreaSize = new Vector2(2f, 1f); 


	void Start()
	{		
	int plastic = TrashAmountTransfer.Instance.PlasticCount;
	int paper = TrashAmountTransfer.Instance.PaperCount;
	int glass = TrashAmountTransfer.Instance.GlassCount;
	
	

	SpawnTrash("Plastic", plastic);
	SpawnTrash("Paper", paper);
	SpawnTrash("Glass", glass);
	}

	private void Awake()
	{
		if (Instance == null)
			Instance = this;
		else
			Destroy(gameObject);
	}

	public void RegisterTrashItem()
	{
		totalTrashCount++;
	}

	public void OnTrashSortedCorrectly()
	{
		sortedCorrectly++;

		if (sortedCorrectly >= totalTrashCount)
		{
			Debug.Log("Все объекты отсортированы! Загружается следующий уровень...");
			LoadNextLevel();
		}
	}

	private void LoadNextLevel()
	{
		SceneManager.LoadScene("2PlatformerScene");
	}
	
void SpawnTrash(string type, int count)
{
	GameObject prefab = null;
	switch (type)
	{
		case "Plastic": prefab = plasticPrefab; break;
		case "Paper": prefab = paperPrefab; break;
		case "Glass": prefab = glassPrefab; break;
	}

	for (int i = 0; i < count; i++)
	{
		Vector2 spawnPos = new Vector2(
			Random.Range(spawnArea.position.x - spawnAreaSize.x / 2f, spawnArea.position.x + spawnAreaSize.x / 2f),
			Random.Range(spawnArea.position.y - spawnAreaSize.y / 2f, spawnArea.position.y + spawnAreaSize.y / 2f)
		);

		Instantiate(prefab, spawnPos, Quaternion.identity);
	}
}

private void OnDrawGizmosSelected()
{
	if (spawnArea == null) return;

	Gizmos.color = Color.yellow;
	Gizmos.DrawWireCube(spawnArea.position, spawnAreaSize);
}


}


