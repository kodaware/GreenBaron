using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float speed = 5f;

    private float leftEdge;

    private void Start()
    {
        // Get the left edge of the screen (-1f ensures object if fully off screen before destruction so user doesn't see it vanish onscreen)
        leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero).x - 1f;
    }

    // Update is called once per frame
    private void Update()
    {
        // Move the pipes to the left at a constant speed
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < leftEdge)
        {
            // Destroy the pipes when they reach the left edge of the screen
            Destroy(gameObject);
        }
    }
}
