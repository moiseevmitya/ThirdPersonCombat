using System;
using UnityEngine;

// Класс для системы наведения на цель
public class Target : MonoBehaviour
{
    // Событие вызывается при уничтожении объекта
    // Передаёт ссылку на сам Target, чтобы внешние системы могли его убрать из списков
    public event Action<Target> OnDestroyed;
    
    private void OnDestroy()
    {
        // Уведомляем подписчиков, что объект уничтожен
        OnDestroyed?.Invoke(this);
    }
}
