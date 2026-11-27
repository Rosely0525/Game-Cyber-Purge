using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class VirusEnemy : MonoBehaviour
{
    [Header("Configuración de Persecución")]
    public float speed = 2.5f;
    public float detectionRadius = 4f;

    [Header("Movimiento Aleatorio (Patrullaje)")]
    public float changeDirectionTime = 2f;
    private float timer;
    private Vector2 randomDirection;

    private const float RetreatDuration = 0.55f;
    private const float ContactCooldown = 1.2f;
    private float retreatUntil;
    private float chaseReadyAt;
    private Vector2 retreatDirection;
    private PlayerHealth target;
    private Rigidbody2D rb;

    [Header("Configuración de Vida")]
    public int maxHealth = 2;
    private int currentHealth;

    [Header("Animación y Control")]
    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private Coroutine damageAnimation;
    private bool isDead = false;
    private bool isStunned = false;
    public float stunDuration = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
        currentHealth = maxHealth;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.GetComponent<PlayerHealth>();
        }

        ElegirNuevaDireccion();
        timer = changeDirectionTime;
    }

    void FixedUpdate()
    {
        if (isDead || isStunned)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (Time.time < retreatUntil)
        {
            Move(retreatDirection, speed * 1.35f);
            return;
        }

        if (target != null && target.currentHealth > 0 && Time.time >= chaseReadyAt)
        {
            Vector2 toPlayer = (Vector2)target.transform.position - rb.position;
            if (toPlayer.sqrMagnitude <= detectionRadius * detectionRadius)
            {
                Move(toPlayer.normalized, speed);
                return;
            }
        }

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f)
        {
            ElegirNuevaDireccion();
            timer = changeDirectionTime;
        }
        Move(randomDirection, speed);
    }

    private void Move(Vector2 direction, float moveSpeed)
    {
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
    }

    private void ElegirNuevaDireccion()
    {
        int rand = Random.Range(0, 4);
        if (rand == 0) randomDirection = Vector2.up;
        else if (rand == 1) randomDirection = Vector2.down;
        else if (rand == 2) randomDirection = Vector2.left;
        else randomDirection = Vector2.right;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (damageAnimation != null) StopCoroutine(damageAnimation);
            damageAnimation = StartCoroutine(PlayDamageAnimation());
        }
    }

    private IEnumerator PlayDamageAnimation()
    {
        isStunned = true;
        float flashDuration = Mathf.Min(0.12f, stunDuration);
        spriteRenderer.color = baseColor * new Color(1f, 0.55f, 0.49f);
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = baseColor;
        yield return new WaitForSeconds(Mathf.Max(0f, stunDuration - flashDuration));
        isStunned = false;
        damageAnimation = null;
    }

    private void Die()
    {
        isDead = true;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        GameManager.instance?.EnemigoEliminado();
        Destroy(gameObject, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            if (!isStunned && Time.time >= chaseReadyAt &&
                collision.gameObject.TryGetComponent(out PlayerHealth playerHealth) &&
                playerHealth.currentHealth > 0)
            {
                playerHealth.TakeDamage(1);
                BeginRetreat(collision.GetContact(0).normal);
            }
            return;
        }

        if (Time.time >= retreatUntil)
        {
            ElegirNuevaDireccion();
            timer = changeDirectionTime;
        }
    }

    private void BeginRetreat(Vector2 direction)
    {
        chaseReadyAt = Time.time + ContactCooldown;
        retreatUntil = Time.time + RetreatDuration;
        retreatDirection = direction;
        randomDirection = direction;
        timer = changeDirectionTime;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || isStunned) return;

        Vector2 normal = collision.GetContact(0).normal;
        if (collision.gameObject.CompareTag("Player"))
        {
            // Escape an existing contact without dealing repeated damage.
            if (Time.time >= retreatUntil) BeginRetreat(normal);
        }
        else if (Time.time < retreatUntil && Vector2.Dot(retreatDirection, normal) < -0.1f)
        {
            // Slide along a wall if the direct retreat is blocked.
            Vector2 tangent = Vector2.Perpendicular(normal);
            if (Vector2.Dot(retreatDirection, tangent) < -0.05f) tangent = -tangent;
            retreatDirection = tangent;
            randomDirection = tangent;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}