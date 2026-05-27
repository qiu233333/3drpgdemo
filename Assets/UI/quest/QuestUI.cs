using UnityEngine;
using TMPro;
using System.Collections;

public class QuestUI : MonoBehaviour
{
    public GameObject questPanel;
    public TMP_Text questTitleText;
    public TMP_Text questContentText;

    private Coroutine hideCoroutine;

    private void Start()
    {
        HideQuest();
    }

    public void ShowQuest(string title, string content)
    {
        // 如果之前有延迟隐藏任务，重新显示任务时先取消
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        if (questPanel != null)
            questPanel.SetActive(true);

        if (questTitleText != null)
            questTitleText.text = title;

        if (questContentText != null)
            questContentText.text = content;
    }

    public void ShowQuestAndHideAfter(string title, string content, float delay)
    {
        ShowQuest(title, content);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HideAfterDelay(delay));
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        HideQuest();

        hideCoroutine = null;
    }

    public void HideQuest()
    {
        if (questPanel != null)
            questPanel.SetActive(false);

        if (questTitleText != null)
            questTitleText.text = "";

        if (questContentText != null)
            questContentText.text = "";
    }
}