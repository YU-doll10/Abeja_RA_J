using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Opciones comunes que aparecen cuando se pierde un nivel.</summary>
public class GameOverUI : MonoBehaviour
{
    private static GameOverUI instancia;
    private string motivo = "Se terminó la partida.";
    private GUIStyle titulo;
    private GUIStyle detalle;
    private GUIStyle boton;
    public static bool IsVisible => instancia != null;

    public static void Mostrar(string mensaje)
    {
        if (instancia == null)
            instancia = new GameObject("GameOverUI").AddComponent<GameOverUI>();
        instancia.motivo = string.IsNullOrWhiteSpace(mensaje) ? "Se terminó la partida." : mensaje;
        Time.timeScale = 0f;
    }

    private void Awake()
    {
        // The level HUD uses screen-space canvases, which render over IMGUI.
        // Hide them so their game-over text cannot overlap this modal.
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas canvas in canvases)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) canvas.enabled = false;
        }
    }

    private void OnGUI()
    {
        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        float ancho = Mathf.Min(700f * escala, Screen.width - 24f);
        float alto = Mathf.Min(410f * escala, Screen.height - 24f);
        float u = Mathf.Min(escala, ancho / 700f, alto / 410f);
        CrearEstilos(u);
        int profundidadAnterior = GUI.depth;
        GUI.depth = -1000;
        Color colorAnterior = GUI.color;
        GUI.color = new Color(0f, 0.01f, 0.04f, 0.82f);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = colorAnterior;

        Rect panel = new Rect((Screen.width - ancho) * 0.5f, (Screen.height - alto) * 0.5f, ancho, alto);
        GUI.color = new Color(0.025f, 0.075f, 0.17f, 0.98f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = colorAnterior;

        GUI.Label(new Rect(panel.x + 34f * u, panel.y + 32f * u, panel.width - 68f * u, 62f * u), "FIN DE LA PARTIDA", titulo);
        GUI.Label(new Rect(panel.x + 50f * u, panel.y + 104f * u, panel.width - 100f * u, 66f * u), motivo, detalle);

        float botonX = panel.x + 54f * u;
        float botonAncho = panel.width - 108f * u;
        float botonAlto = 56f * u;
        Color fondoAnterior = GUI.backgroundColor;
        GUI.backgroundColor = new Color32(0, 76, 165, 255);
        bool regresar = GUI.Button(new Rect(botonX, panel.y + panel.height - 140f * u, botonAncho, botonAlto), "REGRESAR", boton);
        bool reintentar = GUI.Button(new Rect(botonX, panel.y + panel.height - 72f * u, botonAncho, botonAlto), "INTENTAR DE NUEVO", boton);
        GUI.backgroundColor = fondoAnterior;

        if (regresar) Cargar("MenuPrincipal");
        else if (reintentar) Cargar(SceneManager.GetActiveScene().name);
        GUI.depth = profundidadAnterior;
    }

    private static void Cargar(string escena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
    }

    private void CrearEstilos(float unidad)
    {
        if (titulo == null)
        {
            Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titulo = new GUIStyle(GUI.skin.label)
            {
                font = fuente, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter, wordWrap = false,
                normal = { textColor = Color.white }
            };
            detalle = new GUIStyle(GUI.skin.label)
            {
                font = fuente, alignment = TextAnchor.MiddleCenter,
                wordWrap = true, normal = { textColor = new Color32(220, 235, 255, 255) }
            };
            boton = new GUIStyle(GUI.skin.button)
            {
                font = fuente, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.white, background = Texture2D.whiteTexture },
                hover = { textColor = Color.white, background = Texture2D.whiteTexture },
                active = { textColor = Color.white, background = Texture2D.whiteTexture }
            };
        }

        titulo.fontSize = Mathf.Max(14, Mathf.RoundToInt(28f * unidad));
        detalle.fontSize = Mathf.Max(11, Mathf.RoundToInt(17f * unidad));
        boton.fontSize = Mathf.Max(11, Mathf.RoundToInt(16f * unidad));
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
        Time.timeScale = 1f;
    }
}
