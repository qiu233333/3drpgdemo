using Animancer;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementState : StateBase
{
    protected PlayerStateMachine playerStateMachine;
    protected PlayerSO playerSO;

    // 攻击组件，用来判断当前是否正在攻击
    private PlayerAttack playerAttack;

    // 属性变量
    public PlayerMovementState(PlayerStateMachine stateMachine) : base(stateMachine.player)
    {
        playerStateMachine = stateMachine;
        playerSO = player.playerSO;

        // 获取 Player 身上的 PlayerAttack 脚本
        playerAttack = player.GetComponent<PlayerAttack>();
    }

    protected bool IsPlayerAttacking()
    {
        // 防止一开始没获取到，后面再尝试获取一次
        if (playerAttack == null && player != null)
        {
            playerAttack = player.GetComponent<PlayerAttack>();
        }

        return playerAttack != null && playerAttack.IsAttacking;
    }

    public override void OnEnter()
    {
        AddEventListening();
    }

    protected override void AddEventListening() // 注册的顺序也决定了优先级
    {
        inputServer.inputMap.Player.Lock.started += OnLock;
    }

    protected override void RemoveEventListening()
    {
        inputServer.inputMap.Player.Lock.started -= OnLock;
    }

    public override void OnExit()
    {
        RemoveEventListening();
    }

    public override void OnUpdate()
    {
        // 攻击期间不执行移动状态逻辑，防止移动打断攻击动画
        if (IsPlayerAttacking())
        {
            return;
        }

        // 处理索敌
        if (reusableData.lockValueParameter.TargetValue == 1)
        {
            UpdateLockRotation(5, null);

            // 更新参数
            UpdateLockValue();
        }

        // 处理打断委托
        reusableData.inputInterruptionCB?.Invoke();
    }

    private void UpdateLockValue()
    {
        reusableData.lock_X_ValueParameter.TargetValue =
            inputServer.Move.x * reusableData.speedValueParameter.TargetValue;

        reusableData.lock_Y_ValueParameter.TargetValue =
            inputServer.Move.y * reusableData.speedValueParameter.TargetValue;
    }

    public override void OnAnimationEnd()
    {

    }

    public override void OnAnimationUpdate()
    {

    }

    private void OnLock(InputAction.CallbackContext context)
    {
        reusableData.lockValueParameter.TargetValue =
            reusableData.lockValueParameter.TargetValue == 0 ? 1 : 0;

        if (reusableData.lockValueParameter.TargetValue == 1)
        {
            reusableData.lockTarget.Value = cam;
        }
        else
        {
            reusableData.lockTarget.Value = null;
        }
    }

    protected void OnCrouch(InputAction.CallbackContext context)
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        reusableData.standValueParameter.TargetValue =
            reusableData.standValueParameter.TargetValue == 0 ? 1 : 0;
    }

    protected float UpdateSpeed()
    {
        return reusableData.speedValueParameter.TargetValue = inputServer.Shift ? 2 : 1;
    }

    protected float UpdateRotation(
        bool isUpdateRotationParameter = true,
        float rotationSmoothTime = 0.7f,
        bool isRotationCompensation = true,
        float rotationSize = 10f)
    {
        float angle = GetTargetAngle();

        if (isUpdateRotationParameter)
        {
            reusableData.rotationValueParameter.SmoothTime = rotationSmoothTime;
            reusableData.rotationValueParameter.TargetValue = angle * Mathf.Deg2Rad;
        }

        if (inputServer.Move != Vector2.zero)
        {
            if (isRotationCompensation)
            {
                player.transform.rotation = Quaternion.Slerp(
                    player.transform.rotation,
                    Quaternion.LookRotation(reusableData.targetDir),
                    Time.deltaTime * rotationSize
                );
            }

            return angle;
        }

        return 0;
    }

    protected void UpdateLockRotation(float rotationSize, Transform lockTarget = null)
    {
        if (lockTarget == null)
        {
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up)),
                Time.deltaTime * rotationSize
            );
        }
        else
        {
            Vector3 dir = (lockTarget.position - player.transform.position).normalized;

            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, Vector3.up)),
                Time.deltaTime * rotationSize
            );
        }
    }

    protected void UpdateLockRotation(float rotationSize, Vector3 normal = default)
    {
        if (normal == default)
        {
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up)),
                Time.deltaTime * rotationSize
            );
        }
        else
        {
            player.transform.rotation = Quaternion.Slerp(
                player.transform.rotation,
                Quaternion.LookRotation(Vector3.ProjectOnPlane(normal, Vector3.up)),
                Time.deltaTime * rotationSize
            );
        }
    }

    protected float GetTargetAngle()
    {
        reusableData.targetDir = GetTargetDir();
        reusableData.targetAngle.Value = ToolFunction.GetDeltaAngle(player.transform, reusableData.targetDir);

        return reusableData.targetAngle.Value;
    }

    protected Vector3 GetTargetDir()
    {
        return Quaternion.Euler(0, cam.eulerAngles.y, 0)
               * new Vector3(inputServer.Move.x, 0, inputServer.Move.y);
    }

    /// <summary>
    /// 检测是否有输入打断（事件打断）
    /// </summary>
    protected virtual void OnInputInterruption()
    {
        Debug.Log("添加打断检测");

        reusableData.inputInterruptionCB = () =>
        {
            // 攻击期间禁止移动输入打断
            if (IsPlayerAttacking())
            {
                return;
            }

            if (inputServer.Move != Vector2.zero)
            {
                if (player.isOnGround.Value)
                {
                    playerStateMachine.ChangeState(playerStateMachine.moveStartState);
                    reusableData.inputInterruptionCB = null;
                }
            }
        };
    }

    protected void OnJumpStart(InputAction.CallbackContext context)
    {
        // 攻击期间禁止跳跃打断
        if (IsPlayerAttacking())
        {
            return;
        }

        reusableLogic.OnJump();
    }

    protected void OnEnterFall()
    {
        // 攻击期间不进入下落状态，避免打断攻击
        if (IsPlayerAttacking())
        {
            return;
        }

        playerStateMachine.ChangeState(playerStateMachine.fallLoopState);
    }

    protected void OnMoveStart(InputAction.CallbackContext context)
    {
        // 攻击期间禁止移动输入切换到移动状态
        if (IsPlayerAttacking())
        {
            return;
        }

        Vector3 dir = GetTargetDir();

        if (Physics.Raycast(
            player.transform.position,
            player.transform.forward,
            out var hitInfo,
            0.7f,
            player.whatIsGround))
        {
            if (Mathf.Abs(ToolFunction.GetDeltaAngle(dir, -hitInfo.normal)) < 30)
            {
                return;
            }
        }

        playerStateMachine.ChangeState(playerStateMachine.moveStartState);
    }

    protected void OnCheckFall(bool isGround)
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        if (!isGround)
        {
            timerServer.AddTimer(50, OnLandToFall);
        }
    }

    protected void OnFallToLand(bool onGround)
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        if (onGround)
        {
            playerStateMachine.ChangeState(playerStateMachine.landState);
        }
    }

    protected void OnLandToFall()
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        if (!player.isOnGround.Value)
        {
            OnEnterFall();
        }
        else
        {
            OnStateDefaultEnd();
        }
    }

    protected void InAirMove()
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        if (player.isOnGround.Value)
        {
            return;
        }

        reusableData.horizontalSpeed = Mathf.Lerp(
            reusableData.horizontalSpeed,
            inputServer.Move != Vector2.zero ? 2 : 0,
            1 - Mathf.Exp(-8 * Time.deltaTime)
        );

        if (reusableData.lockValueParameter.TargetValue == 1) // 索敌
        {
            // 控制水平移动
            player.AddHorizontalVelocityInAir(
                GetTargetDir() * reusableData.horizontalSpeed * reusableData.currentMidInAirMultiplier
                + reusableData.currentInertialVelocity / Time.deltaTime
            );
        }
        else
        {
            // 控制水平移动
            player.AddHorizontalVelocityInAir(
                player.transform.forward * reusableData.horizontalSpeed * reusableData.currentMidInAirMultiplier
                + reusableData.currentInertialVelocity / Time.deltaTime
            );
        }
    }

    /// <summary>
    /// 在地面时刷新
    /// </summary>
    public void UpdateCashVelocity(Vector3 horizontalSpeed)
    {
        reusableData.cashIndex = (reusableData.cashIndex + 1) % PlayerReusableData.cashSize;
        reusableData.cashVelocity[reusableData.cashIndex] = horizontalSpeed;
    }

    /// <summary>
    /// 离开地面时获取
    /// </summary>
    public Vector3 GetInertialVelocity()
    {
        Vector3 inertialVelocity = Vector3.zero;

        for (int i = 0; i < reusableData.cashVelocity.Length; i++)
        {
            inertialVelocity += reusableData.cashVelocity[i];
        }

        return inertialVelocity / reusableData.cashVelocity.Length;
    }

    /// <summary>
    /// 默认播放 Idle
    /// </summary>
    protected void OnStateDefaultEnd()
    {
        if (IsPlayerAttacking())
        {
            return;
        }

        playerStateMachine.ChangeState(playerStateMachine.idleState);
    }
}