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
        Enemy[] allEnemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        if (allEnemies.Length == 1)
        {
            spawnManager.SpawnEnemyWave();
        }
    }
    public void PowerupRespawn()
    {
        Debug.Log("GM: Power-Up respawn");
        spawnManager.SpawnPowerup();
    }
}


