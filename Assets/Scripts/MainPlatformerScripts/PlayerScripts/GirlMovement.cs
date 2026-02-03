using UnityEngine;
using UnityEngine.InputSystem;

public class GirlMovement : MonoBehaviour, IHurtable
{
	private Rigidbody2D rb;
	private Animator animator;

	[Header("Movement")]
	public float moveSpeed = 5f;
	private float horizontalMovement;

	[Header("Jumping")]
	public float jumpPower = 7f;

	[Header("GroundCheck")]
	public Transform groundCheckPos;
	public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
	public LayerMask groundLayer;
	private bool facingRight = true;

	[Header("Climbing")]
	private bool canClimb = false;
	private bool isClimbing = false;
	private float verticalMovement = 0f;

	[Header("Climb Collision Control")]
	public string beamLayerName = "Beam";
	private int playerLayer;
	private int beamLayer;
	private bool collisionDisabled = false;

	private void Awake()
	{
		rb = GetComponentInParent<Rigidbody2D>();
		animator = GetComponent<Animator>();

		playerLayer = gameObject.layer;
		beamLayer = LayerMask.NameToLayer(beamLayerName);
	}

	private void Update()
	{
		if (isClimbing)
		{
			rb.gravityScale = 0f;
			rb.linearVelocity = new Vector2(0f, verticalMovement * moveSpeed);

			if (!collisionDisabled)
			{
				Physics2D.IgnoreLayerCollision(playerLayer, beamLayer, true);
				collisionDisabled = true;
			}
		}
		else
		{
			rb.gravityScale = 1f;
			rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, rb.linearVelocity.y);

			if (collisionDisabled)
			{
				Physics2D.IgnoreLayerCollision(playerLayer, beamLayer, false);
				collisionDisabled = false;
			}
		}

		// Поворот
		if (!isClimbing)
		{
			if (horizontalMovement > 0 && !facingRight)
				Flip();
			else if (horizontalMovement < 0 && facingRight)
				Flip();
		}

		// Анимации
		bool grounded = IsGrounded();
		animator.SetFloat("Speed", Mathf.Abs(horizontalMovement));
		animator.SetBool("IsJumping", !grounded);
		animator.SetFloat("VerticalVelocity", isClimbing ? verticalMovement : (grounded ? 0 : rb.linearVelocity.y));
	}

	public void Move(InputAction.CallbackContext context)
	{
		horizontalMovement = context.ReadValue<Vector2>().x;

		if (isClimbing && Mathf.Abs(horizontalMovement) > 0.1f)
		{
			StopClimbing();
		}
	}

	public void Jump(InputAction.CallbackContext context)
	{
		if (isClimbing) return;

		if (context.performed && IsGrounded())
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
		}
		else if (context.canceled && rb.linearVelocity.y > 0)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
		}
	}

	public void ClimbUp(InputAction.CallbackContext context)
	{
		if (!canClimb) return;

		if (context.performed)
		{
			verticalMovement = 1f;
			isClimbing = true;
		}
		else if (context.canceled)
		{
			verticalMovement = 0f;
		}
	}

	public void ClimbDown(InputAction.CallbackContext context)
	{
		if (!canClimb) return;

		if (context.performed)
		{
			verticalMovement = -1f;
			isClimbing = true;
		}
		else if (context.canceled)
		{
			verticalMovement = 0f;
		}
	}

	private bool IsGrounded()
	{
		return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0f, groundLayer);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawCube(groundCheckPos.position, groundCheckSize);
	}

	private void Flip()
	{
		facingRight = !facingRight;
		Vector3 scale = transform.localScale;
		scale.x *= -1;
		transform.localScale = scale;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Ladder"))
		{
			canClimb = true;
		}
	}

	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.CompareTag("Ladder"))
		{
			canClimb = false;
			StopClimbing();
		}
	}

	private void StopClimbing()
	{
		isClimbing = false;
		verticalMovement = 0f;

		if (collisionDisabled)
		{
			Physics2D.IgnoreLayerCollision(playerLayer, beamLayer, false);
			collisionDisabled = false;
		}
	}

	public void OnHurt()
	{
		animator.SetTrigger("IsHurt");
	}
}
