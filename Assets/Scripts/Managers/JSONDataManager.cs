using System.Collections;
using System.Collections.Generic;

using System.IO;

using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    public string dataFilePath;
    public bool refresh = false;
    private string _path;
    private DataModel _data;

    public DataModel data => _data;

    protected override void Awake()
    {
        base.Awake();

        _path = Path.Combine(Application.persistentDataPath, dataFilePath + ".json");
        _data = new DataModel();

        if (refresh)
        {
            DeleteFile();
        }

        if (GetData() != null && !GetData().onboardingDone)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            IslandData island1 = new IslandData()
            {
                id = 001,
                level = 1,
                isUnlocked = true,
                type = IslandType.Homebase,
                stickmanCapactiy = 1,
                upgradePrice = 10,
            };

            List<IslandData> islands = new List<IslandData>() { island1 };

            _data.totalMoney = 0;
            _data.islands = islands;
            _data.onboardingDone = false;
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(_path))
            return null;

        string json = File.ReadAllText(_path);
        _data = JsonUtility.FromJson<DataModel>(json);

        return _data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(_data, true);
        File.WriteAllText(_path, json);
    }

    public void UpdateIslandData(IslandController island)
    {
        IslandData islandData = _data.islands.Find(islandData => islandData.id == island.id);

        islandData.level = island.level;
        islandData.upgradePrice = island.upgradePrice;

        if (island.islandType == IslandType.Homebase)
        {
            islandData.stickmanCapactiy = island.homeBase.stickmanCapacity;
        }
        else
        {
            islandData.moneyPopCooldown = island.field.spawnPeriod;
        }
    }

    public void DeleteFile()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public float totalMoney;
    public List<IslandData> islands;
    public bool onboardingDone;
}

[System.Serializable]
public class IslandData
{
    public int id;
    public int level;
    public bool isUnlocked;
    public IslandType type;
    public int upgradePrice;
    public int stickmanCapactiy;
    public float moneyPopCooldown;

    public static IslandData Build(IslandController island)
    {
        return new IslandData()
        {
            id = island.id,
            level = island.level,
            isUnlocked = island.isUnlocked,
            type = island.islandType,
            upgradePrice = island.upgradePrice,
            stickmanCapactiy = island.homeBase.stickmanCapacity,
            moneyPopCooldown = island.field.spawnPeriod,
        };
    }
}
