using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameObject deathPanel;
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;
    private SpriteRenderer spriteRenderer;

    public float maxHealth;
    public float currHealth;
    public AudioClip jumpClip;
    public AudioClip damageClip;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>(); 
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        currHealth = maxHealth;
        UIHealth.instance.Updateuihealth();
    }

    [System.Obsolete]
    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        if(horizontalInput > 0.01f)
            transform.localScale = new Vector3((float)3.5, (float)3.5, (float)3.5);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3((float)-3.5, (float)3.5, (float)3.5);
 
        anim.SetBool("run", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());

        if (wallJumpCooldown > 0.2f)
        {
            body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);

            if (onWall() && !isGrounded())
            {
                body.gravityScale = 0;
                body.linearVelocity = Vector2.zero;
            }
            else
                body.gravityScale = 1;

            if (Input.GetKey(KeyCode.Space))
                Jump();
        }
        else
            wallJumpCooldown += Time.deltaTime;

        if (transform.position.y < -15)
        {
            Dead();
        }
    }

    private void Jump()
    {
        if (isGrounded())
        {
            body.linearVelocity = new Vector2(body.linearVelocityX, jumpPower);
            anim.SetTrigger("jump");
            PlaySFX(jumpClip, 0.4f);
        }
        else if(onWall() && !isGrounded())
        {
            if(horizontalInput == 0)
            {
                body.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 10, 0);
                transform.localScale = new Vector3(-Mathf.Sign(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else
                body.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * 2, 4);

            wallJumpCooldown = 0;
            PlaySFX(jumpClip, 0.4f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
    }

    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }

    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }

    public void TakeDamage(int damage)
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
        currHealth -= damage;
        StartCoroutine(Flash());
        UIHealth.instance.Updateuihealth();
        PlaySFX(damageClip, 0.4f);

        if(currHealth <= 0)
        {
            Dead();
        }
    }

    private void Dead()
    {
        deathPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f)
    {
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
    }

    private IEnumerator Flash()
    {
        Color ogcolor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = ogcolor;
    }
}
