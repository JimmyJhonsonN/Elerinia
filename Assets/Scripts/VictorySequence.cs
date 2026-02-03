using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictorySequence : MonoBehaviour
{
    [Header("Изображения победы")]
    public GameObject scene5; // Картинка с побежденным Мусарио
    public GameObject scene6; // Картинка с надписью "Конец"

    [Header("Настройки тайминга")]
    public float delayToEndScene = 10f; // Задержка перед финальной надписью

    void Start()
    {
        // Включаем сцену 5, выключаем сцену 6
        scene5.SetActive(true);
        scene6.SetActive(false);

        // Запускаем последовательность
        StartCoroutine(ShowEnding());
    }

    IEnumerator ShowEnding()
    {
        yield return new WaitForSeconds(delayToEndScene);

        // Показываем сцену 6
        scene5.SetActive(false);
        scene6.SetActive(true);
    }
}
