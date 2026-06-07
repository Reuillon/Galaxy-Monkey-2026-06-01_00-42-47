using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    public int health;
    public int enemyType;
    public float enemySpeed;

    int maxHealth;
    float hoverTimer = 0.0f;

    Vector3 initialSize;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialSize = transform.localScale;
        maxHealth = health;
    }

    // Update is called once per frame
    void Update()
    {
    }

    Vector3 playerPosition = new(0.0f, 0.0f, 0.0f);
    private void FixedUpdate()
    {
        if (GameObject.Find("GLOBALS").GetComponent<GameLoop>().isPlayerAlive == true)
        {
             playerPosition = GameObject.Find("Player").transform.position;
        }
        else
        {
            playerPosition = transform.position;
        }


        switch(enemyType)
        {
            default:
            case 0:
                DefaultEnemyBehavior();
                break;
            
            case 1:
                PigBehavior();
                break;
            case 2:
                break;
            case 3:
                break;
        }




        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    void DefaultEnemyBehavior()
    {
        Vector3 enemyDirection = new(playerPosition.x - transform.position.x, 0.0f, playerPosition.z - transform.position.z);

        transform.Translate(enemyDirection.normalized * enemySpeed * Time.fixedDeltaTime);
    }

    void PigBehavior()
    {
        hoverTimer += Time.fixedDeltaTime;
        Vector3 enemyDirection = new(playerPosition.x - transform.position.x, 0.0f, playerPosition.z - transform.position.z);
        enemyDirection.x *= 2.0f;
        if (health > 0)
        {
            transform.localScale = initialSize * (1.0f + (((float)maxHealth - (float)health) * 0.4f));
        }
        if (
            (Mathf.Sin(hoverTimer * 4.5f) * 0.2f) > 0.0f && enemyDirection.z > 0.0f
            ||
            (Mathf.Sin(hoverTimer * 4.5f) * 0.2f) < 0.0f && enemyDirection.z < 0.0f
            )
        {
            enemyDirection.z = enemyDirection.z * 0.15f;
        }
        else
        {
            enemyDirection.z = enemyDirection.z * 4.0f;
        }
        transform.position = new(transform.position.x + (Mathf.Sin(hoverTimer * 2.0f) * 0.015f), transform.position.y, transform.position.z + (Mathf.Sin(hoverTimer * 4.0f) * 0.15f));
        transform.Translate(enemyDirection.normalized * enemySpeed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            health -= 1;
        }
    }




}
