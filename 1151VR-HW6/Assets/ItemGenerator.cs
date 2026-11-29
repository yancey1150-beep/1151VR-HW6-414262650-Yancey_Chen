using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("Adjustable Difficulty Parameters")]
    public float interval = 1.0f;      // Spawn interval (seconds)
    public float speed = 0.05f;        // Item falling speed
    [Range(0f, 1f)]
    public float bombRate = 0.3f;      // Bomb spawn probability (0.3 = 30%)

    private float delta = 0f;

    void Update()
    {
        delta += Time.deltaTime;
        if (delta > interval)
        {
            delta = 0f;
            SpawnItem();
        }
    }

    void SpawnItem()
    {
        GameObject item;
        // Spawn Bomb or Apple based on bombRate
        float dice = Random.Range(0f, 1f);
        if (dice < bombRate)
        {
            item = Instantiate(bombPrefab);
        }
        else
        {
            item = Instantiate(applePrefab);
        }

        // Random position on the 3x3 grid (-1, 0, 1)
        int x = Random.Range(-1, 2);
        int z = Random.Range(-1, 2);
        item.transform.position = new Vector3(x, 4.0f, z);

        // Apply falling speed
        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null)
        {
            controller.dropSpeed = speed;
        }
    }
}
