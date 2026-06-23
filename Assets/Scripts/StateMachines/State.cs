// Базовый абстрактный класс для всех состояний персонажей
using UnityEngine;

public abstract class State
{
    // Вызывается один раз при входе в состояние
    public abstract void Enter();

    // Основная логика состояния, вызывается каждый кадр
    // deltaTime — время между кадрами
    public abstract void Tick(float deltaTime);

    // Вызывается один раз при выходе из состояния
    public abstract void Exit();

    // Получение нормализованного времени анимации атаки
    protected float GetNormalizedTime(Animator animator, string tag)
    {
        AnimatorStateInfo currentInfo = animator.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo(0);

        // Если находимся в состоянии перехода анимации и следующая анимация это атака — берём время следующей анимации
        if(animator.IsInTransition(0) && nextInfo.IsTag(tag))
        {
            return nextInfo.normalizedTime;
        }
        // Если не находимся в состоянии перехода анимации берем время текущей анимации
        else if(!animator.IsInTransition(0) && currentInfo.IsTag(tag))
        {
            return currentInfo.normalizedTime;
        }
        else
        {
            return 0f;
        }
    }
}
