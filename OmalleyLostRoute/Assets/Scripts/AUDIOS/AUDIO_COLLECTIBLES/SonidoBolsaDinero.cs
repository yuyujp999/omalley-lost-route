
using UnityEngine;

public class SonidoBolsaDinero : MonoBehaviour
{
    public AudioSource audioBolsa;

    private void Awake()
    {
        if (audioBolsa == null)
            audioBolsa = GetComponent<AudioSource>();

        if (audioBolsa != null)
        {
            audioBolsa.playOnAwake = false;
            audioBolsa.loop = false;
            audioBolsa.spatialBlend = 0f;
        }
    }

    public void ReproducirSonido()
    {
        if (audioBolsa != null && audioBolsa.clip != null)
        {
            audioBolsa.PlayOneShot(audioBolsa.clip);
        }
    }
}
