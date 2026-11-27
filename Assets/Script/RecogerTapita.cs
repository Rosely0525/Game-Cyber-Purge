using UnityEngine;

public class RecogerTapita : MonoBehaviour
{
    private bool yaRecogida = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (yaRecogida) return;

        if (collision.CompareTag("Player"))
        {
            yaRecogida = true;
            DestruirTapita();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (yaRecogida) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            yaRecogida = true;
            DestruirTapita();
        }
    }

    private void DestruirTapita()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        // ¡AQUÍ ESTÁ LA MAGIA NUEVA!
        // Le avisamos al GameManager que acabamos de recoger una moneda
        if (GameManager.instance != null)
        {
            GameManager.instance.MonedaRecogida();
        }

        Destroy(gameObject);
    }
}