using UnityEngine;

// Базовое состояние игрока.
// Содержит общую логику, которую используют все состояния игрока
public abstract class PlayerBaseState : State
{
    // Ссылка на state machine игрока
    protected PlayerStateMachine stateMachine;

    // Устанавливаем текущий state machine
    public PlayerBaseState(PlayerStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    // Перемещение персонажа с учётом входного движения + внешних сил
    protected void Move(Vector3 motion, float deltaTime)
    {
        stateMachine.Controller.Move((motion + stateMachine.ForceReceiver.Movement) * deltaTime);
    }

    // Перегрузка Move: движение отсутствует, учитываются только внешние силы (гравитация, импульсы)
    protected void Move(float deltaTime)
    {
        Move(Vector3.zero, deltaTime);
    }

    // Поворот персонажа в сторону текущей цели
    protected void FaceTarget()
    {
        // Если цели нет — выходим
        if(stateMachine.Targeter.CurrentTarget == null) return;

        // Вычисляем направление до цели, игнорируя высоту (ось Y)
        Vector3 lookPos = stateMachine.Targeter.CurrentTarget.transform.position - stateMachine.transform.position;
        lookPos.y = 0f;
        
        // Поворачиваем персонажа в сторону цели
        stateMachine.transform.rotation = Quaternion.LookRotation(lookPos);
    }

    protected void ReturnToLocomotion()
    {
        if(stateMachine.Targeter.CurrentTarget != null)
        {
            stateMachine.SwitchState(new PlayerTargetingState(stateMachine));
        }
        else
        {
            stateMachine.SwitchState(new PlayerFreeLookState(stateMachine));
        }
    }

}
