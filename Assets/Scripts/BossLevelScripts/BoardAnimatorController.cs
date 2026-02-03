using UnityEngine;

public class BoardAnimatorController : MonoBehaviour
{
    [Header("Animator и параметры")]
    private Animator animator;
    private bool isPrimarySideDown = true; // левая сторона изначально вниз
    private bool hasTrash = false;
    private GameObject attachedTrash;

    [Header("Ссылки на зоны")]
    public Transform leftZone;
    public Transform rightZone;

    [Header("Позиции для зон")]
    public Transform leftZoneDownPos;
    public Transform leftZoneUpPos;
    public Transform rightZoneDownPos;
    public Transform rightZoneUpPos;

    [Header("Настройки тегов")]
    public string trashTag = "Trash";
    public string playerTag = "Player";

    [Header("Цель (Musario) и параметры полета")]
    public Transform musarioTarget;
    public float flySpeed = 10f;
    public float restoreLayerDelay = 1.5f;

    [Header("Слои")]
    public string trashLayer = "Trash";
    public string flyingLayer = "FlyingTrash";

    [Header("Шанс прикрепления мусора (0–100%)")]
    [Range(0f, 100f)] public float attachChance = 20f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            HandlePlayerEnter(collision.transform);
        }
    }

    private void HandlePlayerEnter(Transform player)
    {
        bool playerOnLeft = player.position.x < transform.position.x;

        if (playerOnLeft != isPrimarySideDown)
        {
            if (hasTrash)
                LaunchTrash();

            isPrimarySideDown = playerOnLeft;
            PlayTiltAnimation();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag(trashTag) || hasTrash) return;

        bool trashOnLeft = collision.transform.position.x < transform.position.x;
        Transform activeZone = trashOnLeft ? leftZone : rightZone;

        Collider2D zoneCollider = activeZone.GetComponent<Collider2D>();
        Collider2D trashCollider = collision.GetComponent<Collider2D>();

        if (zoneCollider != null && trashCollider != null && zoneCollider.bounds.Intersects(trashCollider.bounds))
        {
            // Рандомная проверка прикрепления
            if (Random.value * 100f > attachChance) return;

            hasTrash = true;
            attachedTrash = collision.gameObject;

            trashCollider.enabled = false;
            Rigidbody2D rb = attachedTrash.GetComponent<Rigidbody2D>();
            if (rb != null) rb.bodyType = RigidbodyType2D.Static;
        }
    }

    private void LaunchTrash()
    {
        if (attachedTrash == null || musarioTarget == null) return;

        Rigidbody2D rb = attachedTrash.GetComponent<Rigidbody2D>();
        Collider2D col = attachedTrash.GetComponent<Collider2D>();

        if (col != null) col.enabled = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;

        attachedTrash.layer = LayerMask.NameToLayer(flyingLayer);

        LinearTrashFlight flight = attachedTrash.AddComponent<LinearTrashFlight>();
        flight.Init(musarioTarget.position, flySpeed, trashLayer, restoreLayerDelay);

        attachedTrash = null;
        hasTrash = false;
    }

    private void PlayTiltAnimation()
    {
        if (isPrimarySideDown)
        {
            animator.SetTrigger("TiltLeft");
            PositionZones(true);
        }
        else
        {
            animator.SetTrigger("TiltRight");
            PositionZones(false);
        }
    }

    private void PositionZones(bool leftSideDown)
    {
        if (leftSideDown)
        {
            leftZone.position = leftZoneDownPos.position;
            rightZone.position = rightZoneUpPos.position;
        }
        else
        {
            leftZone.position = leftZoneUpPos.position;
            rightZone.position = rightZoneDownPos.position;
        }
    }
}
