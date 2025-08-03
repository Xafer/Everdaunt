using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISliderColorPicker : MonoBehaviour
{
    [SerializeField] private Slider redSlider;
    [SerializeField] private Slider greendSlider;
    [SerializeField] private Slider blueSlider;

    public void UpdateColor()
    {
        Color color = new Color(redSlider.value, greendSlider.value, blueSlider.value);

        GetComponent<Image>().color = color;

        MakerManager.instance.SetPickedColor(color);
    }
}
