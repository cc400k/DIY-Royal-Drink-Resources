using UnityEngine;
public class LiquidSelection : MonoBehaviour
{
    public SpriteRenderer liquid;
    public DrinkTilt tilt;
    public void SelectColor(Color color)
    {
        if (liquid) liquid.color = color;
        if (tilt) tilt.ResetFill();
    }
    public void ResetDrink()
    {
        if (tilt) tilt.ResetFill();
    }
}
