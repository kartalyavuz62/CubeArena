using UnityEngine;

// Moves an object from its start position to start + offset and back.
// Kept apart from Enemy so Enemy only says what it does to the player.
public class Patrol : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Vector3 offset = new Vector3(6f, 0f, 0f);

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float t = Mathf.PingPong(Time.time * speed / offset.magnitude, 1f);
        transform.position = Vector3.Lerp(startPosition, startPosition + offset, t);
    }
}
