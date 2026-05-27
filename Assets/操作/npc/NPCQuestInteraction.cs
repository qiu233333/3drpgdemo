using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class NPCQuestInteraction : MonoBehaviour
{
    private enum DialogueMode
    {
        None,
        BeforeQuest,
        SubmitQuest,
        AfterQuest
    }

    [Header("NPC 信息")]
    public string npcName = "村长";

    [Header("接任务前对话")]
    [TextArea(2, 5)]
    public string[] beforeQuestDialogue;

    [Header("提交任务时对话")]
    [TextArea(2, 5)]
    public string[] submitQuestDialogue;

    [Header("任务完成后对话")]
    [TextArea(2, 5)]
    public string[] afterQuestDialogue;

    [Header("任务设置")]
    public string questTitle = "制作任务";
    [TextArea(2, 5)]
    public string questDescription = "制作一个任务物品并交给 NPC。";
    public ItemData requiredItem;

    [Header("UI")]
    public TMP_Text interactTipText;
    public GameObject dialoguePanel;
    public TMP_Text npcNameText;
    public TMP_Text dialogueText;

    [Header("按键")]
    public Key interactKey = Key.F;

    private bool playerInRange = false;
    private bool dialogueOpen = false;
    private int dialogueIndex = 0;
    private DialogueMode currentDialogueMode = DialogueMode.None;

    private QuestManager questManager;

    private void Start()
    {
        questManager = QuestManager.Instance;

        if (questManager == null)
        {
            questManager = FindFirstObjectByType<QuestManager>();
        }

        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerInRange) return;

        if (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            OnInteractKeyPressed();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        UpdateInteractTip();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        CloseDialogue();
    }

    private void OnInteractKeyPressed()
    {
        if (dialogueOpen)
        {
            NextDialogue();
            return;
        }

        if (questManager == null)
        {
            Debug.LogError("没有找到 QuestManager！");
            return;
        }

        if (questManager.currentState == QuestManager.QuestState.None)
        {
            OpenDialogue(DialogueMode.BeforeQuest);
        }
        else if (questManager.currentState == QuestManager.QuestState.Active)
        {
            // 任务未完成前，不触发 NPC 对话
            Debug.Log("任务未完成，不能触发下一段对话。");
        }
        else if (questManager.currentState == QuestManager.QuestState.ReadyToComplete)
        {
            bool completed = questManager.CompleteQuest();

            if (completed)
            {
                OpenDialogue(DialogueMode.SubmitQuest);
            }
        }
        else if (questManager.currentState == QuestManager.QuestState.Completed)
        {
            OpenDialogue(DialogueMode.AfterQuest);
        }
    }

    private void OpenDialogue(DialogueMode mode)
    {
        dialogueOpen = true;
        dialogueIndex = 0;
        currentDialogueMode = mode;

        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        if (npcNameText != null)
        {
            npcNameText.text = npcName;
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.ShowCursor("Dialogue");
        }

        ShowCurrentDialogue();
    }

    private void NextDialogue()
    {
        dialogueIndex++;

        string[] lines = GetCurrentDialogueLines();

        if (lines == null || dialogueIndex >= lines.Length)
        {
            FinishDialogue();
            return;
        }

        ShowCurrentDialogue();
    }

    private void ShowCurrentDialogue()
    {
        string[] lines = GetCurrentDialogueLines();

        if (dialogueText == null) return;

        if (lines == null || lines.Length == 0)
        {
            dialogueText.text = "...";
            return;
        }

        dialogueText.text = lines[dialogueIndex];
    }

    private string[] GetCurrentDialogueLines()
    {
        switch (currentDialogueMode)
        {
            case DialogueMode.BeforeQuest:
                return beforeQuestDialogue;

            case DialogueMode.SubmitQuest:
                return submitQuestDialogue;

            case DialogueMode.AfterQuest:
                return afterQuestDialogue;

            default:
                return null;
        }
    }

    private void FinishDialogue()
    {
        DialogueMode finishedMode = currentDialogueMode;

        CloseDialogue();

        if (finishedMode == DialogueMode.BeforeQuest)
        {
            if (questManager != null)
            {
                questManager.AcceptQuest(
                    questTitle,
                    questDescription,
                    requiredItem
                );
            }
        }

        UpdateInteractTip();
    }

    public void CloseDialogue()
    {
        dialogueOpen = false;
        dialogueIndex = 0;
        currentDialogueMode = DialogueMode.None;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.HideCursor("Dialogue");
        }

        if (playerInRange)
        {
            UpdateInteractTip();
        }
    }

    private void UpdateInteractTip()
    {
        if (interactTipText == null) return;

        if (!playerInRange)
        {
            interactTipText.gameObject.SetActive(false);
            return;
        }

        if (questManager == null)
        {
            questManager = QuestManager.Instance;
        }

        if (questManager == null)
        {
            interactTipText.gameObject.SetActive(false);
            return;
        }

        if (questManager.currentState == QuestManager.QuestState.None)
        {
            interactTipText.gameObject.SetActive(true);
            interactTipText.text = "按 F 与 " + npcName + " 对话";
        }
        else if (questManager.currentState == QuestManager.QuestState.Active)
        {
            interactTipText.gameObject.SetActive(true);

            string itemName = requiredItem != null ? requiredItem.itemName : "任务物品";
            interactTipText.text = "请先完成任务：获得 " + itemName;
        }
        else if (questManager.currentState == QuestManager.QuestState.ReadyToComplete)
        {
            interactTipText.gameObject.SetActive(true);
            interactTipText.text = "按 F 提交任务";
        }
        else if (questManager.currentState == QuestManager.QuestState.Completed)
        {
            interactTipText.gameObject.SetActive(true);
            interactTipText.text = "按 F 与 " + npcName + " 对话";
        }
    }
}