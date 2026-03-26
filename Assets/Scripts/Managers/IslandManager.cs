using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-6)]
public class IslandManager : Singleton<IslandManager>
{
    [SerializeField] private List<IslandController> _islands;
    [SerializeField] private List<Bridge> _bridges;
    [SerializeField] private InGameEventChannel inGameEventChannel;

    public List<IslandController> islands => _islands;

    public IslandController selectedIsland { get; set; }

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.IslandClickEvent += OnIslandClick;
        inGameEventChannel.UnlockButtonClickEvent += OnUnlockButtonClick;
        inGameEventChannel.WaterClickEvent += OnWaterClick;
        inGameEventChannel.IslandUnlockedEvent += OnIslandUnlock;
    }

    private void OnDestroy()
    {
        inGameEventChannel.IslandClickEvent -= OnIslandClick;
        inGameEventChannel.UnlockButtonClickEvent -= OnUnlockButtonClick;
        inGameEventChannel.WaterClickEvent -= OnWaterClick;
        inGameEventChannel.IslandUnlockedEvent -= OnIslandUnlock;
    }

    private void Start()
    {
        _islands.ForEach(island =>
        {
            island.id = _islands.IndexOf(island) + 1;

            IslandData islandData = JSONDataManager.Instance.data.islands.Find(islandData => islandData.id == island.id);

            if (islandData != null)
            {
                island.isUnlocked = islandData.isUnlocked;
                island.level = islandData.level;
                island.upgradePrice = islandData.upgradePrice;
                island.SetIslandType(islandData.type);

                if (islandData.type == IslandType.Homebase)
                {
                    island.homeBase.stickmanCapacity = islandData.stickmanCapactiy;
                }
                else
                {
                    island.field.spawnPeriod = islandData.moneyPopCooldown;
                }
            }
        });

        _bridges.ForEach(bridge => 
        {
            bridge.SenseIslands();

            if (bridge.islandIDs.TrueForAll(id => FindIslandById(id).isUnlocked))
            {
                bridge.gameObject.SetActive(true);
            }
        });
    }

    private void OnIslandUnlock(IslandController island)
    {
        //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.islands.Count);
        selectedIsland = null;

        List<Bridge> relativeBridges = _bridges.FindAll(bridge => bridge.islandIDs.Contains(island.id));

        relativeBridges.ForEach(bridge =>
        {
            if (bridge.IsBuildableFor(island.id))
            {
                bridge.Build();
            }

        });

        island.neighbourIslandIDs.ForEach(id =>
        {
            IslandController foundIsland = FindIslandById(id);

            if (!foundIsland.isUnlocked && !foundIsland.unlockButtonHolder.activeSelf)
            {
                foundIsland.unlockButtonHolder.SetActive(true);
            }
        });

        JSONDataManager.Instance.data.islands.Add(IslandData.Build(island));
        //ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.islands.Count);
    }

    private void OnIslandClick(IslandController island)
    {
        if (selectedIsland)
        {
            selectedIsland.CloseUIAll();

            if (selectedIsland != island && island.isUnlocked)
            {
                Taptic.Light();
                island.ShowInfoUI();
                selectedIsland = island;
            }
            else
            {
                selectedIsland = null;
            }
        }
        else
        {
            if (island.isUnlocked)
            {
                Taptic.Light();
                island.ShowInfoUI();
                selectedIsland = island;
            }
        }
    }

    public void PretendOnIslandClick(IslandController island)
    {
        this.OnIslandClick(island);
    }

    public void PretendOnUnlockButtonClick(IslandController island)
    {
        this.OnUnlockButtonClick(island);
    }

    public void PretendUnSelectIsland()
    {
        if (selectedIsland)
        {
            selectedIsland.CloseUIAll();
            selectedIsland = null;
        }
    }

    private void OnUnlockButtonClick(IslandController island)
    {
        if (selectedIsland)
        {
            selectedIsland.CloseUIAll();
        }

        island.ShowUnlockUI();
        selectedIsland = island;
    }

    private void OnWaterClick()
    {
        if (selectedIsland)
        {
            selectedIsland.CloseUIAll();
            selectedIsland = null;
        }
    }

    public IslandController FindIslandById(int id)
    {
        return _islands.Find(island => island.id == id);
    }
}
