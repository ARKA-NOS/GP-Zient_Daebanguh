namespace _Scripts.Agent.WeaponSystem.ShotType
{
    public interface BurstShot
    {
        int ShotCount { get; }
        float BurstRate { get; }
    }
}