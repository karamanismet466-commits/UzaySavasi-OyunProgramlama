using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket (Yalnizca Sag / Sol)")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float minX = -7.5f;
    [SerializeField] private float maxX = 7.5f;

    [Header("State Pattern Gorselleri")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite firingSprite;
    [SerializeField] private float fireVisualDuration = 0.14f;

    [Header("Ates ve 3 Mermi Prototipi")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private Bullet[] bulletPrototypes = new Bullet[3];
    [SerializeField] private float[] fireCooldowns = { 0.26f, 0.20f, 0.40f };

    public float FireVisualDuration => fireVisualDuration;
    public IPlayerState NormalState { get; private set; }
    public IPlayerState FiringState { get; private set; }

    private SpriteRenderer spriteRenderer;
    private IPlayerState currentState;

    private MoveCommand moveCommand;
    private FireCommand fireCommand;
    private SwitchWeaponCommand[] weaponCommands;

    private int activeWeaponIndex = 0;
    private float nextFireTime = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        NormalState = new PlayerNormalState();
        FiringState = new PlayerFiringState();

        moveCommand = new MoveCommand(this);
        fireCommand = new FireCommand(this);
        weaponCommands = new[]
        {
            new SwitchWeaponCommand(0),
            new SwitchWeaponCommand(1),
            new SwitchWeaponCommand(2)
        };
    }

    private void OnEnable()
    {
        GameEventBus.OnWeaponChanged += HandleWeaponChanged;
    }

    private void OnDisable()
    {
        GameEventBus.OnWeaponChanged -= HandleWeaponChanged;
    }

    private void Start()
    {
        ChangeState(NormalState);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        ReadInputAndExecuteCommands();
        currentState?.UpdateState(this);
    }

    private void ReadInputAndExecuteCommands()
    {
        float horizontal = 0f;
        bool fireHeld = false;
        bool key1 = false, key2 = false, key3 = false;

#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) horizontal -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontal += 1f;
            fireHeld = kb.spaceKey.isPressed;
            key1 = kb.digit1Key.wasPressedThisFrame;
            key2 = kb.digit2Key.wasPressedThisFrame;
            key3 = kb.digit3Key.wasPressedThisFrame;
        }
#else
        horizontal = Input.GetAxisRaw("Horizontal");
        fireHeld = Input.GetKey(KeyCode.Space);
        key1 = Input.GetKeyDown(KeyCode.Alpha1);
        key2 = Input.GetKeyDown(KeyCode.Alpha2);
        key3 = Input.GetKeyDown(KeyCode.Alpha3);
#endif

        if (Mathf.Abs(horizontal) > 0.01f)
        {
            moveCommand.SetDirection(horizontal);
            moveCommand.Execute();
        }

        if (fireHeld)
        {
            fireCommand.Execute();
        }

        if (key1) weaponCommands[0].Execute();
        if (key2) weaponCommands[1].Execute();
        if (key3) weaponCommands[2].Execute();
    }

    public void MoveHorizontal(float direction)
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + direction * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = pos;
    }

    public void TryFire()
    {
        if (Time.time < nextFireTime) return;
        if (bulletPrototypes == null || activeWeaponIndex >= bulletPrototypes.Length) return;

        Bullet prototype = bulletPrototypes[activeWeaponIndex];
        if (prototype == null) return;

        float cooldown = (fireCooldowns != null && activeWeaponIndex < fireCooldowns.Length)
            ? fireCooldowns[activeWeaponIndex]
            : 0.25f;
        nextFireTime = Time.time + cooldown;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + Vector3.up * 0.9f;

        prototype.Clone(spawnPos, Quaternion.identity);

        ChangeState(FiringState);

        GameEventBus.RaiseBulletFired(spawnPos);
    }

    public void ChangeState(IPlayerState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState?.Enter(this);
    }

    public void ApplyVisualState(bool isFiring)
    {
        if (spriteRenderer == null) return;
        Sprite target = isFiring ? firingSprite : normalSprite;
        if (target != null) spriteRenderer.sprite = target;
    }

    private void HandleWeaponChanged(int newActiveIndex, int unlockedCount)
    {
        activeWeaponIndex = newActiveIndex;
    }
}