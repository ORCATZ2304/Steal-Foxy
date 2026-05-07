using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buleet : MonoBehaviour
{
    public int bulletDamage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        enemie enemis = collision.GetComponent<enemie>();
        if(enemis)
        {
            enemis.TakeDamage(bulletDamage);

            Destroy(gameObject);
        }


    }
}
