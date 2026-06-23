using UnityEngine;
using UnityEngine.Animations;

// Состояние свободного передвижения игрока
// Используется, когда игрок не зафиксирован на цели и свободно двигается по миру
public class PlayerFreeLookState : PlayerBaseState
{
    // Хеши анимационных параметров для быстрого доступа
    private readonly int FreeLookBlendTreeHash = Animator.StringToHash("FreeLookBlendTree");
    private readonly int FreeLookSpeedHash = Animator.StringToHash("FreeLookSpeed");

    private bool shouldFade;

    // Время сглаживания смены анимации
    private const float CrossFadeDuration = 0.1f;

    private const float AnimatorDampTime = 0.1f;

    public PlayerFreeLookState(PlayerStateMachine stateMachine, bool shouldFade = true) : base(stateMachine)
    {
        this.shouldFade = shouldFade;
    }

    public override void Enter()
    {
        // Подписка на событие переключения цели
        stateMachine.InputReader.TargetEvent += OnTarget;
        stateMachine.InputReader.JumpEvent += OnJump;

        stateMachine.Animator.SetFloat(FreeLookSpeedHash, 0f);

        // Запуск blend tree свободного движения
        if(shouldFade)
        {
        stateMachine.Animator.CrossFadeInFixedTime(FreeLookBlendTreeHash, CrossFadeDuration);
        }
        else
        {
            stateMachine.Animator.Play(FreeLookBlendTreeHash);
        }
    }


    public override void Tick(float deltaTime)
    {
        // Если игрок нажал атаку — переходим в состояние атаки
        if(stateMachine.InputReader.IsAttacking)
        {
            stateMachine.SwitchState(new PlayerAttackingState(stateMachine, 0));
            return;
        }
        
        // Вычисляем направление движения относительно камеры
        Vector3 movement = CalculateMovement();

        // Двигаем персонажа с учётом скорости свободного перемещения
        Move(movement * stateMachine.FreeLookMovementSpeed, deltaTime);     

        // Если игрок не двигается — плавно замедляем анимацию движения
        if(stateMachine.InputReader.movementValue == Vector2.zero)
        {
            stateMachine.Animator.SetFloat(FreeLookSpeedHash, 0f, AnimatorDampTime, deltaTime);
            return;
        }

        // Если игрок двигается — плавно включаем анимацию движения
        stateMachine.Animator.SetFloat(FreeLookSpeedHash, 1f, AnimatorDampTime, deltaTime);

        // Поворачиваем персонажа по направлению движения
        FaceMovementDirection(movement, deltaTime);
    }

    public override void Exit()
    {
        // Отписка от события при выходе из состояния
        stateMachine.InputReader.TargetEvent -= OnTarget;
        stateMachine.InputReader.JumpEvent -= OnJump;
    }

    // Вычисляем направление движения относительно камеры
    private Vector3 CalculateMovement()
    {
        Vector3 cameraForward = stateMachine.MainCameraTransform.forward;
        Vector3 cameraRight = stateMachine.MainCameraTransform.right;

        // Игнорируем наклон камеры по Y, чтобы движение было по земле
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();
        float inputX = stateMachine.InputReader.movementValue.x;
        float inputY = stateMachine.InputReader.movementValue.y;
        return cameraForward * inputY + cameraRight * inputX;
    }

    // Плавный поворот персонажа в сторону движения
    private void FaceMovementDirection(Vector3 movement, float deltaTime)
    {
        stateMachine.transform.rotation = Quaternion.Lerp(
            stateMachine.transform.rotation,
            Quaternion.LookRotation(movement),
            stateMachine.RotationDamping * deltaTime);
    }

    // Попытка захвата цели
    private void OnTarget()
    {
        // Если подходящая цель не найдена — ничего не делаем
        if(!stateMachine.Targeter.SelectTarget()) return;
        
        // Переход в состояние захвата цели
        stateMachine.SwitchState(new PlayerTargetingState(stateMachine));
        
    }

    private void OnJump()
    {
        stateMachine.SwitchState(new PlayerJumpingState(stateMachine));
    }

}
