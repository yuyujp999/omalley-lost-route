using UnityEngine;

public class FondoInfinito : MonoBehaviour
{
    [Header("Fondo que se repetirÃ¡")]
    [SerializeField] private SpriteRenderer fondoOriginal;

    [Header("CÃ¡mara")]
    [SerializeField] private Camera camara;

    [Header("Cantidad de fondos")]
    [SerializeField] private int cantidadFondos = 3;

    [Header("Ajuste para eliminar lÃ­neas")]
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

        // Si no asignaste cÃ¡mara, buscar la cÃ¡mara principal
        if (camara == null)
        {
            camara = Camera.main;
        }

#if UNITY_ANDROID
        PrepararCoberturaAndroid();
#endif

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

            // Colocar cada fondo inmediatamente despuÃ©s del anterior
            float ancho = fondoOriginal.bounds.size.x;

            Vector3 posicion = fondoOriginal.transform.position;

            posicion.x += (ancho - solapamiento) * i;

            fondos[i].transform.position = posicion;
        }
    }

#if UNITY_ANDROID
    private void PrepararCoberturaAndroid()
    {
        if (camara == null || !camara.orthographic) return;
        Bounds limites = fondoOriginal.bounds;
        if (limites.extents.y <= 0f || limites.size.x <= 0f) return;
        // Ampliar uniformemente solo el fondo decorativo si no cubre la altura
        // visible. No cambiar la camara, el terreno ni el limite del jugador.
        float mitadAltura = camara.orthographicSize;
        float yInicial = camara.transform.position.y;
        CameraFollow seguimiento = camara.GetComponent<CameraFollow>();
        float yFinal = seguimiento != null && seguimiento.lockY ? seguimiento.fixedY : yInicial;
        float inferior = Mathf.Min(yInicial, yFinal) - mitadAltura;
        float superior = Mathf.Max(yInicial, yFinal) + mitadAltura;
        float factor = Mathf.Max(1f, Mathf.Max(superior - limites.center.y,
            limites.center.y - inferior) / limites.extents.y);
        Vector3 centro = limites.center;
        fondoOriginal.transform.localScale = Vector3.Scale(fondoOriginal.transform.localScale,
            new Vector3(factor, factor, 1f));
        fondoOriginal.transform.position += centro - fondoOriginal.bounds.center;
        float izquierda = camara.transform.position.x - mitadAltura * camara.aspect;
        // Las copias se crearan hacia la derecha. Cubrir tambien el arranque,
        // que el reciclaje original solo atiende una vez que se avanza.
        float desplazamiento = Mathf.Min(0f, izquierda - fondoOriginal.bounds.min.x);
        fondoOriginal.transform.position += Vector3.right * desplazamiento;
        cantidadFondos = Mathf.Max(cantidadFondos,
            Mathf.CeilToInt(2f * mitadAltura * camara.aspect /
                Mathf.Max(0.01f, fondoOriginal.bounds.size.x - solapamiento)) + 2);
    }
#endif

    void Update()
    {
        if (camara == null || fondos == null)
            return;

        // Borde izquierdo de la cÃ¡mara
        float limiteIzquierdo =
            camara.transform.position.x -
            camara.orthographicSize * camara.aspect;

        // Revisar todos los fondos
        for (int i = 0; i < fondos.Length; i++)
        {
            float bordeDerecho = fondos[i].bounds.max.x;

            // Si el fondo ya quedÃ³ completamente atrÃ¡s
            // de la cÃ¡mara, mandarlo al final
            if (bordeDerecho < limiteIzquierdo)
            {
                MoverAlFinal(fondos[i]);
            }
        }
    }

    void MoverAlFinal(SpriteRenderer fondo)
    {
        // Buscar el fondo que estÃ¡ mÃ¡s a la derecha
        float posicionDerecha = fondos[0].bounds.max.x;

        for (int i = 1; i < fondos.Length; i++)
        {
            if (fondos[i].bounds.max.x > posicionDerecha)
            {
                posicionDerecha = fondos[i].bounds.max.x;
            }
        }

        // Mover el fondo detrÃ¡s del Ãºltimo
        Vector3 nuevaPosicion = fondo.transform.position;

        nuevaPosicion.x =
            posicionDerecha +
            fondo.bounds.extents.x -
            solapamiento;

        fondo.transform.position = nuevaPosicion;
    }

}
