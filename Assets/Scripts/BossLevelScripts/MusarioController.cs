using UnityEngine;

public class MusarioThrower : MonoBehaviour
{
    [Header("Trash Settings")]
    public GameObject[] trashPrefabs;
    public Transform throwPoint;
    public float throwForce = 8f;
    public float throwInterval = 2f;
    public Vector2 throwDirection = new Vector2(0.5f, 1f);

    [Header("Sprites")]
    public Sprite idleSprite;      // Обычный спрайт
    public Sprite throwSprite;     // Спрайт броска

    private float timer;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Debug.LogError("SpriteRenderer not found on Musario!");
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= throwInterval)
        {
            ThrowTrash();
            timer = 0f;
        }
    }

    void ThrowTrash()
    {
        // Переключить спрайт
        if (sr != null && throwSprite != null)
        {
            sr.sprite = throwSprite;
            Invoke(nameof(ResetSprite), 0.3f); // вернуть обычный спрайт через 0.3 секунды
        }

        GameObject trash = Instantiate(
            trashPrefabs[Random.Range(0, trashPrefabs.Length)],
            throwPoint.position,
            Quaternion.identity
        );

        Rigidbody2D rb = trash.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 force = throwDirection.normalized * throwForce;
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }

    void ResetSprite()
    {
        if (sr != null && idleSprite != null)
        {
            sr.sprite = idleSprite;
        }
    }
}
