using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    private Rigidbody enemyRb;
    private GameObject player;
    public bool isAlive = true;
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 lookDirection = (player.transform.position - transform.position).normalized;
            enemyRb.AddForce(lookDirection * speed);
        }

        if (transform.position.y < -10)
        {
            Debug.Log("Enemy fell!");
            Destroy(gameObject);
            isAlive = false;
            Object.FindFirstObjectByType<GameManager>().OnEnemyDeath();

        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isAlive = true;
            Debug.Log("Enemy on ground.");
        }
    }

}
