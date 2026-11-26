using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Menú de inicio y selector de niveles del juego.</summary>
public class MenuInicio : MonoBehaviour
{
    private enum Pantalla { Inicio, Niveles, Objetivo }

    private static readonly Color azul = new Color32(0, 122, 255, 255);
    private static readonly Color blanco = Color.white;
    private Pantalla pantalla = Pantalla.Inicio;
    private GUIStyle titulo;
    private GUIStyle subtitulo;
    private GUIStyle texto;
    private GUIStyle botonPrincipal;
    private GUIStyle botonSecundario;
    private GUIStyle botonNivel;
    private GUIStyle botonBloqueado;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CrearMenuEnEscenaDeInicio()
    {
        if (SceneManager.GetActiveScene().name != "MenuPrincipal") return;
        if (FindFirstObjectByType<MenuInicio>() != null) return;
        new GameObject("MenuInicio").AddComponent<MenuInicio>();
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        if (FindFirstObjectByType<Camera>() != null) return;

        GameObject camara = new GameObject("Camara_MenuPrincipal");
        camara.tag = "MainCamera";
        camara.transform.position = new Vector3(0f, 0f, -10f);
        Camera componenteCamara = camara.AddComponent<Camera>();
        componenteCamara.clearFlags = CameraClearFlags.SolidColor;
        componenteCamara.backgroundColor = azul;
        componenteCamara.nearClipPlane = 0.1f;
        componenteCamara.farClipPlane = 100f;
        camara.AddComponent<AudioListener>();
    }

    private void OnGUI()
    {
        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        float ancho = Mathf.Min(620f * escala, Screen.width - 24f);
        float altoBase = pantalla == Pantalla.Niveles ? 660f : 520f;
        float alto = Mathf.Min(altoBase * escala, Screen.height - 24f);
        float unidad = Mathf.Min(escala, alto / altoBase, ancho / 620f);
        CrearEstilos(unidad);
        Rect panel = new Rect((Screen.width - ancho) * 0.5f, (Screen.height - alto) * 0.5f, ancho, alto);

        DibujarRectangulo(new Rect(0f, 0f, Screen.width, Screen.height), azul);
        DibujarRectangulo(new Rect(0f, Screen.height * 0.78f, Screen.width, Screen.height * 0.22f), new Color(0f, 0.24f, 0.8f, 0.45f));
        DibujarRectangulo(panel, new Color(0.015f, 0.07f, 0.19f, 0.94f));
        DibujarRectangulo(new Rect(panel.x + 36f * unidad, panel.y + 28f * unidad, 54f * unidad, 5f * unidad), blanco);

        if (pantalla == Pantalla.Inicio) DibujarInicio(panel, unidad);
        else if (pantalla == Pantalla.Niveles) DibujarNiveles(panel, unidad);
        else DibujarObjetivo(panel, unidad);
    }

    private void DibujarInicio(Rect panel, float u)
    {
        GUI.Label(new Rect(panel.x + 36f * u, panel.y + 62f * u, panel.width - 72f * u, 34f * u), "INICIO", subtitulo);
        GUI.Label(new Rect(panel.x + 36f * u, panel.y + 111f * u, panel.width - 72f * u, 72f * u), "ABEJA RA", titulo);
        GUI.Label(new Rect(panel.x + 44f * u, panel.y + 202f * u, panel.width - 88f * u, 58f * u),
            "Explora cada terreno, recoge las flores y completa tu aventura.", texto);

        float botonAncho = panel.width - 88f * u;
        float botonX = panel.x + 44f * u;
        float botonY = panel.y + panel.height - 168f * u;
        if (GUI.Button(new Rect(botonX, botonY, botonAncho, 60f * u), "JUGAR", botonPrincipal)) pantalla = Pantalla.Niveles;
        if (BotonOscuro(new Rect(botonX, botonY + 76f * u, botonAncho, 54f * u), "OBJETIVO", botonSecundario)) pantalla = Pantalla.Objetivo;
    }

    private void DibujarNiveles(Rect panel, float u)
    {
        GUI.Label(new Rect(panel.x + 36f * u, panel.y + 58f * u, panel.width - 72f * u, 54f * u), "ELIGE UN NIVEL", titulo);
        GUI.Label(new Rect(panel.x + 40f * u, panel.y + 111f * u, panel.width - 80f * u, 32f * u), "Recoge todas las flores para desbloquear el siguiente.", texto);

        float botonX = panel.x + 40f * u;
        float botonAncho = panel.width - 80f * u;
        float botonAlto = 58f * u;
        float separacion = 10f * u;
        float y = panel.y + 158f * u;
        for (int i = 0; i < ProgresoNiveles.TotalNiveles; i++)
        {
            Rect rect = new Rect(botonX, y + i * (botonAlto + separacion), botonAncho, botonAlto);
            string etiqueta = (i + 1) + "   " + ProgresoNiveles.NombreNivel(i);
            if (ProgresoNiveles.EstaDesbloqueado(i))
            {
                if (BotonOscuro(rect, etiqueta, botonNivel)) IniciarNivel(i);
            }
            else
            {
                DibujarRectangulo(rect, new Color(.035f, .13f, .27f, .9f));
                GUI.Label(rect, etiqueta + "     BLOQUEADO", botonBloqueado);
            }
        }

        if (BotonOscuro(new Rect(botonX, panel.y + panel.height - 66f * u, botonAncho, 48f * u), "VOLVER", botonSecundario)) pantalla = Pantalla.Inicio;
    }

