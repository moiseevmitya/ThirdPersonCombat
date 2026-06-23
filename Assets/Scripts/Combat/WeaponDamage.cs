using System.Collections.Generic;
using UnityEngine;

// Система нанесения урона при столкновении оружия с объектами
// Работает через trigger и предотвращает повторное попадание по одной и той же цели за один удар
public class WeaponDamage : MonoBehaviour
{
    // Ссылка на коллайдер игрока
    [SerializeField] private Collider myCollider;

    private int damage;
    private float knockback;

    // Список объектов, по которым уже был нанесён урон в текущем включении оружия
    private List<Collider> alreadyCollidedWith = new List<Collider>();

    // Очищаем список при включении
    void OnEnable()
    {
        alreadyCollidedWith.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Игнорируем коллайдер игрока
        if(other == myCollider) return;

        // Если этот объект уже был задет в текущей атаке — игнорируем
        if(alreadyCollidedWith.Contains(other)) return;

        // Добавляем коллайдер в список
        alreadyCollidedWith.Add(other);
        
        // Если у объекта есть компонент Health — наносим урон
        if(other.TryGetComponent<Health>(out Health health))
        {
            health.DealDamage(damage);
        }

        if(other.TryGetComponent<ForceReceiver>(out ForceReceiver forceReceiver))
        {
            Vector3 direction = (other.transform.position - myCollider.transform.position).normalized;
            forceReceiver.AddForce(direction * knockback);
        }
    }

    // Устанавливаем урон от текущей атаки
    public void SetAttack(int damage, float knockback)
    {
        this.damage = damage;
        this.knockback = knockback;
    }
}
