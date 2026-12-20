public enum SpawnPointID
{
    Default,          
    FromWeaponArea,   
    FromPowerArea     
}

public enum AreaType
{
    None,
    WeaponArea,
    PowerArea
}

public static class GameProgress
{
    
    public static SpawnPointID NextSpawnPoint = SpawnPointID.Default;

  
    public static bool HasWaterGun = false;
    public static bool IsPowerOn = false;

    
    public static bool WeaponAreaCompleted = false;
    public static bool PowerAreaCompleted = false;

    public static bool IsAreaCompleted(AreaType area)
    {
        switch (area)
        {
            case AreaType.WeaponArea: return WeaponAreaCompleted;
            case AreaType.PowerArea:  return PowerAreaCompleted;
            default:                  return false;
        }
    }

  
    public static void TryCompleteArea(AreaType area)
    {
        if (area == AreaType.WeaponArea && HasWaterGun)
            WeaponAreaCompleted = true;
        else if (area == AreaType.PowerArea && IsPowerOn)
            PowerAreaCompleted = true;
    }

    
    public static void ResetAll()
    {
        NextSpawnPoint = SpawnPointID.Default;
        HasWaterGun = false;
        IsPowerOn = false;
        WeaponAreaCompleted = false;
        PowerAreaCompleted = false;
    }
}