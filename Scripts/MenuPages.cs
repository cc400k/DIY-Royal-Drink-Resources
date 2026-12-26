using UnityEngine;
using UnityEngine.UI;
public class MenuPages : MonoBehaviour
{
    public GameObject home, menu, drink, buffet;
    public GameObject[] menuPages;
    public int page;
    void Show(GameObject target)
    {
        if (home) home.SetActive(target == home);
        if (menu) menu.SetActive(target == menu);
        if (drink) drink.SetActive(target == drink);
        if (buffet) buffet.SetActive(target == buffet);
    }
    public void Home() { Show(home); }
    public void Play() { Show(menu); SetPage(0); }
    public void Drink() { Show(drink); }
    public void SetPage(int index)
    {
        if (menuPages == null || menuPages.Length == 0) return;
        page = Mathf.Clamp(index, 0, menuPages.Length - 1);
        for (int i=0;i<menuPages.Length;i++) if (menuPages[i]) menuPages[i].SetActive(i == page);
    }
    public void Next() { SetPage(page + 1); }
    public void Previous() { SetPage(page - 1); }
}
