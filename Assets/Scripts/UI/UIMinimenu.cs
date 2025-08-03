using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIMinimenu : MonoBehaviour
{
    [SerializeField] private bool showAtMouse = false;

    private RectTransform rect;
    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if(showAtMouse)
            rect.anchoredPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
    }

    private void OnDisable()
    {
        MakerManager.instance.GetController().SetClickEnabled(true);
    }
}
