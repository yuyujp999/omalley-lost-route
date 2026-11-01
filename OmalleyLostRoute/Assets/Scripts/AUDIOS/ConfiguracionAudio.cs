using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Shared settings only; music playback remains owned by the existing scripts.
public static class ConfiguracionAudio
{
    public const float GeneralPredeterminado = 1f;
    public const float MusicaPredeterminada = 1f;
    const string ClaveGeneral = "OMalley.Audio.General";
    const string ClaveMusica = "OMalley.Audio.Musica";
    public static event Action Cambio;
    static bool cargado;
    static float general, musica;
    static readonly Dictionary<VideoPlayer, float[]> videos = new Dictionary<VideoPlayer, float[]>();
    public static float General { get { Cargar(); return general; } }
    public static float Musica { get { Cargar(); return musica; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarEstado()
    {
        SceneManager.sceneLoaded -= EscenaCargada;
        foreach (var entrada in videos)
            if (entrada.Key) entrada.Key.prepareCompleted -= VideoPreparado;
        videos.Clear();
        Cambio = null;
        cargado = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Inicializar()
    {
        Cargar();
        SceneManager.sceneLoaded -= EscenaCargada;
        SceneManager.sceneLoaded += EscenaCargada;
    }

    static float Limitar(float valor, float predeterminado)
    {
        return float.IsNaN(valor) || float.IsInfinity(valor) ? predeterminado : Mathf.Clamp01(valor);
    }

    static void Cargar()
    {
        if (cargado) return;
        general = Limitar(PlayerPrefs.GetFloat(ClaveGeneral, GeneralPredeterminado), GeneralPredeterminado);
        musica = Limitar(PlayerPrefs.GetFloat(ClaveMusica, MusicaPredeterminada), MusicaPredeterminada);
        cargado = true;
        AudioListener.volume = general;
    }

    public static void CambiarGeneral(float valor)
    {
        Cargar();
        general = Limitar(valor, GeneralPredeterminado);
        AplicarYGuardarClaves();
    }

    public static void CambiarMusica(float valor)
    {
        Cargar();
        musica = Limitar(valor, MusicaPredeterminada);
        AplicarYGuardarClaves();
    }

    public static void Restaurar()
    {
        Cargar();
        general = GeneralPredeterminado;
        musica = MusicaPredeterminada;
        AplicarYGuardarClaves();
        Guardar();
    }

    static void AplicarYGuardarClaves()
    {
        AudioListener.volume = general;
        PlayerPrefs.SetFloat(ClaveGeneral, general);
        PlayerPrefs.SetFloat(ClaveMusica, musica);
        foreach (var entrada in videos) AplicarVideo(entrada.Key, entrada.Value);
        Cambio?.Invoke();
    }

    public static void Guardar() { PlayerPrefs.Save(); }

    static void EscenaCargada(Scene escena, LoadSceneMode modo)
    {
        // Search active playback only: never enable or reuse legacy inactive objects.
        foreach (var video in UnityEngine.Object.FindObjectsByType<VideoPlayer>())
        {
            if (video.audioOutputMode != VideoAudioOutputMode.Direct || videos.ContainsKey(video)) continue;
            var volumenes = new float[video.controlledAudioTrackCount];
            for (ushort i = 0; i < volumenes.Length; i++) volumenes[i] = video.GetDirectAudioVolume(i);
            videos.Add(video, volumenes);
            video.prepareCompleted += VideoPreparado;
            AplicarVideo(video, volumenes);
        }
        // Release references to unloaded scene objects; keep additive/persistent playback.
        var eliminar = new List<VideoPlayer>();
        foreach (var entrada in videos) if (!entrada.Key) eliminar.Add(entrada.Key);
        foreach (var video in eliminar) videos.Remove(video);
    }

    static void VideoPreparado(VideoPlayer video)
    {
        if (videos.TryGetValue(video, out var volumenes)) AplicarVideo(video, volumenes);
    }

    static void AplicarVideo(VideoPlayer video, float[] volumenes)
    {
        if (!video || video.audioOutputMode != VideoAudioOutputMode.Direct) return;
        // Direct output bypasses AudioListener. Do not change playback, routing or clips.
        for (ushort i = 0; i < volumenes.Length; i++)
            video.SetDirectAudioVolume(i, volumenes[i] * general * musica);
    }
}
