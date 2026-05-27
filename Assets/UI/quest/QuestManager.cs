using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public enum QuestState
    {
        None,
        Active,
        ReadyToComplete,
        Completed
    }

    [Header("任务 UI")]
    public QuestUI questUI;

    [Header("背包")]
    public BagItemUI bagItemUI;

    [Header("玩家数据")]
    public PlayerStats playerStats;

    [Header("任务奖励")]
    public int rewardExp = 20;

    [Header("任务完成提示")]
    public MessageTipUI messageTipUI;

    [Header("任务完成特效")]
    public ParticleSystem questCompleteEffect;
    public GameObject questCompleteEffectPrefab;
    public Transform effectSpawnPoint;
    public float effectDestroyTime = 3f;

    [Header("任务完成音效")]
    public AudioSource audioSource;
    public AudioClip questCompleteSound;

    public QuestState currentState = QuestState.None;

    private string questTitle;
    private string questDescription;
    private ItemData requiredItem;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (bagItemUI == null)
        {
            bagItemUI = FindFirstObjectByType<BagItemUI>();
        }

        if (questUI == null)
        {
            questUI = FindFirstObjectByType<QuestUI>();
        }

        if (playerStats == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                playerStats = playerObj.GetComponent<PlayerStats>();
            }

            if (playerStats == null)
            {
                playerStats = FindFirstObjectByType<PlayerStats>();
            }
        }
        if (messageTipUI == null)
        {
            messageTipUI = FindFirstObjectByType<MessageTipUI>();
        }

        if (effectSpawnPoint == null && playerStats != null)
        {
            effectSpawnPoint = playerStats.transform;
        }

        if (bagItemUI != null)
        {
            bagItemUI.OnBagChanged += RefreshQuestStatus;
        }
    }

    private void OnDestroy()
    {
        if (bagItemUI != null)
        {
            bagItemUI.OnBagChanged -= RefreshQuestStatus;
        }
    }

    public void AcceptQuest(string title, string description, ItemData item)
    {
        if (currentState != QuestState.None)
        {
            return;
        }

        questTitle = title;
        questDescription = description;
        requiredItem = item;

        currentState = QuestState.Active;

        RefreshQuestStatus();

        Debug.Log("接取任务：" + questTitle);
    }

    public void RefreshQuestStatus()
    {
        if (currentState != QuestState.Active && currentState != QuestState.ReadyToComplete)
        {
            return;
        }

        if (bagItemUI != null && requiredItem != null && bagItemUI.HasItem(requiredItem))
        {
            currentState = QuestState.ReadyToComplete;

            if (questUI != null)
            {
                questUI.ShowQuest(
                    questTitle,
                    questDescription + "\n\n状态：可完成，返回 NPC 提交"
                );
            }
        }
        else
        {
            currentState = QuestState.Active;

            if (questUI != null)
            {
                string itemName = requiredItem != null ? requiredItem.itemName : "任务物品";

                questUI.ShowQuest(
                    questTitle,
                    questDescription + "\n\n目标：获得 " + itemName + "\n状态：进行中"
                );
            }
        }
    }

    public bool CanSubmitQuest()
    {
        return currentState == QuestState.ReadyToComplete;
    }

    public bool CompleteQuest()
    {
        if (!CanSubmitQuest())
        {
            return false;
        }

        // 先改成 Completed，避免 RemoveItem 触发 OnBagChanged 后又把任务状态改回 Active
        currentState = QuestState.Completed;

        if (bagItemUI != null && requiredItem != null)
        {
            bagItemUI.RemoveItem(requiredItem);
        }

        // 增加任务经验
        if (playerStats != null)
        {
            playerStats.AddExp(rewardExp);
            Debug.Log("获得经验：" + rewardExp);
        }
        else
        {
            Debug.LogWarning("没有找到 PlayerStats，无法增加经验！");
        }

        // 任务栏显示完成信息，2 秒后隐藏
        if (questUI != null)
        {
            questUI.ShowQuestAndHideAfter(
                questTitle,
                "任务已完成\n获得经验：" + rewardExp,
                2f
            );
        }

        // 屏幕提示
        if (messageTipUI != null)
        {
            messageTipUI.ShowMessage("任务完成！获得经验：" + rewardExp);
        }

        // 播放场景中的粒子特效
        if (questCompleteEffect != null)
        {
            questCompleteEffect.Play();
        }

        // 生成特效预制体
        if (questCompleteEffectPrefab != null)
        {
            Vector3 spawnPosition = effectSpawnPoint != null
                ? effectSpawnPoint.position
                : transform.position;

            GameObject effectObj = Instantiate(
                questCompleteEffectPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Destroy(effectObj, effectDestroyTime);
        }

        // 播放音效
        if (audioSource != null && questCompleteSound != null)
        {
            audioSource.PlayOneShot(questCompleteSound);
        }

        Debug.Log("任务完成：" + questTitle);

        return true;
    }

    public bool IsQuestActive()
    {
        return currentState == QuestState.Active;
    }

    public bool IsQuestCompleted()
    {
        return currentState == QuestState.Completed;
    }
}