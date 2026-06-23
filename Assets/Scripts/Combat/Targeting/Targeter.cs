using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

// Система выбора цели
// Отвечает за поиск, выбор и удержание текущей цели для игрока
public class Targeter : MonoBehaviour
{
    // Группа целей для Cinemachine (камера будет учитывать игрока и выбранную цель)
    [SerializeField] private CinemachineTargetGroup cinemachineTargetGroup;
    private Camera mainCamera; 
    
    // Список всех доступных целей
    private List<Target> targets = new List<Target>();

    // Текущая выбранная цель
    public Target CurrentTarget { get; private set; }

    private void Start()
    {
        // Кэшируем главную камеру для оптимизации
        mainCamera = Camera.main;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, есть ли у объекта, что вошел, компонент Target
        if(!other.TryGetComponent<Target>(out Target target)) return;

        // Добавляем цель в список
        targets.Add(target);

        // Подписываемся на уничтожение цели, чтобы автоматически убрать её из списка
        target.OnDestroyed += RemuveTarget;
    }

    private void OnTriggerExit(Collider other)
    {
        if(!other.TryGetComponent<Target>(out Target target)) return;
        
        // Убираем цель из списка, если она вышла из зоны обнаружения
        RemuveTarget(target);
    }

    // Выбор ближайшей цели к центру экрана
    public bool SelectTarget()
    {
        // Если целей нет — выходим
        if(targets.Count == 0) return false;

        Target closestTarget = null;
        float closestTargetDistance = Mathf.Infinity;

        foreach (Target target in targets)
        {
            // Переводим мировую позицию цели в координаты экрана по xy
            Vector2 viewPos = mainCamera.WorldToViewportPoint(target.transform.position);

            // Игнорируем цели, которые вне экрана
            if(!target.GetComponentInChildren<Renderer>().isVisible) continue;

            // Считаем расстояние цели до центра экрана
            Vector2 toCenter = viewPos - new Vector2(0.5f, 0.5f);

            // Ищем цель, ближайшую к центру экрана
            if(toCenter.sqrMagnitude < closestTargetDistance)
            {
                closestTarget = target;
                closestTargetDistance = toCenter.sqrMagnitude;
            }
        }

        // Если подходящей цели нет — выходим
        if(closestTarget == null) return false;

        // Назначаем текущую цель
        CurrentTarget = closestTarget;

        // Добавляем цель в Cinemachine Target Group для камеры
        cinemachineTargetGroup.AddMember(CurrentTarget.transform, 0.25f, 2f);

        return true;
    }

    // Отмена выбора цели
    public void Cancel()
    {
        if(CurrentTarget == null) return;

        // Убираем цель из группы камеры
        cinemachineTargetGroup.RemoveMember(CurrentTarget.transform);
        CurrentTarget = null;
    }

    // Удаление цели из системы (при выходе из зоны или уничтожении)
    private void RemuveTarget(Target target)
    {
        // Если удаляемая цель была текущей — сбрасываем её
        if(CurrentTarget == target)
        {
            cinemachineTargetGroup.RemoveMember(CurrentTarget.transform);
            CurrentTarget = null;
        }

        // Отписываемся от события уничтожения
        target.OnDestroyed -= RemuveTarget;

        // Убираем из списка доступных целей
        targets.Remove(target);
    }

}
