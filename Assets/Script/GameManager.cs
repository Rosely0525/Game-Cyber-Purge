using System.Collections;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Configuración del Nivel")]
    public string nombreSiguienteNivel = "Victoria";

    [SerializeField] private CoinLight luzMonedas;

    [SerializeField, Min(0)] private int limiteSegundos;

    [Header("Misión del nivel")]
    [SerializeField] private GameObject panelMision;
    [SerializeField] private GameObject botonComenzar;
    [SerializeField] private TMP_Text objetivosMision;
    [SerializeField] private string objetoSingular = "objeto";
    [SerializeField] private string objetoPlural = "objetos";

    private bool esperandoInicio;
    private float escalaAnterior;
    private PlayerHealth jugador;
    private double finDelTiempo;
    private float tiempoRestante;
    private bool completado;

    public int MonedasRestantes { get; private set; }
    public int EnemigosRestantes { get; private set; }
    public int SegundosRestantes => Mathf.CeilToInt(tiempoRestante);
    public bool PuedePausar => !esperandoInicio && !completado && jugador != null && jugador.currentHealth > 0;

    void Awake()
    {
        instance = this;
        if (panelMision == null) return;

        esperandoInicio = true;
        escalaAnterior = Time.timeScale;
        Time.timeScale = 0f;
        panelMision.SetActive(true);
    }

    void Start()
    {
        jugador = FindFirstObjectByType<PlayerHealth>();
        gameObject.AddComponent<MenuPausa>().Inicializar(this, objetivosMision != null ? objetivosMision.font : null);
        tiempoRestante = limiteSegundos;
        MonedasRestantes = GameObject.FindGameObjectsWithTag("Moneda").Length;
        EnemigosRestantes = FindObjectsByType<VirusEnemy>(FindObjectsSortMode.None).Length
            + FindObjectsByType<SentinelEnemy>(FindObjectsSortMode.None).Length;

        if (!esperandoInicio)
        {
            finDelTiempo = Time.timeAsDouble + limiteSegundos;
            return;
        }

        string objeto = MonedasRestantes == 1 ? objetoSingular : objetoPlural;
        objetivosMision.text = $"Elimina a todos los enemigos ({EnemigosRestantes})\n"
            + $"y recolecta {MonedasRestantes} {objeto}.";
        EventSystem.current?.SetSelectedGameObject(botonComenzar);
    }

    public void ComenzarNivel()
    {
        if (!esperandoInicio) return;

        RestaurarTiempo();
        finDelTiempo = Time.timeAsDouble + limiteSegundos;
        panelMision.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    private void RestaurarTiempo()
    {
        if (!esperandoInicio) return;

        esperandoInicio = false;
        Time.timeScale = escalaAnterior;
    }

    void OnDestroy()
    {
        RestaurarTiempo();
        if (instance == this) instance = null;
    }

    void Update()
    {
        if (!PuedePausar || Time.timeScale == 0f) return;
        TiempoAgotado();
    }

    private bool TiempoAgotado()
    {
        if (limiteSegundos <= 0) return false;

        tiempoRestante = (float)System.Math.Max(0d, finDelTiempo - Time.timeAsDouble);
        if (tiempoRestante > 0f) return false;

        if (jugador != null) jugador.AgotarTiempo();
        return true;
    }

    public void MonedaRecogida()
    {
        if (esperandoInicio || MonedasRestantes <= 0) return;

        MonedasRestantes--;
        if (luzMonedas != null) luzMonedas.Reveal();
        IntentarAvanzar();
    }

    public void EnemigoEliminado()
    {
        if (esperandoInicio) return;
        if (EnemigosRestantes > 0) EnemigosRestantes--;
        IntentarAvanzar();
    }

    private void IntentarAvanzar()
    {
        if (completado || MonedasRestantes != 0 || EnemigosRestantes != 0) return;
        if (jugador != null && jugador.currentHealth <= 0) return;
        if (TiempoAgotado()) return;

        completado = true;
        float espera = luzMonedas == null ? 0f : luzMonedas.RevealTimeRemaining;
        if (espera > 0f)
        {
            StartCoroutine(CargarDespuesDeLaLuz(espera));
            return;
        }

        SceneManager.LoadScene(nombreSiguienteNivel);
    }

    private IEnumerator CargarDespuesDeLaLuz(float espera)
    {
        yield return new WaitForSeconds(espera);
        if (jugador == null || jugador.currentHealth > 0)
        {
            SceneManager.LoadScene(nombreSiguienteNivel);
        }
    }
}
