using UnityEngine;
using UnityEngine.InputSystem;
using Animancer;
using System.Collections;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{
    [Header("Animancer 组件")]
    public AnimancerComponent animancer;

    [Header("攻击配置")]
    public AttackComboData[] attackCombos;

    [Header("攻击判定点，一般拖武器挂点或角色前方空物体")]
    public Transform hitPoint;

    [Header("可被攻击的层")]
    public LayerMask enemyLayer;

    [Header("攻击结束后是否直接回到移动循环")]
    public bool resumeToMoveLoop = true;

    public bool IsAttacking { get; private set; }

    private Player playerController;
    private AttackComboData currentCombo;
    private int currentStageIndex = -1;

    private bool nextAttackRequested = false;
    private float currentStageNormalizedTime = 0f;

    private Coroutine attackCoroutine;

    private readonly Collider[] hitResults = new Collider[32];
    private readonly HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();

    private void Start()
    {
        if (animancer == null)
        {
            animancer = GetComponent<AnimancerComponent>();
        }

        if (playerController == null)
        {
            playerController = GetComponent<Player>();
        }
    }

    private void Update()
    {
        // 打开背包、对话、合成台等 UI 时，不允许鼠标点击触发攻击
        if (CursorManager.Instance != null && CursorManager.Instance.IsUICursorMode)
        {
            return;
        }

        if (IsAttacking)
        {
            CheckComboInputDuringAttack();
            return;
        }

        CheckStartAttackInput();
    }

    private void CheckStartAttackInput()
    {
        if (attackCombos == null) return;

        for (int i = 0; i < attackCombos.Length; i++)
        {
            AttackComboData combo = attackCombos[i];

            if (combo == null) continue;

            if (WasInputPressedThisFrame(combo.inputType))
            {
                StartAttack(combo);
                return;
            }
        }
    }

    private void CheckComboInputDuringAttack()
    {
        if (currentCombo == null) return;
        if (currentStageIndex < 0 || currentStageIndex >= currentCombo.stages.Length) return;

        AttackStageData stage = currentCombo.stages[currentStageIndex];

        bool inInputWindow =
            currentStageNormalizedTime >= stage.comboInputStartNormalized &&
            currentStageNormalizedTime <= stage.comboInputEndNormalized;

        if (!inInputWindow) return;

        // 长按攻击键，或者动画途中点按攻击键，都算请求下一段
        if (IsInputPressed(currentCombo.inputType) || WasInputPressedThisFrame(currentCombo.inputType))
        {
            nextAttackRequested = true;
        }
    }

    public void StartAttack(AttackComboData combo)
    {
        if (combo == null) return;
        if (combo.stages == null || combo.stages.Length == 0) return;
        if (IsAttacking) return;

        currentCombo = combo;

        attackCoroutine = StartCoroutine(AttackComboCoroutine());
    }

    private IEnumerator AttackComboCoroutine()
    {
        IsAttacking = true;

        currentStageIndex = 0;

        while (currentCombo != null && currentStageIndex < currentCombo.stages.Length)
        {
            AttackStageData stage = currentCombo.stages[currentStageIndex];

            yield return StartCoroutine(PlayAttackStage(stage));

            bool hasNextStage = currentStageIndex + 1 < currentCombo.stages.Length;

            if (hasNextStage && nextAttackRequested)
            {
                currentStageIndex++;
                continue;
            }

            break;
        }

        IsAttacking = false;

        currentCombo = null;
        currentStageIndex = -1;
        nextAttackRequested = false;
        currentStageNormalizedTime = 0f;

        // 等一帧，让 Player.cs 恢复状态机 Update
        yield return null;

        ResumeStateAfterAttack();

        attackCoroutine = null;
    }

    private IEnumerator PlayAttackStage(AttackStageData stage)
    {
        if (stage == null || stage.animationClip == null)
        {
            yield break;
        }

        nextAttackRequested = false;
        damagedTargets.Clear();

        AnimancerState state = animancer.Play(stage.animationClip, currentCombo.fadeTime);
        state.Time = 0;
        state.Speed = Mathf.Max(0.01f, stage.playSpeed);

        float clipLength = stage.animationClip.length / Mathf.Max(0.01f, stage.playSpeed);

        if (clipLength <= 0f)
        {
            clipLength = 0.8f;
        }

        float timer = 0f;

        while (timer < clipLength)
        {
            timer += Time.deltaTime;

            currentStageNormalizedTime = Mathf.Clamp01(timer / clipLength);

            CheckComboInputDuringAttack();

            CheckDamage(stage);

            yield return null;
        }

        currentStageNormalizedTime = 1f;
    }

    private void CheckDamage(AttackStageData stage)
    {
        if (stage.damage <= 0) return;

        bool inHitWindow =
            currentStageNormalizedTime >= stage.hitStartNormalized &&
            currentStageNormalizedTime <= stage.hitEndNormalized;

        if (!inHitWindow) return;

        Vector3 center;

        if (hitPoint != null)
        {
            center = hitPoint.position;
        }
        else
        {
            center = transform.position + transform.forward * 1f + Vector3.up * 1f;
        }

        int count = Physics.OverlapSphereNonAlloc(
            center,
            stage.hitRadius,
            hitResults,
            enemyLayer,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < count; i++)
        {
            Collider col = hitResults[i];

            if (col == null) continue;

            IDamageable damageable = col.GetComponentInParent<IDamageable>();

            if (damageable == null) continue;

            if (damagedTargets.Contains(damageable)) continue;

            damageable.TakeDamage(stage.damage);
            damagedTargets.Add(damageable);
        }
    }

    private void ResumeStateAfterAttack()
    {
        if (playerController == null) return;
        if (playerController.StateMachine == null) return;

        Vector2 moveInput = GetCurrentMoveInput();

        if (moveInput.sqrMagnitude > 0.01f && playerController.isOnGround.Value)
        {
            if (resumeToMoveLoop)
            {
                playerController.StateMachine.ChangeState(playerController.StateMachine.moveLoopState);
            }
            else
            {
                playerController.StateMachine.ChangeState(playerController.StateMachine.moveStartState);
            }
        }
        else
        {
            playerController.StateMachine.ChangeState(playerController.StateMachine.idleState);
        }
    }

    private Vector2 GetCurrentMoveInput()
    {
        Vector2 move = Vector2.zero;

        InputService inputService = InputService.Instance;

        if (inputService != null &&
            inputService.inputMap != null &&
            inputService.inputMap.Player.Move != null)
        {
            move = inputService.inputMap.Player.Move.ReadValue<Vector2>();
        }

        if (move.sqrMagnitude <= 0.01f && Keyboard.current != null)
        {
            float x = 0f;
            float y = 0f;

            if (Keyboard.current.aKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed) y -= 1f;
            if (Keyboard.current.wKey.isPressed) y += 1f;

            move = new Vector2(x, y);
        }

        return move;
    }

    private bool WasInputPressedThisFrame(AttackInputType inputType)
    {
        switch (inputType)
        {
            case AttackInputType.LeftMouse:
                return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

            case AttackInputType.RightMouse:
                return Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

            case AttackInputType.MiddleMouse:
                return Mouse.current != null && Mouse.current.middleButton.wasPressedThisFrame;

            case AttackInputType.Q:
                return Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;

            case AttackInputType.E:
                return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;

            case AttackInputType.R:
                return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;

            case AttackInputType.F:
                return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;

            case AttackInputType.Alpha1:
                return Keyboard.current != null && Keyboard.current.digit1Key.wasPressedThisFrame;

            case AttackInputType.Alpha2:
                return Keyboard.current != null && Keyboard.current.digit2Key.wasPressedThisFrame;

            case AttackInputType.Alpha3:
                return Keyboard.current != null && Keyboard.current.digit3Key.wasPressedThisFrame;

            case AttackInputType.Alpha4:
                return Keyboard.current != null && Keyboard.current.digit4Key.wasPressedThisFrame;
        }

        return false;
    }

    private bool IsInputPressed(AttackInputType inputType)
    {
        switch (inputType)
        {
            case AttackInputType.LeftMouse:
                return Mouse.current != null && Mouse.current.leftButton.isPressed;

            case AttackInputType.RightMouse:
                return Mouse.current != null && Mouse.current.rightButton.isPressed;

            case AttackInputType.MiddleMouse:
                return Mouse.current != null && Mouse.current.middleButton.isPressed;

            case AttackInputType.Q:
                return Keyboard.current != null && Keyboard.current.qKey.isPressed;

            case AttackInputType.E:
                return Keyboard.current != null && Keyboard.current.eKey.isPressed;

            case AttackInputType.R:
                return Keyboard.current != null && Keyboard.current.rKey.isPressed;

            case AttackInputType.F:
                return Keyboard.current != null && Keyboard.current.fKey.isPressed;

            case AttackInputType.Alpha1:
                return Keyboard.current != null && Keyboard.current.digit1Key.isPressed;

            case AttackInputType.Alpha2:
                return Keyboard.current != null && Keyboard.current.digit2Key.isPressed;

            case AttackInputType.Alpha3:
                return Keyboard.current != null && Keyboard.current.digit3Key.isPressed;

            case AttackInputType.Alpha4:
                return Keyboard.current != null && Keyboard.current.digit4Key.isPressed;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (hitPoint == null) return;

        Gizmos.color = Color.red;

        float radius = 0.8f;

        if (currentCombo != null &&
            currentStageIndex >= 0 &&
            currentStageIndex < currentCombo.stages.Length)
        {
            radius = currentCombo.stages[currentStageIndex].hitRadius;
        }

        Gizmos.DrawWireSphere(hitPoint.position, radius);
    }
}