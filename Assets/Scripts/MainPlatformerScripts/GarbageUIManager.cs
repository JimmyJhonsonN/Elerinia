using TMPro;
using UnityEngine;

public class GarbageUIManager : MonoBehaviour
{
	public static GarbageUIManager Instance;

	[SerializeField] private TextMeshProUGUI plasticText;
	[SerializeField] private TextMeshProUGUI paperText;
	[SerializeField] private TextMeshProUGUI glassText;

	private int plasticCount = 0;
	private int paperCount = 0;
	private int glassCount = 0;
	
	[SerializeField] private int totalPlastic = 0;
	[SerializeField] private int totalPaper = 0;
	[SerializeField] private int totalGlass = 0;

	public void RegisterPlastic() => totalPlastic++;
	public void RegisterPaper() => totalPaper++;
	public void RegisterGlass() => totalGlass++;

public bool AllGarbageCollected()
{
	return plasticCount >= totalPlastic &&
		   paperCount >= totalPaper &&
		   glassCount >= totalGlass;
}

	
	void Awake()
	{
		if (Instance == null) Instance = this;
		else Destroy(gameObject);
	}

	public void AddPlastic(int amount = 1)
	{
		plasticCount += amount;
		plasticText.text = $"Plastic: {plasticCount}";
	}

	public void AddPaper(int amount = 1)
	{
		paperCount += amount;
		paperText.text = $"Paper: {paperCount}";
	}

	public void AddGlass(int amount = 1)
	{
		glassCount += amount;
		glassText.text = $"Glass: {glassCount}";
	}
	
	public int GetPlasticCount() => plasticCount;
	public int GetPaperCount() => paperCount;
	public int GetGlassCount() => glassCount;

}
