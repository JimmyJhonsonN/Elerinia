using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TrashDraggable : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void StartDragging()
    {
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
    }

    public void UpdateDrag(Vector2 newPos)
    {
        rb.MovePosition(newPos);
    }

    public void StopDragging()
    {
        rb.gravityScale = 1;
    }
}
