

public interface IUpgrade 
{
    public void Apply(WeaponStats stats, UPGRADETIER tier);

    public void Remove(WeaponStats stats);
}
