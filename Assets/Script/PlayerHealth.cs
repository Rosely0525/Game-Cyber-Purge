using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Sistema de Vida")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Interfaz visual (núcleos)")]
    public Image[] rayitosUI;

    [Header("Game Over")]
    public GameObject panelGameOver;
    [SerializeField] private GameObject botonReintentar;

    [SerializeField] private TMP_Text tituloDerrota;
    [SerializeField] private TMP_Text detalleDerrota;

    private bool isInvulnerable = false;

    void Start()
    {
        currentHealth = maxHealth;
        ActualizarRayitosVisibles();

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isInvulnerable || currentHealth == 0) return;

        currentHealth -= damageAmount;
        if (currentHealth < 0) currentHealth = 0;

        ActualizarRayitosVisibles();
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvulnerabilityCooldown());
        }
    }

    private IEnumerator InvulnerabilityCooldown()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1.5f);
        isInvulnerable = false;
    }

    public void Heal(int healAmount)
    {
        if (currentHealth <= 0) return;
        currentHealth += healAmount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        ActualizarRayitosVisibles();
    }

    public void FullHeal()
    {
        if (currentHealth <= 0) return;
        currentHealth = maxHealth;
        ActualizarRayitosVisibles();
    }

    private void ActualizarRayitosVisibles()
    {
        for (int i = 0; i < rayitosUI.Length; i++)
        {
            if (rayitosUI[i] != null)
            {
                rayitosUI[i].color = i < currentHealth ? Color.white : Color.clear;
            }
        }
    }

    public void AgotarTiempo()
    {
        if (currentHealth <= 0) return;

        currentHealth = 0;
        ActualizarRayitosVisibles();
        if (tituloDerrota != null) tituloDerrota.text = "TIEMPO AGOTADO";
        if (detalleDerrota != null)
        {
            detalleDerrota.text = "Se terminó el tiempo del nivel.\nPuedes empezar el nivel de nuevo.";
        }
        Die();
    }

    private void Die()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;

        foreach (Collider2D playerCollider in GetComponents<Collider2D>())
        {
            playerCollider.enabled = false;
        }

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            if (botonReintentar != null)
            {
                EventSystem.current?.SetSelectedGameObject(botonReintentar);
                return;
            }
        }

        StartCoroutine(ReinicioAutomatico());
    }

    public void ReintentarNivel()
    {
        if (currentHealth <= 0) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        if (currentHealth <= 0) SceneManager.LoadScene("MenuPrincipal");
    }

    private IEnumerator ReinicioAutomatico()
    {
        yield return new WaitForSeconds(3f);
        ReintentarNivel();
    }
}
