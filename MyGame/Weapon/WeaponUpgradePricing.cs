using System;
using Microsoft.Xna.Framework;

namespace MyGame;

public static class WeaponUpgradePricing
{
    private const int CostIncreasePerLevel = 500;

    public static int GetLevelCost(WeaponUpgradeType weaponType, int level)
    {
        int startingCost = weaponType switch
        {
            WeaponUpgradeType.Pistol => 1000,
            WeaponUpgradeType.Shotgun => 1500,
            WeaponUpgradeType.ARM4 => 2000,
            _ => throw new ArgumentOutOfRangeException(nameof(weaponType))
        };

        return startingCost + (level - 2) * CostIncreasePerLevel;
    }

    public static int GetTotalCost(
        WeaponUpgradeType weaponType,
        int currentFireRateLevel,
        int currentDamageLevel,
        int targetFireRateLevel,
        int targetDamageLevel)
    {
        int total = 0;
        for (int level = currentFireRateLevel + 1; level <= targetFireRateLevel; level++)
        {
            total += GetLevelCost(weaponType, level);
        }

        for (int level = currentDamageLevel + 1; level <= targetDamageLevel; level++)
        {
            total += GetLevelCost(weaponType, level);
        }

        return total;
    }
}