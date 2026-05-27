using UnityEngine;
using System;

[CreateAssetMenu(fileName = "NewAttackCombo", menuName = "RPG/Attack Combo")]
public class AttackComboData : ScriptableObject
{
    [Header("攻击名称")]
    public string attackName = "普通攻击";

    [Header("触发按键")]
    public AttackInputType inputType = AttackInputType.LeftMouse;

    [Header("动画过渡时间")]
    public float fadeTime = 0.1f;

    [Header("攻击段数")]
    public AttackStageData[] stages;
}

[Serializable]
public class AttackStageData
{
    [Header("段名")]
    public string stageName = "攻击段";

    [Header("本段攻击动画")]
    public AnimationClip animationClip;

    [Header("动画播放速度")]
    public float playSpeed = 1f;

    [Header("伤害")]
    public int damage = 10;

    [Header("伤害判定时间，按动画百分比")]
    [Range(0f, 1f)] public float hitStartNormalized = 0.25f;
    [Range(0f, 1f)] public float hitEndNormalized = 0.55f;

    [Header("攻击判定范围")]
    public float hitRadius = 0.8f;

    [Header("允许输入下一段的时间，按动画百分比")]
    [Range(0f, 1f)] public float comboInputStartNormalized = 0.1f;
    [Range(0f, 1f)] public float comboInputEndNormalized = 0.95f;
}