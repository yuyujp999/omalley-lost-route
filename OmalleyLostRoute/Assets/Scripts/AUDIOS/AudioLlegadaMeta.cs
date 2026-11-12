using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Vida independiente de la bandera y del panel que pausa el juego.
public sealed class AudioLlegadaMeta : MonoBehaviour
{
    private static AudioLlegadaMeta activo;
    private AudioSource fuente;
    private float volumenBase;

    public static void Reproducir(AudioClip clip, float volumen, Scene isla)
    {
        if (clip == null || activo != null) return;

        var objeto = new GameObject("AudioLlegadaMeta");
        activo = objeto.AddComponent<AudioLlegadaMeta>();
        DontDestroyOnLoad(objeto);
        activo.volumenBase = volumen;
        activo.fuente = objeto.AddComponent<AudioSource>();
        activo.fuente.playOnAwake = false;
        activo.fuente.loop = false;
        activo.fuente.spatialBlend = 0f;
        activo.fuente.dopplerLevel = 0f;
        activo.fuente.ignoreListenerPause = true;
        activo.fuente.clip = clip;
        activo.AplicarVolumen();
        ConfiguracionAudio.Cambio += activo.AplicarVolumen;
        SceneManager.sceneLoaded += activo.EscenaCargada;
        activo.StartCoroutine(activo.Transicion(isla));
    }

    private IEnumerator Transicion(Scene isla)
    {
        var musicas = Object.FindObjectsByType<MusicaGameplay>();
        const float duracionSalida = 0.15f;
        float tiempo = 0f;
        while (tiempo < duracionSalida)
        {
            float factor = 1f - Mathf.Clamp01(tiempo / duracionSalida);
            foreach (var musica in musicas)
                if (musica != null && musica.gameObject.scene == isla)
                    musica.AplicarSalidaMeta(factor);
            tiempo += Time.unscaledDeltaTime;
            yield return null;
        }

        foreach (var musica in musicas)
        {
            if (musica == null || musica.gameObject.scene != isla) continue;
            musica.AplicarSalidaMeta(0f);
            musica.DetenerMusica();
        }

        // No se mezcla con la musica de la isla: comienza despues de detenerla.
        fuente.Play();
        // Audio y limpieza no dependen de Time.timeScale del panel final.
        yield return new WaitForSecondsRealtime(fuente.clip.length + 0.1f);
        Destroy(gameObject);
    }

    private void AplicarVolumen()
    {
        if (fuente != null)
            fuente.volume = volumenBase * ConfiguracionAudio.Musica;
    }

    private void EscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Additive) return;
        // Conservar la cola en la carga y el final; nunca en una nueva partida.
        if (escena.name == "PantallaCarga" || escena.name == "CinematicaFinal") return;
        StopAllCoroutines();
        if (fuente != null) fuente.Stop();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        ConfiguracionAudio.Cambio -= AplicarVolumen;
        SceneManager.sceneLoaded -= EscenaCargada;
        if (activo == this) activo = null;
    }
}
