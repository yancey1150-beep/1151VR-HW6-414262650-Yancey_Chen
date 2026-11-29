using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = 0.03f;

    void Update()
    {
        transform.Translate(0, -dropSpeed * Time.deltaTime * 60f, 0);

        // Safety fallback if an object misses the stage
        if (transform.position.y < -1.0f)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
