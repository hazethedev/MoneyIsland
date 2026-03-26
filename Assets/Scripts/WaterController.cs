using System.Collections;
using System.Collections.Generic;

using UnityEngine.EventSystems;
using UnityEngine;

public class WaterController : Clickable
{
    [SerializeField] private InGameEventChannel inGameEventChannel;

    protected override void OnClick(PointerEventData eventData)
    {
        inGameEventChannel.RaiseWaterClickEvent();
    }
}
