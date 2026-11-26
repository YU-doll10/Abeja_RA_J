using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Guarda y consulta el progreso de la campaña.</summary>
public static class ProgresoNiveles
{
    private const string ClaveNivelesDesbloqueados = "AbejaRA.NivelesDesbloqueados";
    private static readonly string[] escenas =
    {
        "TerrenoYU", "jose1", "Terreno YU + dificil", "tercerniv", "YULI Scene"
    };
    private static readonly string[] nombres =
    {
        "TerrenoYU", "jose1", "Terreno YU + difícil", "TercerNiv", "YULI Scene"
    };

    public static int TotalNiveles => escenas.Length;
    public static int NivelesDesbloqueados => Mathf.Clamp(PlayerPrefs.GetInt(ClaveNivelesDesbloqueados, 1), 1, escenas.Length);
    public static bool EstaDesbloqueado(int indice) => indice >= 0 && indice < NivelesDesbloqueados;
    public static string NombreNivel(int indice) => indice >= 0 && indice < nombres.Length ? nombres[indice] : string.Empty;
    public static string EscenaNivel(int indice) => indice >= 0 && indice < escenas.Length ? escenas[indice] : string.Empty;
    public static string EscenaSiguiente(int indice) => EscenaNivel(indice + 1);

    public static void CompletarNivelActual()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        int indice = Array.IndexOf(escenas, escenaActual);
        if (indice < 0) return;

        int desbloqueados = Mathf.Max(NivelesDesbloqueados, Mathf.Min(escenas.Length, indice + 2));
        PlayerPrefs.SetInt(ClaveNivelesDesbloqueados, desbloqueados);
        PlayerPrefs.Save();
        NivelCompletadoUI.Mostrar(indice);
    }
}
