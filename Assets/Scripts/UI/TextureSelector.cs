using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextureSelector : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private RectTransform rect;

    public void OnPointerClick(PointerEventData eventData)
    {
        Vector3 mousePos = (Input.mousePosition - new Vector3(Screen.width - 512, Screen.height - 512, 0)/2f)/64;

        Vector2Int textureLocation = new Vector2Int(Mathf.FloorToInt(mousePos.x),Mathf.FloorToInt(mousePos.y));
        Vector2Int textureLocationInvertedVertical = new Vector2Int(Mathf.FloorToInt(mousePos.x), 7 - Mathf.FloorToInt(mousePos.y));

        int textureIndex = textureLocationInvertedVertical.x + textureLocationInvertedVertical.y * 8;

        MakerManager.instance.SelectTexture(textureIndex);

        rect.anchoredPosition = textureLocation * 64 - new Vector2(256,256);

        MakerManager.instance.PaintSelection();

        UIManager.instance.ClearAllMinimenus();
        MakerManager.instance.GetController().SetClickEnabled(true);
    }
}
