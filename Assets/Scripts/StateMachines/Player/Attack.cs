using System;
using UnityEngine;

// Данные одной атаки
// Описывает параметры анимации, тайминги комбо и физическую силу удара (импульс)
[Serializable]
public class Attack
{
    // Название анимации в Animator
    [field: SerializeField] public string AnimationName { get; private set; }

    // Длительность/параметр перехода между анимациями
    [field: SerializeField] public float TransitionDirection { get; private set; }

    // Время в анимации, когда можно начать следующее комбо-движение
    [field: SerializeField] public float ComboAttackTime { get; private set; }

    // Время в анимации, когда применяется физическая сила удара (импульс)
    [field: SerializeField] public float ForceTime { get; private set; }

    // Сила импульса, прикладываемая при ударе
    [field: SerializeField] public float Force { get; private set; }

    // Сила толчка, при попадании по игроку
    [field: SerializeField] public float Knockback { get; private set; }

    // Индекс следующей атаки в цепочке комбо (-1 = комбо отсутствует)
    [field: SerializeField] public int ComboStateIndex { get; private set; } = -1;

    // Урон текущей атаки
    [field: SerializeField] public int Damage { get; private set; }
}
