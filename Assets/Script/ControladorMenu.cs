using UnityEngine;
using UnityEngine.SceneManagement; // Importante para cambiar de escena

public class ControladorMenu : MonoBehaviour
{
    // Carga la escena del Nivel 1
    public void CargarNivel1()
    {
        SceneManager.LoadScene("Nivel1");
    }

    // Carga la escena del Nivel 2
    public void CargarNivel2()
    {
        SceneManager.LoadScene("Nivel2");
    }

    // Carga la escena del Menú Principal (para el botón Reiniciar en la pantalla de Victoria)
    public void RegresarAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    // Cierra la aplicación
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}