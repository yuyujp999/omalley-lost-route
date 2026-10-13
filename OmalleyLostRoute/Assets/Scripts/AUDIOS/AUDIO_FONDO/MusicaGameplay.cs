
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
            musicaFondo.volume = 0.3f;
            musicaFondo.Play();
        }
        else
        {
            Debug.LogError("No hay un AudioSource asignado a MusicaGameplay.");
        }
    }

    public void DetenerMusica()
    {
        if (musicaFondo != null && musicaFondo.isPlaying)
        {
            musicaFondo.Stop();
        }
    }
}
