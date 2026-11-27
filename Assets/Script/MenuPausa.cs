using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class MenuPausa : MonoBehaviour
{
    private static readonly Color Fondo = new Color32(10, 22, 39, 255);
    private static readonly Color Acento = new Color32(142, 244, 228, 255);
    private static readonly Color Texto = new Color32(233, 248, 255, 255);

    private GameManager nivel;
    private TMP_FontAsset fuente;
    private GameObject interfaz;
    private Button acceso;
    private Texture2D texturaEngranaje;
    private Sprite spriteEngranaje;
    private GameObject panel;
    private GameObject reanudar;
    private bool enPausa;
    private bool cargando;
    private float escalaAnterior;
    private bool audioPausadoAntes;

    public void Inicializar(GameManager nivelActual, TMP_FontAsset fuenteNivel)
    {
        nivel = nivelActual;
        fuente = fuenteNivel;
        CrearInterfaz();

        var hud = FindFirstObjectByType<FiltrationHud>();
        if (hud != null && hud.Reloj != null && hud.Reloj.parent is RectTransform barra)
        {
            CrearAcceso(barra, hud.Reloj);
        }
    }

    void Update()
    {
        if (nivel == null || cargando) return;

        if (acceso != null) acceso.gameObject.SetActive(nivel.PuedePausar && !enPausa);
        if (Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;

        if (enPausa)
            Reanudar();
        else
            Pausar();
    }

    private void Pausar()
    {
        if (enPausa || cargando || !nivel.PuedePausar || Time.timeScale == 0f) return;

        escalaAnterior = Time.timeScale;
        audioPausadoAntes = AudioListener.pause;
        enPausa = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (acceso != null) acceso.gameObject.SetActive(false);
        panel.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(reanudar);
    }

    private void Reanudar()
    {
        if (!enPausa) return;

        RestaurarJuego();
        panel.SetActive(false);
        if (acceso != null) acceso.gameObject.SetActive(true);
        EventSystem.current?.SetSelectedGameObject(null);
    }

    private void RestaurarJuego()
    {
        if (!enPausa) return;

        enPausa = false;
        Time.timeScale = escalaAnterior;
        AudioListener.pause = audioPausadoAntes;
    }

    private void CambiarEscena(string escena)
    {
        if (!enPausa || cargando) return;

        cargando = true;
        RestaurarJuego();
        interfaz.SetActive(false);
        if (acceso != null) acceso.gameObject.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(null);
        SceneManager.LoadScene(escena);
    }

    void OnDestroy()
    {
        RestaurarJuego();
        if (interfaz != null) Destroy(interfaz);
        if (acceso != null) Destroy(acceso.gameObject);
        if (spriteEngranaje != null) Destroy(spriteEngranaje);
        if (texturaEngranaje != null) Destroy(texturaEngranaje);
    }

    private void CrearAcceso(RectTransform barra, RectTransform reloj)
    {
        // Reparte el espacio dentro del recuadro existente del temporizador.
        if (barra.Find("TIEMPO") is RectTransform etiqueta)
        {
            etiqueta.anchoredPosition = new Vector2(-42, 0);
            etiqueta.sizeDelta = new Vector2(46, etiqueta.sizeDelta.y);
        }
        reloj.anchoredPosition = new Vector2(9, 0);
        reloj.sizeDelta = new Vector2(50, reloj.sizeDelta.y);

        Image imagen = CrearImagen(barra, "Opciones de pausa", Color.white);
        RectTransform posicion = imagen.rectTransform;
        posicion.anchorMin = posicion.anchorMax = new Vector2(1, 0.5f);
        posicion.anchoredPosition = new Vector2(-16, 0);
        posicion.sizeDelta = new Vector2(28, 28);
        imagen.sprite = CrearEngranaje();

        acceso = imagen.gameObject.AddComponent<Button>();
        acceso.targetGraphic = imagen;
        acceso.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colores = acceso.colors;
        colores.normalColor = new Color32(165, 224, 230, 255);
        colores.highlightedColor = Color.white;
        colores.pressedColor = Acento;
        acceso.colors = colores;
        acceso.onClick.AddListener(Pausar);
        acceso.gameObject.SetActive(false);
    }

    private Sprite CrearEngranaje()
    {
        string[] filas =
        {
            ".....######.....",
            "...##......##...",
            "..#....++....#..",
            ".#..+..++..+..#.",
            ".#.++++++++++.#.",
            "#...++++++++...#",
            "#...++....++...#",
            "#.++++....++++.#",
            "#.++++....++++.#",
            "#...++....++...#",
            "#...++++++++...#",
            ".#.++++++++++.#.",
            ".#..+..++..+..#.",
            "..#....++....#..",
            "...##......##...",
            ".....######....."
        };

        const int lado = 16;
        var pixeles = new Color32[lado * lado];
        Color32 contorno = new Color32(69, 150, 168, 255);
        Color32 fondo = new Color32(21, 48, 68, 255);
        Color32 engranaje = Color.white;
        for (int y = 0; y < lado; y++)
        {
            int borde = filas[y].IndexOf('#');
            for (int x = borde; x < lado - borde; x++)
            {
                pixeles[(lado - 1 - y) * lado + x] = filas[y][x] switch
                {
                    '#' => contorno,
                    '+' => engranaje,
                    _ => fondo
                };
            }
        }

        texturaEngranaje = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texturaEngranaje.SetPixels32(pixeles);
        texturaEngranaje.Apply(false, true);
        spriteEngranaje = Sprite.Create(texturaEngranaje, new Rect(0, 0, lado, lado),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        return spriteEngranaje;
    }

    private void CrearInterfaz()
    {
        interfaz = new GameObject("Interfaz de pausa", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = interfaz.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;

        var escala = interfaz.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(960, 540);
        escala.matchWidthOrHeight = 0.5f;

        Image sombra = CrearImagen(interfaz.transform, "Fondo de pausa", new Color32(3, 9, 19, 138));
        AjustarAlPadre(sombra.rectTransform);
        panel = sombra.gameObject;

        Image tarjeta = CrearImagen(panel.transform, "Panel", Fondo);
        Colocar(tarjeta.rectTransform, 0, 400, 336);
        Image borde = CrearImagen(tarjeta.transform, "Borde superior", Acento);
        Colocar(borde.rectTransform, 166, 400, 4);
        borde.raycastTarget = false;

        var titulo = CrearTexto(tarjeta.transform, "EN PAUSA", 32, Acento);
        Colocar(titulo.rectTransform, 124, 350, 42);

        reanudar = AgregarOpcion(tarjeta.transform, "REANUDAR", 68, Reanudar).gameObject;
        AgregarOpcion(tarjeta.transform, "REINICIAR NIVEL", 13,
            () => CambiarEscena(nivel.gameObject.scene.name));
        AgregarOpcion(tarjeta.transform, "VOLVER AL MENÚ", -42, () => CambiarEscena("MenuPrincipal"));

        AgregarOpcion(tarjeta.transform, "SALIR DEL JUEGO", -97, Application.Quit);

        var ayuda = CrearTexto(tarjeta.transform, "ESC para continuar", 15, Texto);
        Colocar(ayuda.rectTransform, -143, 350, 24);
        panel.SetActive(false);
    }

    private Button AgregarOpcion(Transform padre, string texto, float y, UnityEngine.Events.UnityAction accion)
    {
        Button boton = CrearBoton(padre, texto, 22, accion);
        Colocar((RectTransform)boton.transform, y, 326, 44);
        return boton;
    }

    private Button CrearBoton(Transform padre, string texto, float tamano, UnityEngine.Events.UnityAction accion)
    {
        Image imagen = CrearImagen(padre, texto, Color.white);
        Button boton = imagen.gameObject.AddComponent<Button>();
        boton.targetGraphic = imagen;

        ColorBlock colores = boton.colors;
        colores.normalColor = new Color32(22, 49, 68, 255);
        colores.highlightedColor = new Color32(40, 95, 111, 255);
        colores.selectedColor = colores.highlightedColor;
        colores.pressedColor = new Color32(30, 74, 89, 255);
        boton.colors = colores;
        boton.onClick.AddListener(accion);

        AjustarAlPadre(CrearTexto(imagen.transform, texto, tamano, Texto).rectTransform);
        return boton;
    }

    private static Image CrearImagen(Transform padre, string nombre, Color color)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        objeto.transform.SetParent(padre, false);
        var imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        return imagen;
    }

    private TextMeshProUGUI CrearTexto(Transform padre, string texto, float tamano, Color color)
    {
        var objeto = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(padre, false);
        var etiqueta = objeto.GetComponent<TextMeshProUGUI>();
        if (fuente != null) etiqueta.font = fuente;
        etiqueta.text = texto;
        etiqueta.fontSize = tamano;
        etiqueta.color = color;
        etiqueta.alignment = TextAlignmentOptions.Center;
        etiqueta.raycastTarget = false;
        return etiqueta;
    }

    private static void Colocar(RectTransform rect, float y, float ancho, float alto)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, y);
        rect.sizeDelta = new Vector2(ancho, alto);
    }

    private static void AjustarAlPadre(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
