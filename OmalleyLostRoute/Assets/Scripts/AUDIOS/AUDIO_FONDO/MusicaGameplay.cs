
using UnityEngine;

public class MusicaGameplay : MonoBehaviour
{
    public AudioSource musicaFondo;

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
            musicaFondo.Play();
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
        if (musicaFondo != null) musicaFondo.volume = 0.3f * ConfiguracionAudio.Musica;
    }

    private void OnDisable() { ConfiguracionAudio.Cambio -= AplicarVolumen; }

    public void DetenerMusica()
    {
        if (musicaFondo != null && musicaFondo.isPlaying)
        {
            musicaFondo.Stop();
        }
    }
}
