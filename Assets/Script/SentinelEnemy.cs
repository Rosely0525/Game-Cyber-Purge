using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class SentinelEnemy : MonoBehaviour
{
    [SerializeField] private Sprite beamSprite;
    [SerializeField] private float range = 8f;
    [SerializeField] private float chargeTime = 0.85f;
    [SerializeField] private float recoveryTime = 2f;
    [SerializeField] private int health = 3;

    private PlayerHealth target;
    private SpriteRenderer beam;
    private Vector2 aim;
    private float fireAt;
    private float readyAt;
    private bool charging;

    void Awake()
    {
        var beamObject = new GameObject("Haz");
        beamObject.transform.SetParent(transform);
        beam = beamObject.AddComponent<SpriteRenderer>();
        beam.sprite = beamSprite;
        beam.sortingOrder = 2;
        beam.enabled = false;
    }

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (target == null || target.currentHealth <= 0)
        {
            beam.enabled = false;
            return;
        }

        if (charging)
        {
            bool firing = Time.time >= fireAt;
            RaycastHit2D hit = FindBlocker(aim, range);
            ShowBeam(hit.collider == null ? range : hit.distance, firing);
            if (firing)
            {
                charging = false;
                readyAt = Time.time + recoveryTime;
                if (hit.collider != null && hit.collider.CompareTag("Player"))
                {
                    target.TakeDamage(1);
                }
            }
            return;
        }

        beam.enabled = Time.time < readyAt - recoveryTime + 0.16f;
        if (Time.time < readyAt) return;

        Vector2 toPlayer = target.transform.position - transform.position;
        if (toPlayer.sqrMagnitude > range * range || toPlayer.sqrMagnitude < 0.01f) return;
        aim = toPlayer.normalized;
        RaycastHit2D sight = FindBlocker(aim, toPlayer.magnitude);
        if (sight.collider == null || !sight.collider.CompareTag("Player")) return;

        charging = true;
        fireAt = Time.time + chargeTime;
    }

    private RaycastHit2D FindBlocker(Vector2 direction, float distance)
    {
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(transform.position, direction, distance))
        {
            Collider2D collider = hit.collider;
            if (collider != null && collider.gameObject != gameObject && !collider.isTrigger &&
                (collider.CompareTag("Muro") || collider.CompareTag("Player")))
            {
                return hit;
            }
        }

        return default;
    }

    private void ShowBeam(float length, bool firing)
    {
        Transform ray = beam.transform;
        ray.position = transform.position + (Vector3)(aim * (length * 0.5f));
        ray.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
        ray.localScale = new Vector3(length, firing ? 0.28f : 0.075f, 1f);
        beam.color = firing ? new Color(1f, 0.32f, 0.12f) : new Color(1f, 0.75f, 0.18f, 0.8f);
        beam.enabled = true;
    }

    public void TakeDamage(int amount)
    {
        if (health <= 0) return;

        health -= amount;
        if (health <= 0)
        {
            GetComponent<Collider2D>().enabled = false;
            GameManager.instance?.EnemigoEliminado();
            Destroy(gameObject);
        }
    }
}
