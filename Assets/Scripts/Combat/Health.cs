using System;
using UnityEngine;

// Простая система здоровья объекта
// Отвечает за получение урона и хранение текущего здоровья
public class Health : MonoBehaviour
{
    // Максимальное здоровье объекта
    [SerializeField] private int maxHealth = 100;

    public event Action OnDie;
    public event Action OnTakeDamage;

    public bool IsDead
    {
        get
        {
            return health == 0;
        }
    }

    // Текущее здоровье
    private int health;
    private bool isInvulnerable = false;

    void Start()
    {
        health = maxHealth;
    }

    public void SetInvulnerable(bool isInvulnerable)
    {
        this.isInvulnerable = isInvulnerable;
    }

    public void DealDamage(int damage)
    {
        if(health == 0) return;

        if(isInvulnerable) return;

        // Уменьшаем здоровье, не давая уйти ниже 0
        // Mathf.Max гарантирует, что значение не станет отрицательным
        health = Mathf.Max(health - damage, 0);

        OnTakeDamage?.Invoke();

        if(health == 0)
        {
            OnDie?.Invoke();
        }

        Debug.Log(health);
    }
}
