using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyDog : MonoBehaviour
{
	private enum State { Patrol, Chase, Return }
	private State currentState = State.Patrol;

	[Header("Патрулирование")]
	[SerializeField] private Transform[] patrolPoints;
	[SerializeField] private float patrolSpeed = 2f;

	[Header("Преследование")]
	[SerializeField] private float detectionRange = 5f;
	[SerializeField] private float chaseSpeed = 4f;
	[SerializeField] private float maxChaseDistance = 7f;

	[Header("Лай и урон")]
	[SerializeField] private float barkingRange = 1.5f;
	[SerializeField] private float damageCooldown = 1.5f;

	[Header("Спрайты")]
	[SerializeField] private Sprite normalSprite;
	[SerializeField] private Sprite barkingSprite;

	[Header("Ссылки")]
	[SerializeField] private CharacterPossessionManager possessionManager;

	private int currentPointIndex = 0;
	private bool isFacingRight = true;

	private Vector3 startPosition;
	private Transform chaseTarget;

	private SpriteRenderer spriteRenderer;
	private Rigidbody2D rb;
	private float lastDamageTime = -999f;

	void Start()
	{
		startPosition = transform.position;

		spriteRenderer = GetComponent<SpriteRenderer>();
		rb = GetComponent<Rigidbody2D>();

		if (spriteRenderer != null && normalSprite != null)
		{
			spriteRenderer.sprite = normalSprite;
		}
	}

	[System.Obsolete]
	void Update()
	{
		GameObject playerObj = possessionManager.GetCurrentCharacter();
		if (playerObj == null) return;

		chaseTarget = playerObj.transform;
		float distanceToPlayer = Vector2.Distance(transform.position, chaseTarget.position);
		float distanceFromStart = Vector2.Distance(transform.position, startPosition);

		switch (currentState)
		{
			case State.Patrol:
				SwitchToNormalSprite();
				Patrol();
				if (distanceToPlayer <= detectionRange)
				{
					currentState = State.Chase;
				}
				break;

			case State.Chase:
				if (distanceToPlayer > detectionRange * 1.5f || distanceFromStart > maxChaseDistance)
				{
					currentState = State.Return;
					SwitchToNormalSprite();
				}
				else
				{
					ChasePlayer();
					if (distanceToPlayer <= barkingRange)
					{
						SwitchToBarkingSprite();
						TryDealDamage();
					}
					else
					{
						SwitchToNormalSprite();
					}
				}
				break;

			case State.Return:
				SwitchToNormalSprite();
				ReturnToStart();
				if (Vector2.Distance(transform.position, startPosition) < 0.05f)
				{
					rb.MovePosition(startPosition);
					StopMoving();
					currentState = State.Patrol;
				}
				break;
		}
	}

	[System.Obsolete]
	void TryDealDamage()
	{
		if (Time.time - lastDamageTime < damageCooldown) return;

		GameObject currentChar = possessionManager.GetCurrentCharacter();
		if (currentChar == null) return;

		HealthManager healthManager = currentChar.transform.root.GetComponent<HealthManager>();
		if (healthManager == null) return;

		if (!healthManager.IsInvincible())
		{
			healthManager.TakeDamage();
			lastDamageTime = Time.time;
		}
	}

	void Patrol()
	{
		if (patrolPoints.Length == 0) return;

		Transform targetPoint = patrolPoints[currentPointIndex];
		Vector3 targetPosition = new Vector3(targetPoint.position.x, transform.position.y, transform.position.z);

		MoveTowards(targetPosition, patrolSpeed);

		if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
		{
			rb.MovePosition(targetPosition);
			StopMoving();
			currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
		}
	}

	void ChasePlayer()
	{
		if (chaseTarget == null) return;

		Vector3 targetPosition = new Vector3(chaseTarget.position.x, transform.position.y, transform.position.z);
		MoveTowards(targetPosition, chaseSpeed);
	}


	void ReturnToStart()
	{
		Vector3 targetPosition = new Vector3(startPosition.x, transform.position.y, transform.position.z);
		MoveTowards(targetPosition, patrolSpeed);
	}


	void MoveTowards(Vector3 target, float speed)
	{
		Vector3 currentPosition = transform.position;
		Vector3 direction = (target - currentPosition).normalized;

		if ((direction.x < 0 && isFacingRight) || (direction.x > 0 && !isFacingRight))
		{
			Flip();
		}

		Vector3 newPosition = currentPosition + direction * speed * Time.deltaTime;
		float dist = Vector3.Distance(currentPosition, target);

		if (dist < 0.01f)
		{
			rb.MovePosition(target);
			StopMoving();
		}
		else
		{
			rb.MovePosition(newPosition);
		}
	}


	void StopMoving()
	{
		rb.MovePosition(transform.position); 
	}

	void Flip()
	{
		isFacingRight = !isFacingRight;
		Vector3 scale = transform.localScale;
		scale.x *= -1;
		transform.localScale = scale;
	}

	void SwitchToNormalSprite()
	{
		if (spriteRenderer != null && normalSprite != null && spriteRenderer.sprite != normalSprite)
		{
			spriteRenderer.sprite = normalSprite;
		}
	}

	void SwitchToBarkingSprite()
	{
		if (spriteRenderer != null && barkingSprite != null && spriteRenderer.sprite != barkingSprite)
		{
			spriteRenderer.sprite = barkingSprite;
		}
	}

	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(transform.position, detectionRange);

		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(startPosition != Vector3.zero ? startPosition : transform.position, maxChaseDistance);

		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(transform.position, barkingRange);
	}
}