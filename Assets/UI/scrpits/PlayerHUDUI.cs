using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUDUI : MonoBehaviour
{
    [Header("数据来源")]
    public PlayerStats playerStats;

    [Header("姓名")]
    public TMP_Text[] nameTexts;

    [Header("等级")]
    public TMP_Text[] levelTexts;

    [Header("经验值")]
    public Slider[] expSliders;
    public TMP_Text[] expTexts;

    [Header("血量")]
    public Slider[] hpSliders;
    public TMP_Text[] hpTexts;

    [Header("蓝量")]
    public Slider[] mpSliders;
    public TMP_Text[] mpTexts;

    [Header("体力")]
    public Slider[] staminaSliders;
    public TMP_Text[] staminaTexts;

    [Header("金币")]
    public TMP_Text[] goldTexts;

    private void Awake()
    {
        FindPlayerStats();
    }

    private void OnEnable()
    {
        FindPlayerStats();

        if (playerStats != null)
        {
            playerStats.OnStatsChanged += UpdateUI;
        }
    }

    private void OnDisable()
    {
        if (playerStats != null)
        {
            playerStats.OnStatsChanged -= UpdateUI;
        }
    }

    private void Start()
    {
        UpdateUI();
    }

    private void FindPlayerStats()
    {
        if (playerStats != null) return;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            playerStats = playerObj.GetComponent<PlayerStats>();
        }

        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<PlayerStats>();
        }

        if (playerStats == null)
        {
            Debug.LogWarning("PlayerHUDUI 没有找到 PlayerStats，请确认 Player 身上挂了 PlayerStats 脚本。");
        }
    }

    public void UpdateUI()
    {
        if (playerStats == null)
        {
            FindPlayerStats();

            if (playerStats == null)
            {
                return;
            }
        }

        float hpPercent = playerStats.maxHP > 0 ? playerStats.currentHP / playerStats.maxHP : 0;
        float mpPercent = playerStats.maxMP > 0 ? playerStats.currentMP / playerStats.maxMP : 0;
        float staminaPercent = playerStats.maxStamina > 0 ? playerStats.currentStamina / playerStats.maxStamina : 0;
        float expPercent = playerStats.expToNextLevel > 0 ? (float)playerStats.currentExp / playerStats.expToNextLevel : 0;

        // 姓名
        foreach (TMP_Text text in nameTexts)
        {
            if (text != null)
            {
                text.text = GameData.Username;
            }
        }

        // 等级
        foreach (TMP_Text text in levelTexts)
        {
            if (text != null)
            {
                text.text = "Lv." + playerStats.level;
            }
        }

        // 经验条
        foreach (Slider slider in expSliders)
        {
            if (slider != null)
            {
                slider.value = expPercent;
            }
        }

        // 经验文字
        foreach (TMP_Text text in expTexts)
        {
            if (text != null)
            {
                text.text = $"{playerStats.currentExp}/{playerStats.expToNextLevel}";
            }
        }

        // 血条 Slider
        foreach (Slider slider in hpSliders)
        {
            if (slider != null)
            {
                slider.value = hpPercent;
            }
        }

        // 血量文字
        foreach (TMP_Text text in hpTexts)
        {
            if (text != null)
            {
                text.text = $"{playerStats.currentHP:0}/{playerStats.maxHP:0}";
            }
        }

        // 蓝条 Slider
        foreach (Slider slider in mpSliders)
        {
            if (slider != null)
            {
                slider.value = mpPercent;
            }
        }

        // 蓝量文字
        foreach (TMP_Text text in mpTexts)
        {
            if (text != null)
            {
                text.text = $"{playerStats.currentMP:0}/{playerStats.maxMP:0}";
            }
        }

        // 体力条 Slider
        foreach (Slider slider in staminaSliders)
        {
            if (slider != null)
            {
                slider.value = staminaPercent;
            }
        }

        // 体力文字
        foreach (TMP_Text text in staminaTexts)
        {
            if (text != null)
            {
                text.text = $"{playerStats.currentStamina:0}/{playerStats.maxStamina:0}";
            }
        }

        // 金币
        foreach (TMP_Text text in goldTexts)
        {
            if (text != null)
            {
                text.text = playerStats.gold.ToString();
            }
        }
    }
}