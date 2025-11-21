using UnityEngine;

public class GameManager : MonoBehaviour
{
    private SpawnManager spawnManager;
    void Start()
    {
        spawnManager = Object.FindAnyObjectByType<SpawnManager>();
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
