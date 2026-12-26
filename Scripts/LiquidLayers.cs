using UnityEngine;
using UnityEngine.UI;

// UI layer prototype. Parent should have a Mask matching the inside of the cup.
// Assign layer images bottom-to-top; cup artwork is not included.
public class LiquidLayers : MonoBehaviour
{
    public Image[] layers;
    [Range(0.01f, 1)] public float amountPerPour = 0.18f;
    float[] amounts;
    void Awake()
    {
        amounts = new float[layers.Length];
        Refresh();
    }
    public void Pour(Color color)
    {
        float total = 0;
        foreach (float a in amounts) total += a;
        float add = Mathf.Min(amountPerPour, 1 - total);
        if (add <= 0) return;
        int index = 0;
        for (int i = 0; i < amounts.Length; i++) if (amounts[i] > 0) index = i + 1;
        if (index >= layers.Length) index = layers.Length - 1;
        if (index < 0 || !layers[index]) return;
        layers[index].color = color;
        amounts[index] += add;
        Refresh();
    }
    void Refresh()
    {
        float bottom = 0;
        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i])
            {
                RectTransform r = layers[i].rectTransform;
                r.anchorMin = new Vector2(0, bottom);
                r.anchorMax = new Vector2(1, bottom + amounts[i]);
                r.offsetMin = r.offsetMax = Vector2.zero;
                layers[i].enabled = amounts[i] > 0;
            }
            bottom += amounts[i];
        }
    }
    public void ResetLayers()
    {
        System.Array.Clear(amounts, 0, amounts.Length);
        Refresh();
    }
}
