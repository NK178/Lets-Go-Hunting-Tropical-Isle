

public interface IUpgrade 
{
    public void Apply(WeaponStats stats, UpgradeTier tier);

    public void Remove(WeaponStats stats);
}
