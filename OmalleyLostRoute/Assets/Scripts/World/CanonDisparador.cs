
using UnityEngine;

[DisallowMultipleComponent]
public class CanonDisparador : MonoBehaviour
{
    public enum DireccionDisparo
    {
        Derecha,
        Izquierda,
        Arriba,
        Abajo
    }

    [Header("Configuracion")]
    public GameObject bolaPrefab;
    public Transform puntoDisparo;
    public float intervaloDisparo = 2f;
    public float velocidadBola = 8f;

    [Header("Direccion del disparo")]
    public DireccionDisparo direccionDisparo = DireccionDisparo.Derecha;

    [Header("Sonido de disparo")]
    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField, Range(0f, 1f)] private float volumenDisparo = 0.55f;
    private AudioSource fuenteDisparo;

    private float temporizador;

    void Awake()
    {
        if (sonidoDisparo == null) return;
        // Precargar antes del primer disparo, sin cambiar el temporizador.
        sonidoDisparo.LoadAudioData();
        fuenteDisparo = GetComponent<AudioSource>();
        if (fuenteDisparo == null) fuenteDisparo = gameObject.AddComponent<AudioSource>();
        fuenteDisparo.playOnAwake = false;
        fuenteDisparo.loop = false;
        fuenteDisparo.volume = 1f;
        fuenteDisparo.spatialBlend = 1f;
        fuenteDisparo.dopplerLevel = 0f;
        fuenteDisparo.rolloffMode = AudioRolloffMode.Linear;
        fuenteDisparo.minDistance = 5f;
        fuenteDisparo.maxDistance = 25f;
    }

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= intervaloDisparo)
        {
            Disparar();
            temporizador = 0f;
        }
    }

    void Disparar()
    {
        if (bolaPrefab == null || puntoDisparo == null)
            return;

        GameObject bola = Instantiate(
            bolaPrefab,
            puntoDisparo.position,
            Quaternion.identity
        );

        // Una sola solicitud en el mismo frame en que aparece el proyectil.
        // PlayOneShot permite que la cola del disparo anterior termine.
        if (fuenteDisparo != null && sonidoDisparo != null)
            fuenteDisparo.PlayOneShot(sonidoDisparo, volumenDisparo);

        Rigidbody2D rb = bola.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            Vector2 direccion = Vector2.right;

            switch (direccionDisparo)
            {
                case DireccionDisparo.Derecha:
                    direccion = Vector2.right;
                    break;

                case DireccionDisparo.Izquierda:
                    direccion = Vector2.left;
                    break;

                case DireccionDisparo.Arriba:
                    direccion = Vector2.up;
                    break;

                case DireccionDisparo.Abajo:
                    direccion = Vector2.down;
                    break;
            }

            rb.linearVelocity = direccion * velocidadBola;
        }

        Destroy(bola, 5f);
    }
}
