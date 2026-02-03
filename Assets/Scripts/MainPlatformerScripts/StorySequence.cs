using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StorySequence : MonoBehaviour
{
    [Header("Список изображений (объекты-контейнеры)")]
    public GameObject[] storyImages;

    [Header("Интервал показа каждого изображения (в секундах)")]
    public float imageDisplayTime = 4f;

    [Header("Имя или номер сцены, куда перейти после показа")]
    public string nextSceneName = "1PlatformerScene";

    private int currentIndex = 0;

    void Start()
    {
        foreach (GameObject img in storyImages)
        {
            img.SetActive(false);
        }

        StartCoroutine(ShowSequence());
    }

    IEnumerator ShowSequence()
    {
        while (currentIndex < storyImages.Length)
        {
            storyImages[currentIndex].SetActive(true);

            yield return new WaitForSeconds(imageDisplayTime);

            storyImages[currentIndex].SetActive(false);

            currentIndex++;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}
