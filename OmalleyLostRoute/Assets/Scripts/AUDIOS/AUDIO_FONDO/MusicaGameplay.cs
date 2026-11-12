
using UnityEngine;

public class MusicaGameplay : MonoBehaviour
{
    public AudioSource musicaFondo;
    private float factorSalidaMeta = 1f;

    private void Start()
    {
        if (musicaFondo == null)
        {
            musicaFondo = GetComponent<AudioSource>();
        }

        if (musicaFondo != null)
        {
            musicaFondo.loop = true;
            AplicarVolumen();
            if (factorSalidaMeta > 0f) musicaFondo.Play();
        }
        else
        {
            Debug.LogError("No hay un AudioSource asignado a MusicaGameplay.");
        }
    }

    private void OnEnable()
    {
        if (musicaFondo == null) musicaFondo = GetComponent<AudioSource>();
        ConfiguracionAudio.Cambio += AplicarVolumen;
        AplicarVolumen();
    }

    private void AplicarVolumen()
    {
        if (musicaFondo != null) musicaFondo.volume = 0.14f * ConfiguracionAudio.Musica * factorSalidaMeta;
    }

    private void OnDisable() { ConfiguracionAudio.Cambio -= AplicarVolumen; }

    // Solo la llegada modifica este factor; los ajustes de musica siguen funcionando.
    public void AplicarSalidaMeta(float factor)
    {
        factorSalidaMeta = Mathf.Clamp01(factor);
        AplicarVolumen();
    }

    public void DetenerMusica()
    {
        if (musicaFondo != null && musicaFondo.isPlaying)
        {
            musicaFondo.Stop();
        }
    }
}
