using UnityEngine;

public class TrashItem : MonoBehaviour
{
	private void Start()
{
    if (TrashSortingManager.Instance != null)
        TrashSortingManager.Instance.RegisterTrashItem();
}

	public string trashType; // Укажи в инспекторе: "Organic", "Plastic", "Glass", и т.д.
	
}
