using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5.0f;
    public bool isAlive = true;
    public bool hasPowerup;
    public float powerupStrength = 10.0f;

    public GameObject powerupIndicator;
    private Rigidbody playerRb;
    private GameObject focalPoint;
    private SpawnManager spawnManager;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        spawnManager = Object.FindAnyObjectByType<SpawnManager>();
        focalPoint = GameObject.Find("Focal Point");
        isAlive = true;
        powerupIndicator.SetActive(false);
    }

    void Update()
    {
        float forwardInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * forwardInput * speed);

        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);


        if (transform.position.y < -10)
        {
            Debug.Log("Player fell!");
            Destroy(gameObject);
            Destroy(powerupIndicator); /*Destroying assets is not permitted to avoid data loss.
If you really want to remove an asset use DestroyImmediate (theObject, true);
UnityEngine.Object:Destroy (UnityEngine.Object)
PlayerController:Update () (at Assets/Course Library/Scripts/PlayerController.cs:39)
*/
            isAlive = false;
            Object.FindFirstObjectByType<GameManager>().OnPlayerDeath();
        }

    }

    void SetPowerup(bool active)
    {   
        hasPowerup = active;
        powerupIndicator.SetActive(active);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isAlive = true;
            Debug.Log("Player is alive.");
        }

        if (collision.gameObject.CompareTag("Enemy") && hasPowerup)
        {
            Debug.Log("Collided with enemy while powered up!");
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position - transform.position;
            enemyRigidbody.AddForce(awayFromPlayer.normalized * powerupStrength, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            SetPowerup(true);
            Destroy(other.gameObject);
            Debug.Log("Power-up collected!");
            StartCoroutine(PowerupCountdownRoutine());
        }
    }

    IEnumerator PowerupCountdownRoutine()
    {
        yield return new WaitForSeconds(7);
        Debug.Log("Power-up has worn off.");
        SetPowerup(false);
    }

}