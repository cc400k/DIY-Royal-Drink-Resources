using UnityEngine;

// Reference screenshot: 716 x 1536, portrait. Coordinates are measured
// from top-left; assign RectTransforms in the Inspector.
public class DrinkScreenLayout : MonoBehaviour
{
    public RectTransform back, colorTap, light, cup, fruitTab, drinkTab, inventory;
    public RectTransform[] ingredientSlots;
    static void Place(RectTransform r, float x, float y, float w, float h)
    {
        if (!r) return;
        r.anchorMin = new Vector2(x / 716f, 1f - (y + h) / 1536f);
        r.anchorMax = new Vector2((x + w) / 716f, 1f - y / 1536f);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }
    void Start()
    {
        Place(back, 14, 26, 113, 113);
        Place(colorTap, 276, 52, 164, 209);
        Place(light, 586, 26, 114, 113);
        Place(cup, 151, 295, 565, 730);
        Place(fruitTab, 121, 1042, 210, 76);
        Place(drinkTab, 387, 1042, 208, 76);
        Place(inventory, 0, 1114, 716, 422);
        if (ingredientSlots != null)
            for (int i = 0; i < ingredientSlots.Length; i++)
                Place(ingredientSlots[i], 61 + (i % 4) * 153, 1173 + (i / 4) * 153, 126, 126);
    }
}
