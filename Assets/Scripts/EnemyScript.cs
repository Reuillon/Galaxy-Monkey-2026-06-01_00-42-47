using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    int health;
    float enemySpeed = 4.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = 5;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void FixedUpdate()
    {
        Vector3 playerPosition = new(0.0f, 0.0f, 0.0f);
        if (GameObject.Find("GLOBALS").GetComponent<GameLoop>().isPlayerAlive == true)
        {
             playerPosition = GameObject.Find("Player").transform.position;
        }
        else
        {
            playerPosition = transform.position;
        }

        Vector3 enemyDirection = new(playerPosition.x - transform.position.x, 0.0f, playerPosition.z - transform.position.z);

        transform.Translate(enemyDirection.normalized * enemySpeed * Time.fixedDeltaTime);


        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            health -= 1;
        }
    }




}
