using UnityEngine;

public class GarbagePickup : MonoBehaviour
{
	public enum GarbageType { Plastic, Paper, Glass }
	public GarbageType type;
	
	private void Start()
{
    switch (type)
    {
        case GarbageType.Plastic:
            GarbageUIManager.Instance.RegisterPlastic();
            break;
        case GarbageType.Paper:
            GarbageUIManager.Instance.RegisterPaper();
            break;
        case GarbageType.Glass:
            GarbageUIManager.Instance.RegisterGlass();
            break;
    }
}


	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player"))
		{
			switch (type)
			{
				case GarbageType.Plastic:
					GarbageUIManager.Instance.AddPlastic();
					break;
				case GarbageType.Paper:
					GarbageUIManager.Instance.AddPaper();
					break;
				case GarbageType.Glass:
					GarbageUIManager.Instance.AddGlass();
					break;
			}

			Destroy(gameObject);
		}
	}
}
