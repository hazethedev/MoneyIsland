using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeBaseController : MonoBehaviour, IIslandChildController
{
    public IslandController islandParent;
    private List<StickmanController> stickmen;
    public int stickmanCapacity;

    private void Start()
    {
        stickmen = new List<StickmanController>();

        stickmanCapacity = stickmanCapacity == 0 ? islandParent.strategy.initialStickmanCapacity : stickmanCapacity;

        for (int i = 0; i < stickmanCapacity; i++)
        {
            stickmen.Add(SpawnStickman());
        }
    }

    private void Update()
    {
        if (stickmen.Find(stickman => stickman.taskState == StickmanTaskState.Available))
        {
            List<FieldController> fields = islandParent.neighbourIslandIDs
                .FindAll(id =>
                {
                    IslandController island = IslandManager.Instance.FindIslandById(id);
                    return island.isUnlocked && island.islandType == IslandType.Field;
                })
                .ConvertAll(id => IslandManager.Instance.FindIslandById(id).field);

            int maxMoneyCount = 0;
            FieldController optimumField = null;

            if (fields.Count > 0)
            {
                fields.ForEach(field =>
                {
                    int fieldMoneyCount = field.slots.FindAll(slot => slot.childCount != 0).Count;

                    if (fieldMoneyCount > maxMoneyCount)
                    {
                        optimumField = field;
                        maxMoneyCount = fieldMoneyCount;
                    }
                });

                StickmanController nextStickman = stickmen.Find(stickman => stickman.taskState == StickmanTaskState.Available);

                // index out of bounds exception fýrlatýldý. (Hombase etrafýnda komþu field olmadýðýnda)
                if (optimumField != null)
                {
                    nextStickman.SetTargetField(optimumField);
                }
                else
                {
                    int randomIndex = Random.Range(0, fields.Count);
                    FieldController field = fields[randomIndex];

                    nextStickman.SetTargetField(field);
                }
            }
        }

        if (stickmen.FindAll(stickman => stickman.taskState == StickmanTaskState.Spawned).Count != 0)
        {
            stickmen.FindAll(stickman => stickman.taskState == StickmanTaskState.Spawned)
                .ForEach(stickman => stickman.ChangeTaskState(StickmanTaskState.Available));
        }
    }

    private StickmanController SpawnStickman(StickmanTaskState taskState = StickmanTaskState.Available)
    {
        StickmanController stickman = ObjectPooler.Instance
            .SpawnFromPool("stickman", transform.position, Quaternion.identity, true)
            .GetComponentInChildren<StickmanController>();

        stickman.ChangeState(StickmanState.Idle);
        stickman.ChangeTaskState(taskState);
        stickman.SetHomeBase(this);

        return stickman;
    }

    public void IncreaseCapacity(int amount = 1)
    {
        stickmanCapacity += amount;

        for (int i = 0; i < amount; i++)
        {
            stickmen.Add(SpawnStickman(StickmanTaskState.Spawned));
        }
    }

    public void OnStickmanEnter(Collider other, StickmanController stickman)
    {
        //if (stickmen.Contains(stickman))
        //{

        //}
    }

    public void Upgrade()
    {
        IncreaseCapacity();

        islandParent.upgradePrice = GenerateNextUpgradePrice();
        islandParent.level++;
    }

    public int GenerateNextUpgradePrice()
    {
        return islandParent.upgradePrice * 2;
    }
}
