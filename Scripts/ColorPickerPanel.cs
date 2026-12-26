using UnityEngine;
using UnityEngine.UI;

public class ColorPickerPanel : MonoBehaviour
{
    public GameObject panel;
    public Slider hue;
    public Image tapIndicator;
    public LiquidLayers liquid;
    public void Open() { if (panel) panel.SetActive(true); }
    public void Preview(float value)
    {
        if (tapIndicator) tapIndicator.color = Color.HSVToRGB(value, 1, 1);
    }
    public void Confirm()
    {
        if (hue && liquid) liquid.Pour(Color.HSVToRGB(hue.value, 1, 1));
        if (panel) panel.SetActive(false);
    }
}
