using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class StopMouseInput : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        MakerManager.instance.GetController().SetClickEnabled(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MakerManager.instance.GetController().SetClickEnabled(true);
    }
}
