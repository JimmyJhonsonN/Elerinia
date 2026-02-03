using UnityEngine;

public class TrashDamageDealer : MonoBehaviour
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		MusarioHealthManager musario = collision.GetComponent<MusarioHealthManager>();
		if (musario != null)
		{
			musario.TakeDamage();
			Destroy(gameObject);
			return;
		}
	}
	
	private void OnCollisionEnter2D(Collision2D collision)
	{
		 GirlHealthManager girl = collision.collider.GetComponent<GirlHealthManager>();
        if (girl != null && !girl.IsInvincible())
        {
            girl.TakeDamage();
            Destroy(gameObject);
        }
	}
}
