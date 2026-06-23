using UnityEngine;

// Базовый класс для всех State Machine
public abstract class StateMachine : MonoBehaviour
{
    // Текущее активное состояние
    private State currentState;
    
    private void Update()
    {
        // Каждый кадр вызываем Tick текущего состояния и передаем deltaTime
        currentState?.Tick(Time.deltaTime);
    }

    // Переключение состояний
    public void SwitchState(State newState)
    {
        // Выход из текущего состояния если оно есть
        currentState?.Exit();

        // Сохранение нового состояния
        currentState = newState;

        // Вход в новое состояние
        currentState?.Enter();
    }
}
