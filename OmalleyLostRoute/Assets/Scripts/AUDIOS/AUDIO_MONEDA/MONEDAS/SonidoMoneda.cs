
using UnityEngine;

public class SonidoMoneda : MonoBehaviour
{
    [Header("AUDIO")]
    public AudioSource audioMoneda;

    [Header("FRAGMENTO DEL AUDIO")]
    [Min(0f)]
    public float inicio = 0f;

    [Min(0.01f)]
    public float duracion = 1f;

    private AudioClip fragmento;

    private void Awake()
    {
        if (audioMoneda == null)
            audioMoneda = GetComponent<AudioSource>();

        if (audioMoneda == null)
        {
            Debug.LogError(
                "SonidoMoneda necesita un AudioSource."
            );
            return;
        }

        audioMoneda.playOnAwake = false;
        audioMoneda.loop = false;
        audioMoneda.spatialBlend = 0f;

        CrearFragmento();
    }

    private void CrearFragmento()
    {
        if (audioMoneda == null || audioMoneda.clip == null)
        {
            Debug.LogError(
                "Asigna el audio de la moneda en Audio Clip."
            );
            return;
        }

        AudioClip original = audioMoneda.clip;

        int frecuencia = original.frequency;
        int muestrasInicio = Mathf.FloorToInt(inicio * frecuencia);
        int cantidadMuestras = Mathf.Min(
            Mathf.FloorToInt(duracion * frecuencia),
            original.samples - muestrasInicio
        );

        if (muestrasInicio < 0 ||
            muestrasInicio >= original.samples ||
            cantidadMuestras <= 0)
        {
            Debug.LogError(
                "El inicio o la duración del fragmento no son válidos."
            );
            return;
        }

        float[] datos = new float[
            cantidadMuestras * original.channels
        ];

        if (!original.GetData(datos, muestrasInicio))
        {
            Debug.LogError(
                "No se pudieron leer los datos del audio. " +
                "Revisa la configuración de importación del clip."
            );
            return;
        }

        fragmento = AudioClip.Create(
            "FragmentoMoneda",
            cantidadMuestras,
            original.channels,
            frecuencia,
            false
        );

        fragmento.SetData(datos, 0);
    }

    public void ReproducirMoneda()
    {
        if (audioMoneda == null || fragmento == null)
            return;

        audioMoneda.PlayOneShot(fragmento);
    }
}
