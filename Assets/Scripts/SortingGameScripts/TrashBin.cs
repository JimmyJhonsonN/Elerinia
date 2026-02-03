using UnityEngine;
public class TrashBin : MonoBehaviour
{
    public string acceptedTrashType;
    public FeedbackUI feedbackUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TrashItem item = other.GetComponent<TrashItem>();
        if (item != null)
        {
            if (item.trashType == acceptedTrashType)
            {
                feedbackUI?.ShowCorrect();
                TrashSortingManager.Instance?.OnTrashSortedCorrectly(); // ✅
                Destroy(other.gameObject);
            }
            else
            {
                feedbackUI?.ShowWrong();
            }
        }
    }
}

