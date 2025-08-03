using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CustomInputField : TMP_InputField
{
    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        MakerManager.instance.GetController().OverrideInput(true);
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);
        MakerManager.instance.GetController().OverrideInput(false);
    }
}
