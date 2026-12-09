using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform player;

    public SpriteRenderer background;

    public float followSpeed = 5f;

    private float minX;
    private float maxX;
    private float cameraY;
    private float cameraZ;

    void Start()
    {
        Camera cam = GetComponent<Camera>();

        cameraY = transform.position.y;
        cameraZ = transform.position.z;

        float halfCameraWidth = cam.orthographicSize * cam.aspect;

        minX = background.bounds.min.x + halfCameraWidth;
        maxX = background.bounds.max.x - halfCameraWidth;

        if (minX > maxX)
        {
            minX = maxX = background.bounds.center.x;
        }

        Vector3 startPosition = transform.position;
        startPosition.x = Mathf.Clamp(startPosition.x, minX, maxX);
        transform.position = startPosition;
    }

    void LateUpdate()
    {
        if (player == null || background == null)
        {
            return;
        }

        float targetX = Mathf.Clamp(
            player.position.x,
            minX,
            maxX
        );

        float newX = Mathf.Lerp(
            transform.position.x,
            targetX,
            followSpeed * Time.deltaTime
        );

        transform.position = new Vector3(newX, cameraY, cameraZ);

        newX = Mathf.Clamp(newX, minX, maxX);

        transform.position = new Vector3(newX, cameraY, cameraZ);
    }
}
