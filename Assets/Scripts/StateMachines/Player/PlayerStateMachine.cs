using Unity.Cinemachine;
using UnityEngine;


// Конкретная State Machine игрока.
// Хранит все зависимости персонажа и запускает стартовое состояние
public class PlayerStateMachine : StateMachine
{
    // Массив атак (используется в боевой системе комбо/ударов)
    [field: SerializeField] public Attack[] Attacks { get; private set; }

    // Чтение ввода игрока
    [field: SerializeField] public InputReader InputReader { get; private set; }

    // Контроллер персонажа
    [field: SerializeField] public CharacterController Controller { get; private set; }

    // Animator персонажа
    [field: SerializeField] public Animator Animator { get; private set; }

    // Система захвата целей
    [field: SerializeField] public Targeter Targeter { get; private set; }

    [field: SerializeField] public CinemachineOrbitalFollow CinemachineOrbitalFollow { get; private set; }

    [field: SerializeField] public Ragdoll Ragdoll { get; private set; }

    [field: SerializeField] public LedgeDetector LedgeDetector { get; private set; }

    // Обработчик внешних сил
    [field: SerializeField] public ForceReceiver ForceReceiver { get; private set; }

    // Система нанесения урона
    [field: SerializeField] public WeaponDamage WeaponDamage { get; private set; }

    [field: SerializeField] public Health Health { get; private set; }

    // Скорость движения в свободном режиме
    [field: SerializeField] public float FreeLookMovementSpeed { get; private set; }

    // Скорость движения в режиме захвата цели
    [field: SerializeField] public float TargetingMovementSpeed { get; private set; }

    // Плавность поворота персонажа
    [field: SerializeField] public float RotationDamping { get; private set; }

    [field: SerializeField] public float DodgeDuration { get; private set; }

    [field: SerializeField] public float DodgeLength { get; private set; }

    [field: SerializeField] public float JumpForce { get; private set; }


    // Ссылка на трансформ камеры
    public Transform MainCameraTransform { get; private set; }
    public float PreviousDodgeTime { get; private set; } = Mathf.NegativeInfinity;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Кэшируем камеру для вычисления направления движения
        MainCameraTransform = Camera.main.transform;
        
        // Стартовое состояние — свободное перемещение
        SwitchState(new PlayerFreeLookState(this));
    }

    private void OnEnable()
    {
        Health.OnTakeDamage += HandleTakeDamage;
        Health.OnDie += HandleDie;
    }

    private void OnDisable()
    {
        Health.OnTakeDamage -= HandleTakeDamage;
        Health.OnDie -= HandleDie;
    }

    private void HandleTakeDamage()
    {
        SwitchState(new PlayerImpactState(this));
    }

    private void HandleDie()
    {
        SwitchState(new PlayerDeadState(this));
    }

}
