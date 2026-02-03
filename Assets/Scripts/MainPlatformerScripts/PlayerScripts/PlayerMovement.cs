using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	public Rigidbody2D rb; 
	[Header("Movement")] 
	public float moveSpeed = 5f;
	float horizontalMovement;
	
	[Header("Jumping")]
	public float jumpPower = 7f;
	
	[Header("GroundCheck")]
	public Transform groundCheckPos;
	public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
	public LayerMask groundLayer;
	
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, rb.linearVelocity.y);
	}
	
	public void Move(InputAction.CallbackContext context)
	{
		horizontalMovement = context.ReadValue<Vector2>().x;
	}
	
	public void Jump(InputAction.CallbackContext context)
	{
		if(isGrounded())
		{
			if(context.performed)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
		}
		
		else if(context.canceled)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);
		}
		}
	}
	
	private bool isGrounded()
	{
		if(Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer))
		{
			return true;
		}
		return false;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawCube(groundCheckPos.position, groundCheckSize);
	}
}
