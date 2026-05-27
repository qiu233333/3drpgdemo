using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    [Header("生命")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    [Header("魔法")]
    public float maxMP = 80f;
    public float currentMP = 80f;

    [Header("体力")]
    public float maxStamina = 100f;
    public float currentStamina = 100f;

    [Header("基础信息")]
    public int level = 1;
    public int gold = 0;

    [Header("经验值")]
    public int currentExp = 0;
    public int expToNextLevel = 10;

    [Header("升级成长")]
    public float hpIncreasePerLevel = 20f;
    public float mpIncreasePerLevel = 15f;

    [Header("升级特效")]
    public ParticleSystem levelUpEffect;
    public GameObject levelUpEffectPrefab;
    public Transform levelUpEffectSpawnPoint;
    public float levelUpEffectDestroyTime = 3f;

    [Header("升级音效")]
    public AudioSource audioSource;
    public AudioClip levelUpSound;

    [Header("升级提示")]
    public MessageTipUI messageTipUI;

    // 数值变化事件，UI 会监听它
    public event Action OnStatsChanged;

    private void Start()
    {
        UpdateExpToNextLevel();
        NotifyStatsChanged();
    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        NotifyStatsChanged();
    }

    public void Heal(float amount)
    {
        currentHP += amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        NotifyStatsChanged();
    }

    public void UseMP(float amount)
    {
        currentMP -= amount;
        currentMP = Mathf.Clamp(currentMP, 0, maxMP);
        NotifyStatsChanged();
    }

    public void RecoverMP(float amount)
    {
        currentMP += amount;
        currentMP = Mathf.Clamp(currentMP, 0, maxMP);
        NotifyStatsChanged();
    }

    public void UseStamina(float amount)
    {
        currentStamina -= amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        NotifyStatsChanged();
    }

    public void RecoverStamina(float amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        NotifyStatsChanged();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        NotifyStatsChanged();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;

        currentExp += amount;

        CheckLevelUp();

        NotifyStatsChanged();
    }

    private void CheckLevelUp()
    {
        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;

            LevelUpByExp();
        }
    }

    private void LevelUpByExp()
    {
        level++;

        maxHP += hpIncreasePerLevel;
        maxMP += mpIncreasePerLevel;

        // 升级后回满血和蓝
        //currentHP = maxHP;
        //currentMP = maxMP;

        UpdateExpToNextLevel();

        PlayLevelUpEffect();
        PlayLevelUpSound();
        ShowLevelUpMessage();

        Debug.Log("升级了！当前等级：" + level);
        Debug.Log("最大血量：" + maxHP + "，最大蓝量：" + maxMP);
    }

    private void UpdateExpToNextLevel()
    {
        expToNextLevel = level * 10;
    }

    public float GetExpProgress()
    {
        if (expToNextLevel <= 0) return 0f;

        return (float)currentExp / expToNextLevel;
    }

    public void LevelUp()
    {
        LevelUpByExp();
        NotifyStatsChanged();
    }

    private void PlayLevelUpEffect()
    {
        // 播放场景里已经存在的粒子特效
        if (levelUpEffect != null)
        {
            levelUpEffect.Play();
        }

        // 生成升级特效 Prefab
        if (levelUpEffectPrefab != null)
        {
            Vector3 spawnPosition = levelUpEffectSpawnPoint != null
                ? levelUpEffectSpawnPoint.position
                : transform.position;

            GameObject effectObj = Instantiate(
                levelUpEffectPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Destroy(effectObj, levelUpEffectDestroyTime);
        }
    }

    private void PlayLevelUpSound()
    {
        if (audioSource != null && levelUpSound != null)
        {
            audioSource.PlayOneShot(levelUpSound);
        }
    }

    private void ShowLevelUpMessage()
    {
        if (messageTipUI != null)
        {
            messageTipUI.ShowMessage("升级了！当前等级：Lv." + level);
        }
    }

    private void NotifyStatsChanged()
    {
        OnStatsChanged?.Invoke();
    }
}