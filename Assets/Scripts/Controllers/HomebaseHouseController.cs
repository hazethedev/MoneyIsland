using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HomebaseHouseController : Clickable
{
    protected override void OnClick(PointerEventData eventData)
    {
        GetComponentInParent<IslandController>().inGameEventChannel.RaiseIslandClickEvent(GetComponentInParent<IslandController>());
    }

}
