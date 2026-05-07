using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Playersyut : MonoBehaviour
{
    public GameObject bulletprefab;
    public float bulletSpeed = 1.0f;
    private float lastDirection;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        if (input != 0)
        {
            lastDirection = input;
        }

        if(Input.GetMouseButtonDown(0))
        {
            shoot();
        }
    }

    void shoot()
    {
        GameObject bullet = Instantiate(bulletprefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(lastDirection, 0) * bulletSpeed;
        Destroy(bullet, 2f);
    }

}
