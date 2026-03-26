using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    // Game states
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;

    public UnityAction<IslandController> IslandClickEvent;
    public UnityAction<IslandController> UnlockButtonClickEvent;
    public UnityAction<IslandController> IslandUpgradedEvent;
    public UnityAction WaterClickEvent;
    public UnityAction<IslandController> IslandUnlockedEvent;
    public UnityAction<IslandController> NeighbourIslandsSensedEvent;

    public UnityAction<float> MoneyUpdatedEvent;

    public UnityAction CameraZoomEvent;


    bool isIslandClickEventRaisable;
    bool isUnlockButtonClickEventRaisable;
    public UnityAction<IslandController> IslandClickFromSecondChannelEvent;
    public UnityAction<IslandController> UnlockButtonClickFromSecondChannelEvent;

    private void OnEnable()
    {
        isIslandClickEventRaisable = true;
        isUnlockButtonClickEventRaisable = true;
    }

    public void RaiseGameStartedEvent()
    {
        GameStartedEvent?.Invoke();
    }

    public void RaiseLevelStartedEvent()
    {
        LevelStartedEvent?.Invoke();
    }

    public void RaiseLevelAccomplishedEvent()
    {
        LevelAccomplishedEvent?.Invoke();
    }

    public void RaiseLevelFailedEvent()
    {
        LevelFailedEvent?.Invoke();
    }

    public void RaiseIslandClickEvent(IslandController island)
    {
        if (isIslandClickEventRaisable)
        {
            IslandClickEvent?.Invoke(island);
        }
        else
        {
            IslandClickFromSecondChannelEvent?.Invoke(island);
        }
    }

    public void RaiseUnlockButtonClickEvent(IslandController island)
    {
        if (isUnlockButtonClickEventRaisable)
        {
            UnlockButtonClickEvent?.Invoke(island);
        }
        else
        {
            UnlockButtonClickFromSecondChannelEvent?.Invoke(island);
        }
    }

    public void RaiseIslandUpgradedEvent(IslandController island)
    {
        IslandUpgradedEvent?.Invoke(island);
    }

    public void RaiseIslandUnlockedEvent(IslandController island)
    {
        IslandUnlockedEvent?.Invoke(island);
    }

    public void RaiseNeighbourIslandsSensedEvent(IslandController island)
    {
        NeighbourIslandsSensedEvent?.Invoke(island);
    }

    public void RaiseWaterClickEvent()
    {
        if (isIslandClickEventRaisable)
        {
            WaterClickEvent?.Invoke();
        }
    }

    public void RaiseMoneyUpdatedEvent(float updateAmount)
    {
        MoneyUpdatedEvent?.Invoke(updateAmount);
    }

    public void RaiseCameraZoomEvent()
    {
        CameraZoomEvent?.Invoke();
    }

    public void ToggleIslandClickEvent()
    {
        isIslandClickEventRaisable = !isIslandClickEventRaisable;
        isUnlockButtonClickEventRaisable = !isUnlockButtonClickEventRaisable;
    }
}
