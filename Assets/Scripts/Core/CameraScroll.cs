using UnityEngine;

public class CameraScroll : MonoBehaviour
{
    public float moveSpeed = 8f;

    public float minX = 0f;
    public float maxX = 17.8f;

    private void Update()
    {
        float direction = Input.GetAxisRaw("Horizontal");

        Vector3 position = transform.position;
        position.x += direction * moveSpeed * Time.deltaTime;

        position.x = Mathf.Clamp(position.x, minX, maxX);

        transform.position = position;
    }
}