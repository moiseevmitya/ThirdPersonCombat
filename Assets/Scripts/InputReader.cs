using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Класс для чтения ввода игрока через New Input System
public class InputReader : MonoBehaviour, Controls.IPlayerActions
{
    // События действий игрока
    public event Action JumpEvent;
    public event Action DodgeEvent;
    public event Action TargetEvent;

    // Флаг: нажата ли кнопка атаки в данный момент
    public bool IsAttacking { get; private set; }

    // Флаг: нажата ли кнопка блока в данный момент
    public bool IsBlocking { get; private set; }

    // Текущее значение движения (WASD)
    public Vector2 movementValue { get; private set; }
    
    private Controls controls;
    
    private void Start()
    {
        // Инициализация сгенерированного класса Input Action
        controls = new Controls();

        // Регистрируем этот класс как обработчик input callbacks
        controls.Player.SetCallbacks(this);

        // Включаем ввод для Player action map
        controls.Player.Enable();
    }
    private void OnDestroy()
    {
        // Отключаем ввод при уничтожении объекта
        controls.Player.Disable();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        JumpEvent?.Invoke();
    }

    public void OnDodge(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        DodgeEvent?.Invoke();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Постоянно читаем значение движения Vector2
        movementValue = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        
    }

    public void OnTarget(InputAction.CallbackContext context)
    {
        if(!context.performed) return;
        TargetEvent?.Invoke();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        // Attack удерживается — отслеживаем состояние кнопки
        if(context.performed)
        {
            IsAttacking = true;
        }
        else if(context.canceled)
        {
            IsAttacking = false;
        }
    }

    public void OnBlock(InputAction.CallbackContext context)
    {
        // Attack удерживается — отслеживаем состояние кнопки
        if(context.performed)
        {
            IsBlocking = true;
        }
        else if(context.canceled)
        {
            IsBlocking = false;
        }
    }
}
