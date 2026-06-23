using UnityEngine;

// Состояние игрока в режиме захвата цели
// Игрок движется относительно цели и всегда повёрнут в её сторону
public class PlayerTargetingState : PlayerBaseState
{
    
    // Хеши анимаций и параметров для Animator
    private readonly int TargetingBlendTreeHash = Animator.StringToHash("TargetingBlendTree");
    private readonly int TargetingForwardHash = Animator.StringToHash("TargetingForward");
    private readonly int TargetingRightHash = Animator.StringToHash("TargetingRight");

    // Время сглаживания смены анимации
    private const float CrossFadeDuration = 0.1f;

    
    public PlayerTargetingState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        // Подписка на событие отмены захвата цели
        stateMachine.InputReader.TargetEvent += OnTarget;
        stateMachine.InputReader.DodgeEvent += OnDodge;
        stateMachine.InputReader.JumpEvent += OnJump;

        // Запуск анимационного blend tree для режима захвата цели
        stateMachine.Animator.CrossFadeInFixedTime(TargetingBlendTreeHash, CrossFadeDuration);
    }

    public override void Tick(float deltaTime)
    {
        // Если игрок атакует — переходим в состояние атаки
        if(stateMachine.InputReader.IsAttacking)
        {
            stateMachine.SwitchState(new PlayerAttackingState(stateMachine, 0));
            return;
        }

        // Если игрок блокирует — переходим в состояние блока
        if(stateMachine.InputReader.IsBlocking)
        {
            stateMachine.SwitchState(new PlayerBlockingState(stateMachine));
            return;
        }

        // Если цель потеряна (уничтожена или вышла из зоны) — возвращаемся в состояние свободного передвижения
        if(stateMachine.Targeter.CurrentTarget == null)
        {
            stateMachine.SwitchState(new PlayerFreeLookState(stateMachine));
            return;
        }

        // Вычисляем движение относительно позиции игрока
        Vector3 movement = CalculateMovement();

        // Двигаем персонажа с учётом скорости режима захвата цели
        Move(movement * stateMachine.TargetingMovementSpeed, deltaTime);

        // Обновляем параметры анимации движения
        UpdateAnimator(deltaTime);

        // Поворачиваем игрока в сторону текущей цели
        FaceTarget();
    }
    public override void Exit()
    {
        // Отписка от события отмены при выходе из состояния
        stateMachine.InputReader.TargetEvent -= OnTarget;
        stateMachine.InputReader.DodgeEvent -= OnDodge;
        stateMachine.InputReader.JumpEvent -= OnJump;

        float x = Camera.main.transform.eulerAngles.x;
        float y = Camera.main.transform.eulerAngles.y;

        if (x > 180f) x -= 360f;
        if (y > 180f) y -= 360f;

        stateMachine.CinemachineOrbitalFollow.HorizontalAxis.Value = y;
        stateMachine.CinemachineOrbitalFollow.VerticalAxis.Value = x;
    }

    // Отмена захвата цели
    private void OnTarget()
    {
        // Снимаем текущую цель
        stateMachine.Targeter.Cancel();

        // Возвращаемся в состояние свободного движения
        stateMachine.SwitchState(new PlayerFreeLookState(stateMachine));
    }

    private void OnDodge()
    {
        if(stateMachine.InputReader.movementValue == Vector2.zero) return;
        
        stateMachine.SwitchState(new PlayerDodgingState(stateMachine, stateMachine.InputReader.movementValue));
    }

    private void OnJump()
    {
        stateMachine.SwitchState(new PlayerJumpingState(stateMachine));
    }

    // Вычисление направления движения относительно ориентации игрока
    private Vector3 CalculateMovement()
    {
        Vector3 movement = new Vector3();

        movement += stateMachine.transform.right * stateMachine.InputReader.movementValue.x;
        movement += stateMachine.transform.forward * stateMachine.InputReader.movementValue.y;

        return movement;
    }

    // Обновление параметров Animator для blend tree захвата цели
    private void UpdateAnimator(float deltaTime)
    {
        // Вертикальное движение (вперёд/назад)
        if(stateMachine.InputReader.movementValue.y == 0)
        {
            stateMachine.Animator.SetFloat(TargetingForwardHash, 0f, CrossFadeDuration, deltaTime);
        } else
        {
            float value = stateMachine.InputReader.movementValue.y > 0 ? 1f : -1f;
            stateMachine.Animator.SetFloat(TargetingForwardHash, value, CrossFadeDuration, deltaTime);
        }

        // Горизонтальное движение (влево/вправо)
        if(stateMachine.InputReader.movementValue.x == 0)
        {
            stateMachine.Animator.SetFloat(TargetingRightHash, 0f, CrossFadeDuration, deltaTime);
        } else
        {
            float value = stateMachine.InputReader.movementValue.x > 0 ? 1f : -1f;
            stateMachine.Animator.SetFloat(TargetingRightHash, value, CrossFadeDuration, deltaTime);
        }
    }

}
