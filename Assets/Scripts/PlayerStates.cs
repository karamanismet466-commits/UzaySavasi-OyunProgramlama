using UnityEngine;

public interface IPlayerState
{
    void Enter(PlayerController player);
    void UpdateState(PlayerController player);
    void Exit(PlayerController player);
}

public class PlayerNormalState : IPlayerState
{
    public void Enter(PlayerController player)
    {
        player.ApplyVisualState(isFiring: false);
    }

    public void UpdateState(PlayerController player) { }

    public void Exit(PlayerController player) { }
}

public class PlayerFiringState : IPlayerState
{
    private float remainingTime;

    public void Enter(PlayerController player)
    {
        remainingTime = player.FireVisualDuration;
        player.ApplyVisualState(isFiring: true);
    }

    public void UpdateState(PlayerController player)
    {
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            player.ChangeState(player.NormalState);
        }
    }

    public void Exit(PlayerController player) { }
}