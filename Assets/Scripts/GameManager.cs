using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Mermi Acilma Kurali (Oldurulen Dusman Sayisi)")]
    [SerializeField] private int bullet2UnlockKills = 3;
    [SerializeField] private int bullet3UnlockKills = 7;

    [Header("Flyweight Kivilcim Verisi")]
    [SerializeField] private SparkFlyweightData sparkFlyweightData;

    [Header("Bilgi Ekrani")]
    [SerializeField] private bool showHUD = true;

    public int Score { get; private set; }
    public int KillCount { get; private set; }
    public int UnlockedWeaponCount { get; private set; } = 1;
    public int ActiveWeaponIndex { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEventBus.OnEnemyKilled += HandleEnemyKilled;
        GameEventBus.OnBulletFired += HandleBulletFired;
    }

    private void OnDisable()
    {
        GameEventBus.OnEnemyKilled -= HandleEnemyKilled;
        GameEventBus.OnBulletFired -= HandleBulletFired;
    }

    private void Start()
    {
        GameEventBus.RaiseWeaponChanged(ActiveWeaponIndex, UnlockedWeaponCount);
    }

    private void HandleEnemyKilled(Enemy enemy, int scoreValue)
    {
        Score += scoreValue;
        KillCount++;

        GameEventBus.RaiseScoreChanged(Score);
        GameEventBus.RaiseKillCountChanged(KillCount);

        if (UnlockedWeaponCount < 2 && KillCount >= bullet2UnlockKills)
        {
            UnlockedWeaponCount = 2;
            ActiveWeaponIndex = 1;
            GameEventBus.RaiseWeaponChanged(ActiveWeaponIndex, UnlockedWeaponCount);
        }
        else if (UnlockedWeaponCount < 3 && KillCount >= bullet3UnlockKills)
        {
            UnlockedWeaponCount = 3;
            ActiveWeaponIndex = 2;
            GameEventBus.RaiseWeaponChanged(ActiveWeaponIndex, UnlockedWeaponCount);
        }
    }

    private void HandleBulletFired(Vector3 muzzlePosition)
    {
        SparkFactory.SpawnBurst(sparkFlyweightData, muzzlePosition);
    }

    public void TrySelectWeapon(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= UnlockedWeaponCount) return;
        ActiveWeaponIndex = weaponIndex;
        GameEventBus.RaiseWeaponChanged(ActiveWeaponIndex, UnlockedWeaponCount);
    }

    private void OnGUI()
    {
        if (!showHUD) return;

        GUI.Box(new Rect(12, 12, 260, 108), "UZAY SAVASI");
        GUI.Label(new Rect(24, 36, 240, 20), $"Skor: {Score}  |  Oldurulen: {KillCount}");
        GUI.Label(new Rect(24, 58, 240, 20), $"Aktif Mermi: Tip {ActiveWeaponIndex + 1} (Acik: {UnlockedWeaponCount}/3)");
        GUI.Label(new Rect(24, 80, 240, 20), $"Kural: Tip2={bullet2UnlockKills} Kill, Tip3={bullet3UnlockKills} Kill");
        GUI.Label(new Rect(24, 98, 240, 20), "Kontrol: A/D veya Ok | Space | 1-2-3");
    }
}