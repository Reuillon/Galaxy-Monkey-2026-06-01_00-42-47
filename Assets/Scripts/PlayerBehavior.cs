using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerBehavior : MonoBehaviour
{
    float speed = 5.0f;

    public GameObject Bullet;
    
    public GameObject Globals;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //PRESSES BOTTOM FACE BUTTON SHOULD BE UNIVERSAL???
        if (Input.GetButton("Jump"))
        {
            //Start GAME
        }

    }

    void FixedUpdate()
    {
        Vector3 direction = new(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));
        Vector3 ShootDirection = new(Input.GetAxis("RightX"), 0.0f, -Input.GetAxis("RightY"));
        transform.Translate(speed * Time.fixedDeltaTime * direction);

        if (ShootDirection.x != 0.0f || ShootDirection.z != 0.0f)
        {
            Instantiate(Bullet, new Vector3(transform.position.x + (ShootDirection.x / 2), transform.position.y, transform.position.z + (ShootDirection.z / 2)), Quaternion.Euler(-90.0f, Mathf.Atan2(ShootDirection.x, ShootDirection.z) * Mathf.Rad2Deg, 0.0f));
        }


        if (transform.position.z > 4.0)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 4.0f);
        }
        if (transform.position.z < -4.0)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, -4.0f);
        }
        if (transform.position.x > 7.0)
        {
            transform.position = new Vector3(7.0f, transform.position.y, transform.position.z);
        }
        if (transform.position.x < -7.0)
        {
            transform.position = new Vector3(-7.0f, transform.position.y, transform.position.z);
        }


    }
    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Globals.GetComponent<GameLoop>().isPlayerAlive = false;
            Destroy(gameObject);
        }
    }
}

