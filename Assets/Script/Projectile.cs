using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Configuración")]
    public float speed = 8f;
    public float lifetime = 3f;
    public float destroyDelay = 0f;

    private Vector2 direction;
    private bool spent;
    private Animator animator;
    private Rigidbody2D rb;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir;

        if (animator != null)
        {
            if (dir.y > 0) animator.Play("agua_arriba");
            else if (dir.y < 0) animator.Play("agua_abajo");
            else if (dir.x > 0) animator.Play("agua_derecha");
            else if (dir.x < 0) animator.Play("agua_izquierda");
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (spent) return;

        VirusEnemy enemigo = collision.GetComponent<VirusEnemy>();
        if (enemigo != null)
        {
            spent = true;
            enemigo.TakeDamage(1);
            Destroy(gameObject, destroyDelay);
            return;
        }

        if (collision.TryGetComponent(out SentinelEnemy sentinel))
        {
            spent = true;
            sentinel.TakeDamage(1);
            Destroy(gameObject);
            return;
        }

        if (collision.CompareTag("Muro"))
        {
            spent = true;
            Destroy(gameObject, destroyDelay);
        }
    }
}