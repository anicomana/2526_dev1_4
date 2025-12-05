using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    public float rotationSpeed = 100.0f;
    public GameObject player;
    void Start()
    {

    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);

    }
}
