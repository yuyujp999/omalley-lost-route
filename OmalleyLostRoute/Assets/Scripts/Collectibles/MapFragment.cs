using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MapFragment : MonoBehaviour
{
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (LevelManager.Instance != null)
            LevelManager.Instance.AddFragment();

        Destroy(gameObject);
    }
}
