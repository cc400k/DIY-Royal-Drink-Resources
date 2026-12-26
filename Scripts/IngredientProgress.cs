using UnityEngine;
using UnityEngine.UI;

// Configure unlock sequence to match the original once verified.
public class IngredientProgress : MonoBehaviour
{
    public DrinkIngredients ingredients;
    public Button[] buttons;
    public GameObject[] adBadges;
    public int[] requiredUses;
    int uses;
    void Start() { Refresh(); }
    public void Choose(int index)
    {
        if (!ingredients || index < 0 || index >= buttons.Length || !buttons[index] || !buttons[index].interactable) return;
        ingredients.Spawn(index);
        uses++;
        Refresh();
    }
    void Refresh()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            bool unlocked = i < requiredUses.Length && uses >= requiredUses[i];
            if (buttons[i]) buttons[i].interactable = unlocked;
            if (adBadges != null && i < adBadges.Length && adBadges[i]) adBadges[i].SetActive(!unlocked);
        }
    }
    public void ResetProgress() { uses = 0; Refresh(); }
}
