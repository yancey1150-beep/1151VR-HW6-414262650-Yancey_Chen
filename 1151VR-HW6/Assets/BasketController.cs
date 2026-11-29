using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    public GameDirector director;

    void Start()
    {
        if (director == null)
            director = FindAnyObjectByType<GameDirector>();
    }

    void Update()
    {
        // Supports both mouse clicks and touch input via the new Input System
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 screenPos = Pointer.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(screenPos);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                // Snap to the center of the 3x3 grid cells (-1, 0, 1)
                float x = Mathf.RoundToInt(hit.point.x);
                float z = Mathf.RoundToInt(hit.point.z);

                // Keep within stage boundaries
                x = Mathf.Clamp(x, -1f, 1f);
                z = Mathf.Clamp(z, -1f, 1f);

                transform.position = new Vector3(x, transform.position.y, z);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Apple"))
        {
            director.GetApple();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director.GetBomb();
            Destroy(other.gameObject);
        }
    }
}
