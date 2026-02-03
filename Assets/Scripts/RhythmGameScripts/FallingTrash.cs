using UnityEngine;

public class FallingTrash : MonoBehaviour
{
    public string trashType;
    public float fallSpeed = 3f;

    private RhythmGameManager gameManager;

    [System.Obsolete]
    void Start()
    {
        gameManager = FindObjectOfType<RhythmGameManager>();
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // Проверка: если мусор упал ниже экрана (например, ниже -4 по Y)
        if (transform.position.y < -4f)
        {
            gameManager.OnMissTrash(this);
            Destroy(gameObject);
        }
    }
}
