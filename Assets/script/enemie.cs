using System.Collections;
using UnityEngine;

public class enemie : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] points;

    [SerializeField] private int Health;
    private int i;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Vector2.Distance(transform.position, points[i].position) < 0.25f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }

        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);

        spriteRenderer.flipX = (transform.position.x - points[i].position.x) < 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Player>().TakeDamage(1);
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        StartCoroutine(Flash());

        if (Health <= 0)
        {
            Destroy(gameObject);
        }
    }
    
    private IEnumerator Flash()
    {
        Color ogcolor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = ogcolor;
    }
}
