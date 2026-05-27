using UnityEngine;
using TMPro;
using System.Collections;

public class MessageTipUI : MonoBehaviour
{
    public TMP_Text messageText;
    public float showTime = 3f;

    private Coroutine currentCoroutine;

    private void Start()
    {
        if (messageText != null)
        {
            messageText.text = "";
            messageText.gameObject.SetActive(false);
        }
    }

    public void ShowMessage(string message)
    {
        if (messageText == null) return;

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        currentCoroutine = StartCoroutine(ShowMessageCoroutine(message));
    }

    private IEnumerator ShowMessageCoroutine(string message)
    {
        messageText.text = message;
        messageText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(showTime);

        messageText.text = "";
        messageText.gameObject.SetActive(false);
    }
}