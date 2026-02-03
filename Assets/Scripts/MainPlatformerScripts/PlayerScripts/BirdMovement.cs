using UnityEngine;
using UnityEngine.InputSystem;

public class BirdMovement : MonoBehaviour
{
	private Rigidbody2D rb;
	private Animator animator;

	[Header("Movement")]
	public float moveSpeed = 5f;
	private float horizontalInput;

	[Header("Flight")]
	public float ascendSpeed = 5f;
	public float defaultHeight = 1.25f;

	private bool facingRight = true;
	private bool isFlying = false;
	private float flightCooldown = 0.1f; // защита от спама анимации
	private float flightTimer = 0f;

	private void Awake()
	{
		rb = GetComponentInParent<Rigidbody2D>();
		animator = GetComponent<Animator>();
	}

	private void Start()
	{
		Vector3 pos = rb.position;
		rb.position = new Vector2(pos.x, defaultHeight);
	}

	private void Update()
	{
		Vector2 velocity = rb.linearVelocity;
		velocity.x = horizontalInput * moveSpeed;
		rb.linearVelocity = velocity;

		// Поворот
		if (horizontalInput > 0 && !facingRight)
			Flip();
		else if (horizontalInput < 0 && facingRight)
			Flip();

		flightTimer += Time.deltaTime;

		UpdateAnimations();
	}

	private void UpdateAnimations()
	{
		float currentHeight = rb.position.y;
		bool isMovingVertically = Mathf.Abs(rb.linearVelocity.y) > 0.1f;

		// При каждом нажатии на пробел Flying проигрывается вручную (один раз)
		// Здесь управляем только покоем:
		if (!isMovingVertically)
		{
			if (currentHeight > defaultHeight + 0.05f)
				animator.Play("Planning");
			else
				animator.Play("Idle");
		}
	}

	public void Move(InputAction.CallbackContext context)
	{
		horizontalInput = context.ReadValue<Vector2>().x;
	}

	public void Jump(InputAction.CallbackContext context)
	{
		if (context.performed && flightTimer > flightCooldown)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, ascendSpeed);
			animator.Play("Flying", 0, 0f);
			flightTimer = 0f; // сбрасываем таймер для защиты от спама
		}
	}

	private void Flip()
	{
		facingRight = !facingRight;
		Vector3 scale = transform.localScale;
		scale.x *= -1;
		transform.localScale = scale;
	}
}
