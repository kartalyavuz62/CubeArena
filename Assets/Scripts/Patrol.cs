using UnityEngine;

// Moves an object from its start position to start + offset and back.
// Kept apart from Enemy so Enemy only says what it does to the player.
public class Patrol : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Vector3 offset = new Vector3(6f, 0f, 0f);

    private Vector3 startPosition;
    private float travelTime;    // own clock: starts at 0 again when the scene is restarted

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        // No distance to patrol: stay here (also avoids dividing by 0).
        if (offset.magnitude <= 0f)
        {
            return;
        }

        travelTime = travelTime + Time.deltaTime;
        float t = Mathf.PingPong(travelTime * speed / offset.magnitude, 1f);
        transform.position = Vector3.Lerp(startPosition, startPosition + offset, t);
    }
}
