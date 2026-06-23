using System;
using UnityEngine;
using UnityEngine.AI;

// Класс отвечает за внешние силы (гравитация, падение, импульсы и отталкивания)
public class ForceReceiver : MonoBehaviour
{
    [SerializeField] private CharacterController controller;

    [SerializeField] private NavMeshAgent navMeshAgent;

    // время затухания силы, чем меньше значение, тем быстрее затухание
    [SerializeField] private float drag = 0.3f;

    // вспомогательная скорость для SmoothDamp
    private Vector3 dampingVelocity;

    // Текущая внешняя сила
    private Vector3 impact;

    // Вертикальная скорость (гравитация/падение)
    private float verticalVelocity;

    // Итоговое движение: горизонтальная внешняя сила + вертикальное движаение
    public Vector3 Movement => impact + Vector3.up * verticalVelocity;



    private void Update()
    {
        if(verticalVelocity < 0f && controller.isGrounded)
        {
            // удерживаем стандартную гравитацию когда стоит на земле
            verticalVelocity = Physics.gravity.y * Time.deltaTime;
        }
        else
        {
            // усиливаем силу гравитации со временем (при падении)
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
        }

        // Плавное уменьшение приложенной силы со временем
        impact = Vector3.SmoothDamp(impact, Vector3.zero, ref dampingVelocity, drag);

        if(navMeshAgent != null)
        {
            if(impact.sqrMagnitude < 0.2f * 0.2f)
            {
                impact = Vector3.zero;
                navMeshAgent.enabled = true;
            } 
        }
    }

    // добавляем внешнюю силу (из PlayerAttackingState)
    public void AddForce(Vector3 force)
    {
        impact += force;
        if(navMeshAgent != null)
        {
            navMeshAgent.enabled = false;
        }
    }

    public void Jump(float jumpForce)
    {
        verticalVelocity += jumpForce;
    }

    public void Reset()
    {
        impact = Vector3.zero;
        verticalVelocity = 0f;
    }
}
