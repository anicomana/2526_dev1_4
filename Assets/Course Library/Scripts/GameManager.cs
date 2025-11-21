using UnityEngine;

public class GameManager : MonoBehaviour
{
    private SpawnManager spawnManager;
    private PlayerController playerController;
    private Enemy enemy;
    void Start()
    {
        spawnManager = Object.FindAnyObjectByType<SpawnManager>();
        playerController = Object.FindAnyObjectByType<PlayerController>();
        enemy = Object.FindAnyObjectByType<Enemy>();
    }

    void Update()
    {

    }
    public void OnPlayerDeath()
    {
        Debug.Log("GM:Player ded");
        spawnManager.SpawnPlayer();
    }

    public void OnEnemyDeath()
    {
        Debug.Log("GM:Enemy ded");
        spawnManager.SpawnEnemy();
    }
}
