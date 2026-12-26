using UnityEngine;
// Attach to an ingredient prefab with Rigidbody2D and Collider2D.
[RequireComponent(typeof(Rigidbody2D))]
public class IngredientDrop : MonoBehaviour
{
    public float lifetimeOutside = 4f;
    public float outsideY = -12f;
    void Update() { if (transform.position.y < outsideY) Destroy(gameObject, lifetimeOutside); }
}
