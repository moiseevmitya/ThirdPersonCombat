using System;
using UnityEngine;

// Состояние атаки игрока
// Отвечает за проигрывание анимации атаки, применение силы (импульса) во время атаки и цепочку комбо
public class PlayerAttackingState : PlayerBaseState
{
    // Время предыдущего кадра анимации
    private float previousFrameTime;

    // Флаг: была ли уже применен импульс
    private bool alreadyAppliedForce;
    
    // Текущая атака
    private Attack attack;
    public PlayerAttackingState(PlayerStateMachine stateMachine, int attackIndex) : base(stateMachine)
    {
        // Выбираем конкретную атаку по индексу комбо
        attack = stateMachine.Attacks[attackIndex];
    }

    public override void Enter()
    {
        // Запуск анимации атаки с заданным переходом
        stateMachine.Animator.CrossFadeInFixedTime(attack.AnimationName, attack.TransitionDirection);

        // Уставнавливаем урон от текущей атаки
        stateMachine.WeaponDamage.SetAttack(attack.Damage, attack.Knockback);
    }

    public override void Tick(float deltaTime)
    {
        
        float normalizedTime = GetNormalizedTime(stateMachine.Animator, "Attack");

        // Выполняем пока анимация идёт вперёд и не завершена
        if(normalizedTime >= previousFrameTime && normalizedTime < 1f)
        {
            // В момент "ударной фазы" применяем импульс
            if(normalizedTime >= attack.ForceTime)
            {
                TryApplyForce();
            }

            // Проверяем ввод игрока для комбо-атаки
            if(stateMachine.InputReader.IsAttacking)
            {
                TryComboAttack(normalizedTime);
            }
        }
        else
        {
            // Атака завершена — возвращаемся в другое состояние
            if(stateMachine.Targeter.CurrentTarget != null)
            {
                stateMachine.SwitchState(new PlayerTargetingState(stateMachine));
            }
            else
            {
                stateMachine.SwitchState(new PlayerFreeLookState(stateMachine));
            }
        }

        // Сохраняем время текущего кадра анимации
        previousFrameTime = normalizedTime;
        
        // Двигаем персонажа (импульс + гравитация)
        Move(deltaTime);

        // Поворачиваем в сторону выбранной цели (если она есть)
        FaceTarget();
    }


    public override void Exit()
    {
        
    }

    // Проверяем можем ли продолжить комбо атаку
    private void TryComboAttack(float normalizedTime)
    {
        // Если комбо отсутствует — выходим
        if(attack.ComboStateIndex == -1) return;

        // Слишком рано для комбо — ждём нужный тайминг
        if(normalizedTime < attack.ComboAttackTime) return;

        // Переход на следующую атаку в цепочке
        stateMachine.SwitchState(new PlayerAttackingState(stateMachine, attack.ComboStateIndex));
    }

    // Применение физической силы удара (импульса)
    private void TryApplyForce()
    {
        if(alreadyAppliedForce) return;

        // Добавляем импульс вперёд по направлению персонажа
        stateMachine.ForceReceiver.AddForce(stateMachine.transform.forward * attack.Force);

        alreadyAppliedForce = true;
    }

    




}
