using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int level { get; private set; } = 1;
    public bool started { get; private set; }
    public bool ended { get; private set; }
    public bool paused { get; private set; }
    public float currentMoney { get; private set; } = 0;
    public int multiplier = 1;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    void Start()
    {
        currentMoney = JSONDataManager.Instance.data.totalMoney;
        inGameEventChannel.RaiseGameStartedEvent();
        StartLevel();
    }

    public void StartLevel()
    {
        started = true;
        //ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.islands.Count);
        inGameEventChannel.RaiseLevelStartedEvent();
    }

    public void EndLevel(bool success = true)
    {
        ended = true;
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    public void UpdateMoney(float amount)
    {
        currentMoney += amount;
        JSONDataManager.Instance.data.totalMoney = currentMoney;

        inGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    public bool TryUpdateMoney(float amount)
    {

        if (currentMoney < amount)
        {
            return false;
        }
        else
        {
            currentMoney += amount;

            inGameEventChannel.RaiseMoneyUpdatedEvent(amount);

            return true;
        }
    }

    public void InitializeData(DataModel dataModel)
    {
        currentMoney = dataModel.totalMoney;

        foreach (IslandData islandData in dataModel.islands)
        {
            IslandController island = IslandManager.Instance.FindIslandById(islandData.id);
            island.level = islandData.level;
            island.isUnlocked = islandData.isUnlocked;
            island.islandType = islandData.type;
        }
    }

    private void OnDisable()
    {
        JSONDataManager.Instance.SaveData();
    }
}
