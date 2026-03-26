using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IIslandChildController
{
    void OnStickmanEnter(Collider other, StickmanController stickman);
    void Upgrade();
    int GenerateNextUpgradePrice();
}
