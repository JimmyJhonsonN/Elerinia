using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackUI : MonoBehaviour
{
    public GameObject correctIcon;
    public GameObject wrongIcon;
    public float showDuration = 1f;

    public void ShowCorrect()
    {
        StopAllCoroutines();
        StartCoroutine(ShowTemporary(correctIcon));
    }

    public void ShowWrong()
    {
        StopAllCoroutines();
        StartCoroutine(ShowTemporary(wrongIcon));
    }

    private IEnumerator ShowTemporary(GameObject icon)
    {
        correctIcon.SetActive(false);
        wrongIcon.SetActive(false);

        icon.SetActive(true);
        yield return new WaitForSeconds(showDuration);
        icon.SetActive(false);
    }
}
