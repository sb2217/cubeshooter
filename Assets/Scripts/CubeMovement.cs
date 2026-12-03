using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 5f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * speed) * distance;

        transform.position = new Vector3(
            startPosition.x + x,
            startPosition.y,
            startPosition.z
        );
    }
}