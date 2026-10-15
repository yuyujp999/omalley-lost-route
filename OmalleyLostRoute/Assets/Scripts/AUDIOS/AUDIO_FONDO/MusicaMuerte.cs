using UnityEngine;

public class MusicaMuerte : MonoBehaviour
{
private AudioSource audioSource;

private void Awake()
{
    audioSource = GetComponent<AudioSource>();

    if (audioSource == null)
    {
        Debug.LogError("Falta el AudioSource en MusicaMuerte.");
        return;
    }

    audioSource.playOnAwake = false;
}

public void Reproducir()
{
    if (audioSource == null)
        return;

    audioSource.Play();
}

}