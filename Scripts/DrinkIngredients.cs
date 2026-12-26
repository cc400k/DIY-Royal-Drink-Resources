using UnityEngine;
// Bind UI buttons to Spawn(index); prefabs and spawn point require original assets.
public class DrinkIngredients : MonoBehaviour
{
    public GameObject[] prefabs;
    public Transform spawnPoint;
    public Transform container;
    public void Spawn(int index)
    {
        if (!spawnPoint || index < 0 || index >= prefabs.Length || !prefabs[index]) return;
        GameObject item = Instantiate(prefabs[index], spawnPoint.position, Quaternion.identity);
        if (container) item.transform.SetParent(container, true);
    }
    public void Clear()
    {
        if (!container) return;
        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);
    }
}
