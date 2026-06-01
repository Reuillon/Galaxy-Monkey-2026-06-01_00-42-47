using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameLoop : MonoBehaviour
{
    public GameObject enemy;

    public bool isPlayerAlive;

    float enemySpawnTimer = 0.0f;
    float restartGameTimer;
    float xSpawnMagnitude = 10.0f;
    float zSpawnMagnitude = 7.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        restartGameTimer = 0.0f;
        isPlayerAlive = true;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(isPlayerAlive);
    }

    private void FixedUpdate()
    {
        
        enemySpawnTimer += Time.fixedDeltaTime;

        if (enemySpawnTimer >= 0.5f && isPlayerAlive)
        {
            int randomSpawn = UnityEngine.Random.Range(0, 7);
            float xSpawn;
            float zSpawn;

            switch (randomSpawn)
            {
                case 0:
                    xSpawn = 0.0f;
                    zSpawn = zSpawnMagnitude;
                    break;
                case 1:
                    xSpawn = 0.0f;
                    zSpawn = -zSpawnMagnitude;
                    break;
                case 2:
                    xSpawn = xSpawnMagnitude;
                    zSpawn = 0.0f;
                    break;
                case 3:
                    xSpawn = -xSpawnMagnitude;
                    zSpawn = 0.0f;
                    break;
                case 4:
                    xSpawn = xSpawnMagnitude;
                    zSpawn = zSpawnMagnitude;
                    break;
                case 5:
                    xSpawn = xSpawnMagnitude;
                    zSpawn = -zSpawnMagnitude;
                    break;
                case 6:
                    xSpawn = -xSpawnMagnitude;
                    zSpawn = zSpawnMagnitude;
                    break;
                case 7:
                    xSpawn = -xSpawnMagnitude;
                    zSpawn = -zSpawnMagnitude;
                    break;

                default:
                    xSpawn = -xSpawnMagnitude;
                    zSpawn = -zSpawnMagnitude;
                    break;
            }



            Instantiate(enemy, new Vector3(xSpawn, 0.0f, zSpawn), Quaternion.identity);
            enemySpawnTimer = 0.0f;
        }
       
        if (!isPlayerAlive)
        {
            restartGameTimer += Time.fixedDeltaTime;
        }

        if (restartGameTimer > 3.0f)
        {
            SceneManager.LoadScene("Game");
            restartGameTimer = 0.0f;
        }

    }

}
