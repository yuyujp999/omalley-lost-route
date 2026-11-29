using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Sustituye solo la imagen que eligio Animator; no cambia estados, tiempos ni fisicas.</summary>
[DefaultExecutionOrder(10000), DisallowMultipleComponent]
public sealed class ConjuntoJugador : MonoBehaviour
{
    private SpriteRenderer superficie;
    private ConjuntosSprites catalogo;
    private int conjuntoAplicado = -1;
    private readonly Dictionary<Sprite, Sprite> equivalencias = new Dictionary<Sprite, Sprite>();
    private readonly Dictionary<Sprite, Sprite> originales = new Dictionary<Sprite, Sprite>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Registrar()
    {
        SceneManager.sceneLoaded -= Preparar;
        SceneManager.sceneLoaded += Preparar;
    }

    private static void Preparar(Scene escena, LoadSceneMode modo)
    {
        if (System.Array.IndexOf(ProgresoIslas.Escenas, escena.name) < 0) return;
        foreach (var raiz in escena.GetRootGameObjects())
            foreach (var jugador in raiz.GetComponentsInChildren<PlayerController>(true))
                if (jugador.GetComponent<ConjuntoJugador>() == null)
                    jugador.gameObject.AddComponent<ConjuntoJugador>();
    }

    private void Awake()
    {
        Animator animador = GetComponent<Animator>();
        if (animador == null) animador = GetComponentInChildren<Animator>(true);
        superficie = animador != null ? animador.GetComponent<SpriteRenderer>() : GetComponent<SpriteRenderer>();
        catalogo = Resources.Load<ConjuntosSprites>("ConjuntosSprites");
        if (superficie == null || catalogo == null)
        {
            Debug.LogError("ConjuntoJugador: falta SpriteRenderer o catalogo de conjuntos.", this);
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (superficie == null || catalogo == null) return;
        TiendaGuardado.Cambio += ActualizarConjunto;
        ActualizarConjunto();
        LateUpdate();
    }

    private void ActualizarConjunto()
    {
        int conjunto = TiendaGuardado.Leer().equipado;
        if (conjunto == conjuntoAplicado) return;
        // Recuperar el frame original antes de reemplazar el mapa, incluso con
        // Animator detenido por la pausa. No se reinicia ninguna animacion.
        RestaurarOriginal();
        equivalencias.Clear();
        originales.Clear();
        foreach (var frame in catalogo.fotogramas)
        {
            Sprite destino = frame.Para(conjunto);
            if (frame.original == null || destino == null) continue;
            equivalencias[frame.original] = destino;
            originales[destino] = frame.original;
        }
        conjuntoAplicado = conjunto;
        LateUpdate();
    }

    private void LateUpdate()
    {
        Sprite actual = superficie.sprite;
        if (actual == null) return;
        if (equivalencias.TryGetValue(actual, out Sprite destino))
        {
            superficie.sprite = destino;
        }
        // Si Animator no evalua este frame, la imagen ya sustituida se conserva.
    }

    private void OnDisable()
    {
        TiendaGuardado.Cambio -= ActualizarConjunto;
        RestaurarOriginal();
    }

    private void RestaurarOriginal()
    {
        if (superficie != null && superficie.sprite != null &&
            originales.TryGetValue(superficie.sprite, out Sprite original))
            superficie.sprite = original;
    }
}
