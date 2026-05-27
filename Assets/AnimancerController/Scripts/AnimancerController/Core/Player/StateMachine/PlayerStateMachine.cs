using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
/**************************************************************************
作者: HuHu
邮箱: 3112891874@qq.com
功能: 有限状态机，缓存状态，驱动更新状态类
**************************************************************************/
public class PlayerStateMachine : StateMachineBase
{
    //缓存状态
    public Player player;

    public PlayerIdleState idleState;
    public PlayerMoveStartState moveStartState;
    public PlayerMoveLoopState moveLoopState;
    public PlayerMoveEndState moveEndState;
    public PlayerJumpState jumpState;
    public PlayerClimbState climbState;
    public PlayerLedgeClimbState ledgeClimbState;
    public PlayerMoveToWallState moveWallState;
    public PlayerFallLoopState fallLoopState;
    public PlayerPlatformerUpState platformerUpState;
    public PlayerLandState landState;

    private PlayerAttack playerAttack;

    public PlayerStateMachine(Player player)
    {
        this.player = player;

        playerAttack = player.GetComponent<PlayerAttack>();

        idleState = new PlayerIdleState(this);
        moveStartState = new PlayerMoveStartState(this);
        moveLoopState = new PlayerMoveLoopState(this);
        moveEndState = new PlayerMoveEndState(this);
        jumpState = new PlayerJumpState(this);
        climbState = new PlayerClimbState(this);
        ledgeClimbState = new PlayerLedgeClimbState(this);
        moveWallState = new PlayerMoveToWallState(this);
        fallLoopState = new PlayerFallLoopState(this);
        platformerUpState = new PlayerPlatformerUpState(this);
        landState = new PlayerLandState(this);
    }

    public override void ChangeState(IState targetState)
    {
        // 攻击期间禁止移动、待机、跳跃等状态打断攻击动画
        if (playerAttack != null && playerAttack.IsAttacking)
        {
            if (targetState == idleState ||
                targetState == moveStartState ||
                targetState == moveLoopState ||
                targetState == moveEndState ||
                targetState == jumpState ||
                targetState == landState ||
                targetState == fallLoopState)
            {
                return;
            }
        }

        base.ChangeState(targetState);

        if (player != null && player.ReusableData != null)
        {
            player.ReusableData.currentState.Value = targetState.GetType().Name;
        }
    }
}