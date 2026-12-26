using UnityEngine;
public class MenuNavigation : MonoBehaviour
{
    public GameObject home, drink;
    public void ShowHome() { if(home) home.SetActive(true); if(drink) drink.SetActive(false); }
    public void ShowDrink() { if(home) home.SetActive(false); if(drink) drink.SetActive(true); }
}
