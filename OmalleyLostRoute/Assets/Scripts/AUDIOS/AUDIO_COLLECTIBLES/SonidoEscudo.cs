using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonidoEscudo : MonoBehaviour
{
    [Header("VOLUMEN DEL SONIDO")]
    [Range(0f, 1f)]
    public float volumen = 0.3f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void Reproducir()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            Debug.LogWarning(
                "SonidoEscudo: falta asignar el AudioClip al AudioSource."
            );
            return;
        }

        GameObject objetoSonido =
            new GameObject("AudioTemporalEscudo");

        AudioSource fuente =
            objetoSonido.AddComponent<AudioSource>();

        fuente.clip = audioSource.clip;
        fuente.volume = volumen;
        fuente.pitch = 1f;
        fuente.loop = false;
        fuente.spatialBlend = 0f;

        fuente.Play();

        Destroy(
            objetoSonido,
            fuente.clip.length + 0.1f
        );
    }
}