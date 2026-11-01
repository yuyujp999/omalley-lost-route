using UnityEngine;
using UnityEngine.Tilemaps;

public class PezSalta : MonoBehaviour
{
    // =========================================================
    // SALTO
    // =========================================================

    [Header("SALTO")]
    public float alturaSalto = 2.5f;
    public float duracionSubida = 0.9f;
    public float duracionBajada = 1.0f;

    // =========================================================
    // ESPERA EN EL AGUA
    // =========================================================

    [Header("ESPERA EN EL AGUA")]
    public float tiempoEnAgua = 1.5f;

    // =========================================================
    // ORDEN DE LOS PECES
    // =========================================================

    [Header("ORDEN")]
    public bool esNaranja = false;

    // true = naranja puede saltar
    // false = verde puede saltar
    private static bool turnoNaranja = true;

    private bool primerSalto = true;

    // =========================================================
    // ANIMATOR
    // =========================================================

    [Header("ANIMATOR")]
    public Animator animator;

    public string animacionPez = "PezSalto";

    // =========================================================
    // VARIABLES INTERNAS
    // =========================================================

    [Header("Salpicadura existente")]
    [SerializeField] private AnimationClip chapuzon;
    [SerializeField] private Tilemap aguaSuperficie;
    [SerializeField] private TileBase baldosaSuperficie;

    private AnimationClip clipPez;
    private SpriteRenderer visualPez;
    private SpriteRenderer visualAgua;
    private Vector3 superficie;
    private float tiempoChapuzon = -1f;
    private bool salidaEmitida;
    private bool entradaEmitida;
    private bool animatorEstabaActivo;

    private Vector3 posicionAgua;
    private float tiempo;

    private bool subiendo;
    private bool bajando;
    private bool esperando;

    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        posicionAgua = transform.position;

        tiempo = 0f;

