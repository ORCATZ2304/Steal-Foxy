using UnityEngine;

public class gems : MonoBehaviour
{
    public AudioClip gemsson;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            GameManager.instance.GetPoin(1);
            Destroy(gameObject);
            Player player = collision.gameObject.GetComponent<Player>();
            player.PlaySFX(gemsson, 0.4f);
        }
    }

}
