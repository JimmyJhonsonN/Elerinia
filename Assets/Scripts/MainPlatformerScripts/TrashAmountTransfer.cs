using UnityEngine;

public class TrashAmountTransfer : MonoBehaviour
{
    public static TrashAmountTransfer Instance;

    public int PlasticCount;
    public int PaperCount;
    public int GlassCount;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Сохраняется между сценами
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetCounts(int plastic, int paper, int glass)
    {
        PlasticCount = plastic;
        PaperCount = paper;
        GlassCount = glass;
    }
}
