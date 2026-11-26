using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Cuenta todas las flores de los niveles que usan FlorRecolectable.</summary>
public class ProgresoFloresNivel : MonoBehaviour
{
    private static ProgresoFloresNivel instancia;
    private int totalFlores;
    private int floresRecogidas;
    private bool completado;

    public static bool EsNivelContado
    {
        get
        {
            string escena = SceneManager.GetActiveScene().name;
            return escena == "jose1" || escena == "tercerniv";
        }
    }

    public static int FloresPendientes
    {
        get
        {
            if (instancia != null && instancia.totalFlores > 0)
                return Mathf.Max(0, instancia.totalFlores - instancia.floresRecogidas);
            return FindObjectsByType<FlorRecolectable>(FindObjectsSortMode.None).Length;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void PrepararConteo()
    {
        // El juego inicia en el menú, así que AfterSceneLoad por sí solo no
        // vuelve a ejecutarse al entrar a un nivel. Escuchar cada carga permite
        // iniciar el contador también después de seleccionar un nivel.
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        ConfigurarParaEscena(SceneManager.GetActiveScene().name);
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        ConfigurarParaEscena(escena.name);
    }

    private static void ConfigurarParaEscena(string nombreEscena)
    {
        if (instancia != null)
        {
            Destroy(instancia.gameObject);
            instancia = null;
        }

        if (nombreEscena != "jose1" && nombreEscena != "tercerniv") return;
        instancia = new GameObject("ProgresoFloresNivel").AddComponent<ProgresoFloresNivel>();
    }

    private void Start()
    {
        totalFlores = FindObjectsByType<FlorRecolectable>(FindObjectsSortMode.None).Length;
        if (totalFlores == 0)
            Debug.LogWarning("No se encontraron flores recolectables para contar en " + SceneManager.GetActiveScene().name + ".", this);
    }

    public static void RegistrarFlorRecogida()
    {
        if (instancia == null || instancia.completado || instancia.totalFlores <= 0) return;
        instancia.floresRecogidas++;
        if (instancia.floresRecogidas >= instancia.totalFlores)
        {
            instancia.completado = true;
            ProgresoNiveles.CompletarNivelActual();
        }
    }

    private void OnDestroy() { if (instancia == this) instancia = null; }
}
