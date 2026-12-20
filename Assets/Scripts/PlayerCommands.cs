public interface ICommand
{
    void Execute();
}

public class MoveCommand : ICommand
{
    private readonly PlayerController player;
    private float direction;

    public MoveCommand(PlayerController player)
    {
        this.player = player;
    }

    public void SetDirection(float dir) => direction = dir;

    public void Execute()
    {
        player.MoveHorizontal(direction);
    }
}

public class FireCommand : ICommand
{
    private readonly PlayerController player;

    public FireCommand(PlayerController player)
    {
        this.player = player;
    }

    public void Execute()
    {
        player.TryFire();
    }
}

public class SwitchWeaponCommand : ICommand
{
    private readonly int weaponIndex;

    public SwitchWeaponCommand(int weaponIndex)
    {
        this.weaponIndex = weaponIndex;
    }

    public void Execute()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TrySelectWeapon(weaponIndex);
        }
    }
}