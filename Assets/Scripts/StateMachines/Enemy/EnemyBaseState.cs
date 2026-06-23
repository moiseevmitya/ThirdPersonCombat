using UnityEngine;

public abstract class EnemyBaseState : State
{
    protected EnemyStateMachine stateMachine;

    public EnemyBaseState(EnemyStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    // Перемещение врага с учётом входного движения + внешних сил
    protected void Move(Vector3 motion, float deltaTime)
    {
        stateMachine.Controller.Move((motion + stateMachine.ForceReceiver.Movement) * deltaTime);
    }

    // Перегрузка Move: движение отсутствует, учитываются только внешние силы (гравитация, импульсы)
    protected void Move(float deltaTime)
    {
        Move(Vector3.zero, deltaTime);
    }

    protected void FacePlayer()
    {
        // Если цели нет — выходим
        if(stateMachine.Player == null) return;

        // Вычисляем направление до цели, игнорируя высоту (ось Y)
        Vector3 lookPos = stateMachine.Player.transform.position - stateMachine.transform.position;
        lookPos.y = 0f;
        
        // Поворачиваем персонажа в сторону цели
        stateMachine.transform.rotation = Quaternion.LookRotation(lookPos);
    }
    
    protected bool IsInChaseRange()
    {
        if (stateMachine.Player.IsDead) { return false; }

        Debug.Log(stateMachine.Player.IsDead);
        
        float playerDistanceSqr = (stateMachine.Player.transform.position - stateMachine.transform.position).sqrMagnitude;

        return playerDistanceSqr <= stateMachine.PlayerChaisingRange * stateMachine.PlayerChaisingRange;
    }
}
