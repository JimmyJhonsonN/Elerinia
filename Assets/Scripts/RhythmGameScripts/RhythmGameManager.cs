using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class RhythmGameManager : MonoBehaviour
{
	[Header("Trash Prefabs")]
	public GameObject paperPrefab;
	public GameObject plasticPrefab;
	public GameObject glassPrefab;

	[Header("Spawn Points (Paper, Plastic, Glass)")]
	public Transform[] spawnPoints = new Transform[3];

	[Header("UI")]
	public UIManager uiManager;
	
	[Header("Level Transition")]
	public string nextSceneName = "3PlatformerScene";


	private float spawnTimer;
	public float spawnInterval = 1.5f;

	private List<FallingTrash> activeTrash = new List<FallingTrash>();

	private int score = 0;
	private int combo = 0;
	

	private void OnEnable()
	{
		RhythmInputHandler.OnHitInput += HandleHitInput;
	}

	private void OnDisable()
	{
		RhythmInputHandler.OnHitInput -= HandleHitInput;
	}

   private void Update()
{
	spawnTimer += Time.deltaTime;
	if (spawnTimer >= spawnInterval)
	{
		SpawnTrash();
		spawnTimer = 0f;
	}

	// Удаляем ушедший за пределы мусор
	for (int i = activeTrash.Count - 1; i >= 0; i--)
	{
		if (activeTrash[i].transform.position.y < -5f)
		{
			Destroy(activeTrash[i].gameObject);
			activeTrash.RemoveAt(i);

			combo = 0;
			uiManager.UpdateCombo(combo);
		}
	}
}

	private void SpawnTrash()
	{
		int lane = Random.Range(0, 3);
		GameObject prefab = null;

		switch (lane)
		{
			case 0: prefab = paperPrefab; break;
			case 1: prefab = plasticPrefab; break;
			case 2: prefab = glassPrefab; break;
		}

		var instance = Instantiate(prefab, spawnPoints[lane].position, Quaternion.identity);
		FallingTrash trash = instance.GetComponent<FallingTrash>();
		if (trash != null)
		{
			activeTrash.Add(trash);
		}
	}

	
private void HandleHitInput(string type)
{
	var candidates = activeTrash.FindAll(t =>
		t.trashType == type &&
		t.transform.position.y <= -1.5f &&
		t.transform.position.y >= -3f
	);

	if (candidates.Count > 0)
	{
		var target = candidates[0];
		float closestDistance = Mathf.Abs(target.transform.position.y + 2.25f);

		foreach (var t in candidates)
		{
			float dist = Mathf.Abs(t.transform.position.y + 2.25f);
			if (dist < closestDistance)
			{
				target = t;
				closestDistance = dist;
			}
		}

		score += 100;
		combo++;
		uiManager.UpdateScore(score);
		uiManager.UpdateCombo(combo);
		uiManager.ShowFeedback("Hit!", Color.white);

		activeTrash.Remove(target);
		Destroy(target.gameObject);

		if (score >= 5000)
		{
    		SceneManager.LoadScene(nextSceneName);
		}

	}
	else
	{
		combo = 0;
		uiManager.UpdateCombo(combo);
		uiManager.ShowFeedback("Miss!", Color.red);
	}
}

public void OnMissTrash(FallingTrash trash)
{
	if (activeTrash.Contains(trash))
		activeTrash.Remove(trash);

	combo = 0;
	uiManager.UpdateCombo(combo);
	uiManager.ShowFeedback("Miss!", Color.red);
}

}
