using UnityEngine;

public class MusicaMuerte : MonoBehaviour
{
private AudioSource audioSource;
private float volumenBase;

private void Awake()
{
    audioSource = GetComponent<AudioSource>();

    if (audioSource == null)
    {
        Debug.LogError("Falta el AudioSource en MusicaMuerte.");
        return;
    }

    volumenBase = audioSource.volume;
    audioSource.playOnAwake = false;
}

private void OnEnable()
{
    ConfiguracionAudio.Cambio += AplicarVolumen;
    AplicarVolumen();
}

private void AplicarVolumen()
{
    if (audioSource != null) audioSource.volume = volumenBase * ConfiguracionAudio.Musica;
}

private void OnDisable() { ConfiguracionAudio.Cambio -= AplicarVolumen; }

public void Reproducir()
{
    if (audioSource == null)
        return;

    audioSource.Play();
}

}