        subiendo = false;
        bajando = false;
        esperando = true;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        PrepararVisuales();
    }

    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        // =====================================================
        // ESPERANDO EN EL AGUA
        // =====================================================

        if (esperando)
        {
            // Este pez todavÃƒÂ­a no tiene el turno
            if (esNaranja != turnoNaranja)
            {
                return;
            }

            // El pez tiene el turno

            // Solamente esperamos antes del PRIMER salto
            if (primerSalto)
            {
                tiempo += Time.deltaTime;

                if (tiempo >= tiempoEnAgua)
                {
                    tiempo = 0f;
                    primerSalto = false;

                    esperando = false;
                    subiendo = true;

                    IniciarVisualSalto();
                }

                return;
            }

            // DespuÃƒÂ©s del primer salto,
            // cuando recibe el turno salta inmediatamente
            tiempo = 0f;

            esperando = false;
            subiendo = true;

            IniciarVisualSalto();

            return;
        }

        // =====================================================
        // SUBIENDO
        // =====================================================

        if (subiendo)
        {
            tiempo += Time.deltaTime;

            float progreso = tiempo / duracionSubida;
            progreso = Mathf.Clamp01(progreso);

            float altura =
                Mathf.Sin(progreso * Mathf.PI * 0.5f)
                * alturaSalto;

            transform.position =
                posicionAgua + Vector3.up * altura;

            ActualizarVisualSalto(progreso, true);

            if (progreso >= 1f)
            {
                tiempo = 0f;

                subiendo = false;
                bajando = true;
            }

            return;
        }

        // =====================================================
        // BAJANDO
        // =====================================================

        if (bajando)
        {
            tiempo += Time.deltaTime;

            float progreso = tiempo / duracionBajada;
            progreso = Mathf.Clamp01(progreso);

            float altura =
                Mathf.Cos(progreso * Mathf.PI * 0.5f)
                * alturaSalto;

            transform.position =
                posicionAgua + Vector3.up * altura;

            ActualizarVisualSalto(progreso, false);

            if (progreso >= 1f)
            {
                transform.position = posicionAgua;

                tiempo = 0f;

                bajando = false;
                esperando = true;
                if (visualPez != null) visualPez.forceRenderingOff = true;

                // =================================================
                // CAMBIAMOS EL TURNO
                // =================================================

                turnoNaranja = !esNaranja;
            }

            return;
        }
    }
    private void PrepararVisuales()
    {
        visualPez = GetComponent<SpriteRenderer>();
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == animacionPez) { clipPez = clip; break; }

            // Una sola fuente de tiempo: las fases del movimiento original.
            // Los clips solo animan m_Sprite, no Transform ni colliders.
            animatorEstabaActivo = animator.enabled;
            if (clipPez != null) animator.enabled = false;
        }

        superficie = posicionAgua;
        bool superficieValida = false;
        if (aguaSuperficie != null)
        {
            Vector3Int celda = aguaSuperficie.WorldToCell(posicionAgua);
            // Buscar el agua mas cercana en esta columna, sin mover al pez.
            bool encontrada = false;
            for (int distancia = 0; distancia <= 8 && !encontrada; distancia++)
                for (int signo = -1; signo <= 1; signo += 2)
                {
                    Vector3Int candidata = celda + Vector3Int.up * (distancia * signo);
                    if (aguaSuperficie.GetTile(candidata) != baldosaSuperficie ||
                        baldosaSuperficie == null) continue;
                    celda = candidata;
                    encontrada = true;
                    break;
                }
            if (encontrada)
            {
                superficie.y = aguaSuperficie.CellToWorld(celda + Vector3Int.up).y;
                superficieValida = true;
            }
            else Debug.LogWarning("Pez: no se encontro agua bajo la columna de salto.", this);
        }

        if (visualPez != null) visualPez.forceRenderingOff = true;
        if (!superficieValida || chapuzon == null || visualPez == null) return;
        GameObject efecto = new GameObject("Chapuzon (visual existente)");
        // Independiente del Transform que salta. No lleva collider ni Animator.
        efecto.transform.position = superficie;
        efecto.transform.localScale = transform.lossyScale;
        visualAgua = efecto.AddComponent<SpriteRenderer>();
        visualAgua.sharedMaterial = visualPez.sharedMaterial;
        visualAgua.color = visualPez.color;
        Renderer agua = aguaSuperficie != null ? aguaSuperficie.GetComponent<Renderer>() : null;
        Renderer delante = agua != null && SortingLayer.GetLayerValueFromID(agua.sortingLayerID) >
            SortingLayer.GetLayerValueFromID(visualPez.sortingLayerID) ? agua : visualPez;
        visualAgua.sortingLayerID = delante.sortingLayerID;
        visualAgua.sortingOrder = delante.sortingOrder + 1;
        if (agua != null && agua.sortingLayerID == visualAgua.sortingLayerID)
            visualAgua.sortingOrder = Mathf.Max(visualAgua.sortingOrder, agua.sortingOrder + 1);
        visualAgua.enabled = false;
    }

    private void IniciarVisualSalto()
    {
        salidaEmitida = false;
        entradaEmitida = false;
        if (visualPez != null) visualPez.forceRenderingOff = false;
        ActualizarVisualSalto(0f, true);
    }

    private void ActualizarVisualSalto(float progreso, bool ascenso)
    {
        if (clipPez == null || visualPez == null || !visualPez.enabled) return;
        // Rango verificado en las hojas originales. Excluir los fotogramas
        // con agua adherida al pez; el chapuzon se reproduce en la superficie.
        bool naranja = animacionPez == "PezSalto";
        float desde = ascenso ? (naranja ? 0.1f : 0f) : (naranja ? 0.8f : 0.7f);
        float hasta = ascenso ? (naranja ? 0.7f : 0.6f) : (naranja ? 1.4f : 1.7f);
        clipPez.SampleAnimation(gameObject, Mathf.Lerp(desde, hasta, progreso));

        if (ascenso && !salidaEmitida && visualPez.bounds.max.y >= superficie.y)
        {
            salidaEmitida = true;
            ReproducirChapuzon();
        }
        if (!ascenso && !entradaEmitida && visualPez.bounds.min.y <= superficie.y)
        {
            entradaEmitida = true;
            ReproducirChapuzon();
        }
    }

    private void ReproducirChapuzon()
    {
        if (visualAgua == null) return;
        tiempoChapuzon = 0f;
        MostrarChapuzon();
    }

    private void MostrarChapuzon()
    {
        chapuzon.SampleAnimation(visualAgua.gameObject, tiempoChapuzon);
        // Alinear la base de cada sprite a la misma linea de agua,
        // compensando sus pivotes y recortes originales.
        Vector3 posicion = superficie;
        if (visualAgua.sprite != null)
            posicion.y -= visualAgua.sprite.bounds.min.y * visualAgua.transform.lossyScale.y;
        visualAgua.transform.position = posicion;
        visualAgua.enabled = true;
    }

    private void LateUpdate()
    {
        if (tiempoChapuzon < 0f || visualAgua == null) return;
        tiempoChapuzon += Time.deltaTime;
        if (tiempoChapuzon >= chapuzon.length)
        {
            visualAgua.enabled = false;
            tiempoChapuzon = -1f;
            return;
        }
        MostrarChapuzon();
    }

    private void OnDisable()
    {
        if (visualPez != null) visualPez.forceRenderingOff = false;
        if (animator != null && clipPez != null) animator.enabled = animatorEstabaActivo;
        if (visualAgua != null) visualAgua.enabled = false;
    }

    private void OnEnable()
    {
        // Start configura la primera activacion. Restaurar el control manual
        // si el enemigo vuelve a activarse sin recargar la escena.
        if (clipPez != null && animator != null) animator.enabled = false;
        if (visualPez != null) visualPez.forceRenderingOff = esperando;
    }

    private void OnDestroy()
    {
        if (visualAgua != null) Destroy(visualAgua.gameObject);
    }
}
