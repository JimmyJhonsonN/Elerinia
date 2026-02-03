using UnityEngine;

public class LinearTrashFlight : MonoBehaviour
{
	private Vector3 target;
	private float speed;
	private string originalLayer;
	private float restoreDelay;

	private bool flying = true;

	public void Init(Vector3 targetPos, float flySpeed, string originalLayerName, float delay)
	{
		target = targetPos;
		speed = flySpeed;
		originalLayer = originalLayerName;
		restoreDelay = delay;

		Destroy(gameObject, 5f); // безопасность: автоудаление через 5 сек
		StartCoroutine(RestoreLayerAfterDelay());
	}

	private void Update()
{
	if (!flying) return;

	transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

	if (Vector2.Distance(transform.position, target) < 0.2f)
	{
		flying = false;

		// Включаем коллайдер, чтобы сработал OnTriggerEnter2D
		Collider2D col = GetComponent<Collider2D>();
		if (col != null)
		{
			col.enabled = true;
			col.isTrigger = true; // обязательно!
		}

		Destroy(this); // удаляем только скрипт полета, не сам объект!
	}
}


	private System.Collections.IEnumerator RestoreLayerAfterDelay()
	{
		yield return new WaitForSeconds(restoreDelay);
		gameObject.layer = LayerMask.NameToLayer(originalLayer);
	}
}
