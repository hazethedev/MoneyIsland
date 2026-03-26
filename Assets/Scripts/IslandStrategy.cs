using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "IslandStrategy")]
public class IslandStrategy : ScriptableObject
{
    public int level { get; set; } = 1;
    public int unlockPrice;
    public int maxLevel;
    [Header("Money Field Settings")]
    [Space]
    public float initialMoneyPopCooldown;
    [SerializeField] int _moneyFieldUpgradePrice;
    public int fieldUpgradeIncreaseAmount;
    public float cooldownReductionRatePerLevel;
    public float minMoneyPopCooldown;
    [Header("Home Base Settings")]
    [Space]
    public int initialStickmanCapacity;
    public int maxStickmanCapacity;
    [SerializeField] int _homeBaseUpgradePrice;

    public int moneyFieldUpgradePrice { get; set; }
    public int homeBaseUpgradePrice { get; set; }

    void OnEnable()
    {
        homeBaseUpgradePrice = _homeBaseUpgradePrice;
        moneyFieldUpgradePrice = _moneyFieldUpgradePrice;
    }

    void OnDisable()
    {
        level = 1;
        homeBaseUpgradePrice = _homeBaseUpgradePrice;
        moneyFieldUpgradePrice = _moneyFieldUpgradePrice;
    }
}
