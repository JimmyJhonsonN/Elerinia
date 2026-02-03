using UnityEngine;

public class CatFollower : MonoBehaviour
{
    public Transform targetToFollow; // Девочка
    public float followSpeed = 4f;
    public float followDistance = 2f;

    private CharacterPossessionManager possessionManager;
    private GameObject catCharacter;

    [System.Obsolete]
    private void Start()
    {
        possessionManager = FindObjectOfType<CharacterPossessionManager>();  
        catCharacter = gameObject; // этот скрипт висит на объекте Cat
    }

    private void Update()
    {
        if (possessionManager == null) return;

        // Проверяем, управляет ли сейчас игрок именно кошкой
        if (possessionManager.GetCurrentCharacter() == catCharacter)
        {
            return; // Кошка сейчас под управлением, не следуем
        }

        // Следуем за девочкой
        float distance = Vector2.Distance(transform.position, targetToFollow.position);
        if (distance > followDistance)
        {
            Vector3 newPos = Vector3.MoveTowards(transform.position, targetToFollow.position, followSpeed * Time.deltaTime);
            transform.position = newPos;
        }
    }
}
