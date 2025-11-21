using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    public float speed = 5.0f;
    private GameObject focalPoint;
    public bool isAlive = true;
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
        isAlive = true;
    }

    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * forwardInput * speed);

        if (transform.position.y < -10)
        {
            Debug.Log("Player fell!");
            Destroy(gameObject);
            isAlive = false;
            Object.FindFirstObjectByType<GameManager>().OnPlayerDeath();
        }

    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isAlive = true;
            Debug.Log("Player is alive.");
        }
    }
}