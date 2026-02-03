using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DogMovement : MonoBehaviour, IHurtable
{
	private Rigidbody2D rb;
	private Animator animator;

	[Header("Movement")]
	public float moveSpeed = 10f;
	private float horizontalMovement;

	[Header("Jumping")]
	public float jumpPower = 15f;

	[Header("GroundCheck")]
	public Transform groundCheckPos;
	public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
	public LayerMask groundLayer;
	private bool facingRight = true;

	[Header("Barking")]
	public SpriteRenderer spriteRenderer;
	public Sprite normalSprite;
	public Sprite barkSprite;
	public float barkDuration = 0.5f;
	private bool isBarking = false;

	private void Awake()
	{
		rb = GetComponentInParent<Rigidbody2D>();
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, rb.linearVelocity.y);

		if (horizontalMovement > 0 && !facingRight)
			Flip();
		else if (horizontalMovement < 0 && facingRight)
			Flip();

		bool isGrounded = IsGrounded();
		animator.SetFloat("Speed", Mathf.Abs(horizontalMovement));
		animator.SetBool("IsJumping", !isGrounded);
		animator.SetFloat("VerticalVelocity", isGrounded ? 0 : rb.linearVelocity.y);
	}

	public void Move(InputAction.CallbackContext context)
	{
		horizontalMovement = context.ReadValue<Vector2>().x;
	}

	public void Jump(InputAction.CallbackContext context)
	{
		if (context.performed && IsGrounded())
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
		}
		else if (context.canceled && rb.linearVelocity.y > 0)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
		}
	}

	private bool IsGrounded()
	{
		return Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer);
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

	public void Bark(InputAction.CallbackContext context)
	{
		if (context.performed && !isBarking)
		{
			StartCoroutine(DoBark());
		}
	}

	private IEnumerator DoBark()
	{
		isBarking = true;
		spriteRenderer.sprite = barkSprite;

		yield return new WaitForSeconds(barkDuration);

		spriteRenderer.sprite = normalSprite;
		isBarking = false;
	}


	public void OnHurt()
	{
		animator.SetTrigger("IsHurt");
	}
}
