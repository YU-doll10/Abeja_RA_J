using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Muestra las opciones que aparecen al completar un nivel.</summary>
public class NivelCompletadoUI : MonoBehaviour
{
    private static NivelCompletadoUI instancia;
    private int indiceNivel = -1;
    private GUIStyle titulo;
    private GUIStyle texto;
    private GUIStyle boton;

    public static void Mostrar(int indice)
    {
        if (instancia == null)
            instancia = new GameObject("NivelCompletadoUI").AddComponent<NivelCompletadoUI>();
        instancia.indiceNivel = indice;
        Time.timeScale = 0f;
    }

    private void Awake()
    {
        // Hide level canvases so their HUD/status text cannot draw over this notice.
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas canvas in canvases)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) canvas.enabled = false;
        }
    }

    private void OnGUI()
    {
        if (indiceNivel < 0) return;
        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        float ancho = Mathf.Min(700f * escala, Screen.width - 24f);
        float alto = Mathf.Min(410f * escala, Screen.height - 24f);
        float u = Mathf.Min(escala, ancho / 700f, alto / 410f);
        CrearEstilos(u);
        int profundidadAnterior = GUI.depth;
        GUI.depth = -1000;
        Color colorAnterior = GUI.color;
        GUI.color = new Color(0f, 0.015f, 0.06f, 0.82f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = colorAnterior;

        Rect panel = new Rect((Screen.width - ancho) * .5f, (Screen.height - alto) * .5f, ancho, alto);
        GUI.color = new Color(.015f, .07f, .19f, .98f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = colorAnterior;

        GUI.Label(new Rect(panel.x + 34f * u, panel.y + 32f * u, panel.width - 68f * u, 62f * u), "¡NIVEL COMPLETADO!", titulo);
        string siguiente = ProgresoNiveles.NombreNivel(indiceNivel + 1);
        string mensaje = siguiente.Length > 0
            ? "Recogiste todas las flores. Se desbloqueó " + siguiente + "."
            : "Recogiste todas las flores y completaste la campaña.";
        GUI.Label(new Rect(panel.x + 50f * u, panel.y + 104f * u, panel.width - 100f * u, 66f * u), mensaje, texto);

        float botonX = panel.x + 54f * u;
        float botonAncho = panel.width - 108f * u;
        float botonAlto = 56f * u;
        float botonY = panel.y + panel.height - (siguiente.Length > 0 ? 140f : 72f) * u;
        if (siguiente.Length > 0 && GUI.Button(new Rect(botonX, botonY, botonAncho, botonAlto), "JUGAR SIGUIENTE: " + siguiente, boton))
            CargarEscena(ProgresoNiveles.EscenaSiguiente(indiceNivel));
        if (GUI.Button(new Rect(botonX, panel.y + panel.height - 72f * u, botonAncho, botonAlto), "VOLVER AL MENÚ", boton))
            CargarEscena("MenuPrincipal");

        GUI.depth = profundidadAnterior;
    }

    private static void CargarEscena(string escena)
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
            texto = new GUIStyle(GUI.skin.label)
            {
                font = fuente, alignment = TextAnchor.MiddleCenter,
                wordWrap = true, normal = { textColor = new Color32(220, 235, 255, 255) }
            };
            boton = new GUIStyle(GUI.skin.button)
            {
                font = fuente, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(0, 85, 190, 255), background = Texture2D.whiteTexture },
                hover = { textColor = new Color32(0, 85, 190, 255), background = Texture2D.whiteTexture },
                active = { textColor = new Color32(0, 85, 190, 255), background = Texture2D.whiteTexture }
            };
        }

        titulo.fontSize = Mathf.Max(14, Mathf.RoundToInt(28f * unidad));
        texto.fontSize = Mathf.Max(11, Mathf.RoundToInt(17f * unidad));
        boton.fontSize = Mathf.Max(11, Mathf.RoundToInt(16f * unidad));
    }

    private void OnDisable() { Time.timeScale = 1f; }
    private void OnDestroy() { if (instancia == this) instancia = null; }
}
