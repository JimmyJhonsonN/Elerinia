using UnityEngine;
using UnityEngine.InputSystem;

public class TrashClickHandler : MonoBehaviour
{
    public InputAction clickAction;

    private TrashDraggable currentTrash;

    private void OnEnable()
    {
        clickAction.Enable();
        clickAction.performed += OnClickPerformed;
    }

    private void OnDisable()
    {
        clickAction.performed -= OnClickPerformed;
        clickAction.Disable();
    }

    private void OnClickPerformed(InputAction.CallbackContext context)
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (hit.collider != null)
        {
            TrashDraggable trash = hit.collider.GetComponent<TrashDraggable>();
            if (trash != null)
            {
                currentTrash = trash;
                trash.StartDragging();
            }
        }
    }

    void Update()
    {
        if (currentTrash != null)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                Vector2 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                currentTrash.UpdateDrag(worldPos);
            }
            else
            {
                currentTrash.StopDragging();
                currentTrash = null;
            }
        }
    }
}
