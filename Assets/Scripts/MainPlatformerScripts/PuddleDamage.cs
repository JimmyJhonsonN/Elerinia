using UnityEngine;

public class PuddleDamage : MonoBehaviour
{
    private HealthManager healthManager;
    private bool playerInPuddle = false;
    private GameObject player;

    [System.Obsolete]
    void Start()
    {
        healthManager = FindObjectOfType<HealthManager>();
    }

    [System.Obsolete]
    void Update()
    {
        if (playerInPuddle && player != null)
        {
            if (!healthManager.IsInvincible())
            {
                healthManager.TakeDamage();
            }
        }
    }

    [System.Obsolete]
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInPuddle = true;
            player = other.gameObject;

            healthManager.TakeDamage();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInPuddle = false;
            player = null;
        }
    }
}