    private void DibujarObjetivo(Rect panel, float u)
    {
        GUI.Label(new Rect(panel.x + 36f * u, panel.y + 65f * u, panel.width - 72f * u, 58f * u), "OBJETIVO", titulo);
        GUI.Label(new Rect(panel.x + 48f * u, panel.y + 160f * u, panel.width - 96f * u, 150f * u),
            "Recolecta todas las flores mientras exploras el terreno y esquivas a la abeja enemiga. " +
            "Muévete con WASD o las flechas y dispara con clic izquierdo o F.", texto);

        float botonAncho = panel.width - 88f * u;
        float botonX = panel.x + 44f * u;
        if (BotonOscuro(new Rect(botonX, panel.y + panel.height - 82f * u, botonAncho, 54f * u), "VOLVER", botonSecundario)) pantalla = Pantalla.Inicio;
    }

    private void IniciarNivel(int indice)
    {
        if (!ProgresoNiveles.EstaDesbloqueado(indice)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(ProgresoNiveles.EscenaNivel(indice));
    }

    private static void DibujarRectangulo(Rect rect, Color color)
    {
        Color colorAnterior = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = colorAnterior;
    }

    private bool BotonOscuro(Rect rect, string etiqueta, GUIStyle estilo)
    {
        Color anterior = GUI.backgroundColor;
        GUI.backgroundColor = new Color32(0, 67, 151, 255);
        bool pulsado = GUI.Button(rect, etiqueta, estilo);
        GUI.backgroundColor = anterior;
        return pulsado;
    }

    private void CrearEstilos(float unidad)
    {
        if (titulo == null)
        {
            Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titulo = new GUIStyle(GUI.skin.label) { font = fuente, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = blanco } };
            subtitulo = new GUIStyle(GUI.skin.label) { font = fuente, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color32(173, 208, 255, 255) } };
            texto = new GUIStyle(GUI.skin.label) { font = fuente, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = new Color32(225, 237, 255, 255) } };

            botonPrincipal = CrearEstiloBoton(fuente, azul, FontStyle.Bold);
            botonSecundario = CrearEstiloBoton(fuente, blanco, FontStyle.Bold);
            botonNivel = CrearEstiloBoton(fuente, blanco, FontStyle.Bold);
            botonNivel.alignment = TextAnchor.MiddleLeft;
            botonNivel.padding = new RectOffset(24, 12, 8, 8);
            botonBloqueado = new GUIStyle(GUI.skin.label)
            {
                font = fuente, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(24, 12, 8, 8), normal = { textColor = new Color32(155, 177, 204, 255) }
            };
        }

        titulo.fontSize = Mathf.Max(14, Mathf.RoundToInt(36f * unidad));
        subtitulo.fontSize = Mathf.Max(10, Mathf.RoundToInt(15f * unidad));
        texto.fontSize = Mathf.Max(11, Mathf.RoundToInt(19f * unidad));
        botonPrincipal.fontSize = Mathf.Max(12, Mathf.RoundToInt(21f * unidad));
        botonSecundario.fontSize = Mathf.Max(11, Mathf.RoundToInt(18f * unidad));
        botonNivel.fontSize = Mathf.Max(11, Mathf.RoundToInt(18f * unidad));
        botonBloqueado.fontSize = Mathf.Max(10, Mathf.RoundToInt(16f * unidad));
    }

    private static GUIStyle CrearEstiloBoton(Font fuente, Color colorTexto, FontStyle fontStyle)
    {
        return new GUIStyle(GUI.skin.button)
        {
            font = fuente, fontStyle = fontStyle,
            alignment = TextAnchor.MiddleCenter,
            border = new RectOffset(12, 12, 12, 12),
            padding = new RectOffset(12, 12, 8, 8),
            normal = { textColor = colorTexto, background = Texture2D.whiteTexture },
            hover = { textColor = colorTexto, background = Texture2D.whiteTexture },
            active = { textColor = colorTexto, background = Texture2D.whiteTexture },
            focused = { textColor = colorTexto, background = Texture2D.whiteTexture }
        };
    }

    private void OnDisable() { Time.timeScale = 1f; }
}
