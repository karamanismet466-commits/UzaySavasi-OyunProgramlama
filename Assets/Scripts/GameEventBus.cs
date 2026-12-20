using System;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public static class GameEventBus
{
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnKillCountChanged;
    public static event Action<int, int> OnWeaponChanged; 
    public static event Action<Enemy, int, int> OnEnemyDamaged;
    public static event Action<Enemy, int> OnEnemyKilled;
    public static event Action<Vector3> OnBulletFired;

    public static void RaiseScoreChanged(int score) => OnScoreChanged?.Invoke(score);
    public static void RaiseKillCountChanged(int kills) => OnKillCountChanged?.Invoke(kills);
    public static void RaiseWeaponChanged(int activeIndex, int unlockedCount) => OnWeaponChanged?.Invoke(activeIndex, unlockedCount);
    public static void RaiseEnemyDamaged(Enemy enemy, int currentHp, int maxHp) => OnEnemyDamaged?.Invoke(enemy, currentHp, maxHp);
    public static void RaiseEnemyKilled(Enemy enemy, int scoreValue) => OnEnemyKilled?.Invoke(enemy, scoreValue);
    public static void RaiseBulletFired(Vector3 muzzlePosition) => OnBulletFired?.Invoke(muzzlePosition);

    public static event Action OnEnemyEscaped;
    public static void RaiseEnemyEscaped() => OnEnemyEscaped?.Invoke();
}