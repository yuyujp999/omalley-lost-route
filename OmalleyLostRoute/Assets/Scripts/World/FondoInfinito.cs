using UnityEngine;

public class FondoInfinito : MonoBehaviour
{
    [Header("Fondo que se repetirá")]
    [SerializeField] private SpriteRenderer fondoOriginal;

    [Header("Cámara")]
    [SerializeField] private Camera camara;

    [Header("Cantidad de fondos")]
    [SerializeField] private int cantidadFondos = 3;

    [Header("Ajuste para eliminar líneas")]
    [SerializeField] private float solapamiento = 0.05f;

    private SpriteRenderer[] fondos;

    void Start()
    {
        // Comprobar que existe el fondo
        if (fondoOriginal == null)
        {
            Debug.LogError("FondoInfinito: No asignaste el fondoOriginal.");
            return;
        }

        // Si no asignaste cámara, buscar la cámara principal
        if (camara == null)
        {
            camara = Camera.main;
        }

        // Crear el arreglo
        fondos = new SpriteRenderer[cantidadFondos];

        // El primer fondo es el original
        fondos[0] = fondoOriginal;

        // Crear las copias
        for (int i = 1; i < cantidadFondos; i++)
        {
            GameObject copia = Instantiate(
                fondoOriginal.gameObject,
                fondoOriginal.transform.parent
            );

            copia.name = "Fondo_" + i;

            fondos[i] = copia.GetComponent<SpriteRenderer>();

            // Colocar cada fondo inmediatamente después del anterior
            float ancho = fondoOriginal.bounds.size.x;

            Vector3 posicion = fondoOriginal.transform.position;

            posicion.x += (ancho - solapamiento) * i;

            fondos[i].transform.position = posicion;
        }
    }

    void Update()
    {
        if (camara == null || fondos == null)
            return;

        // Borde izquierdo de la cámara
        float limiteIzquierdo =
            camara.transform.position.x -
            camara.orthographicSize * camara.aspect;

        // Revisar todos los fondos
        for (int i = 0; i < fondos.Length; i++)
        {
            float bordeDerecho = fondos[i].bounds.max.x;

            // Si el fondo ya quedó completamente atrás
            // de la cámara, mandarlo al final
            if (bordeDerecho < limiteIzquierdo)
            {
                MoverAlFinal(fondos[i]);
            }
        }
    }

    void MoverAlFinal(SpriteRenderer fondo)
    {
        // Buscar el fondo que está más a la derecha
        float posicionDerecha = fondos[0].bounds.max.x;

        for (int i = 1; i < fondos.Length; i++)
        {
            if (fondos[i].bounds.max.x > posicionDerecha)
            {
                posicionDerecha = fondos[i].bounds.max.x;
            }
        }

        // Mover el fondo detrás del último
        Vector3 nuevaPosicion = fondo.transform.position;

        nuevaPosicion.x =
            posicionDerecha +
            fondo.bounds.extents.x -
            solapamiento;

        fondo.transform.position = nuevaPosicion;
    }
}