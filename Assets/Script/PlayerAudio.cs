using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Componentes AudioSource Separados")]
    public AudioSource audioSourcePasos;   // AudioSource exclusivo para caminar
    public AudioSource audioSourceDisparo; // AudioSource exclusivo para disparar agua

    [Header("Clips de Sonido")]
    public AudioClip sonidoPasos;
    public AudioClip sonidoDisparoAgua;

    [Header("Ritmo de Pasos")]
    public float intervaloPasos = 0.4f;
    private float temporizadorPasos;

    void Start()
    {
        // Si no se asignan manualmente, intenta buscarlos automáticamente
        if (audioSourcePasos == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sources.Length > 0) audioSourcePasos = sources[0];
        }

        if (audioSourceDisparo == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sources.Length > 1) audioSourceDisparo = sources[1];
        }
    }

    public void ActualizarSonidoPasos(bool seEstaMoviendo)
    {
        if (seEstaMoviendo)
        {
            temporizadorPasos -= Time.deltaTime;

            if (temporizadorPasos <= 0f)
            {
                ReproducirPaso();
                temporizadorPasos = intervaloPasos;
            }
        }
        else
        {
            temporizadorPasos = 0f;
        }
    }

    void ReproducirPaso()
    {
        // Usa su propio AudioSource para los pasos
        if (audioSourcePasos != null && sonidoPasos != null)
        {
            audioSourcePasos.PlayOneShot(sonidoPasos);
        }
    }

    public void ReproducirSonidoDisparo()
    {
        // Usa su propio AudioSource exclusivo para el disparo de agua
        if (audioSourceDisparo != null && sonidoDisparoAgua != null)
        {
            audioSourceDisparo.PlayOneShot(sonidoDisparoAgua);
        }
    }
}