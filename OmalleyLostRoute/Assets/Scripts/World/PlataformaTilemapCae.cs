using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlataformaTilemapCae : MonoBehaviour
{
    [Header("Configuración de caída")]
    [SerializeField] private float tiempoEntreTiles = 0.20f;
    [SerializeField] private float retrasoAntesDeCaer = 0.05f;
    [SerializeField] private float gravedad = 3f;
    [SerializeField] private float tiempoDestruccion = 3f;

    [Header("Seguridad física")]
    [SerializeField] private bool ignorarJugador = true;
    [SerializeField] private bool ignorarOtrasPiezas = true;
    [SerializeField] private bool bloquearMovimientoHorizontal = true;

    [Header("Debug")]
    [SerializeField] private bool mostrarDebug = true;

    private Tilemap tilemap;
    private TilemapCollider2D tilemapCollider;

    private bool activado = false;

    private readonly List<GameObject> piezasCayendo =
        new List<GameObject>();


    // =========================================================
    // INICIO
    // =========================================================

    private void Awake()
    {
        // =====================================================
        // LIMPIAR CONSOLA AL INICIAR EL JUEGO
        // =====================================================

        Debug.ClearDeveloperConsole();


        // =====================================================
        // OBTENER COMPONENTES
        // =====================================================

        tilemap = GetComponent<Tilemap>();
        tilemapCollider = GetComponent<TilemapCollider2D>();


        // =====================================================
        // COMPROBAR TILEMAP
        // =====================================================

        if (tilemap == null)
        {
            Debug.LogError(
                "[PLATAFORMAS] ERROR: No se encontró Tilemap en " +
                gameObject.name
            );

            return;
        }


        // =====================================================
        // DEBUG INICIAL
        // =====================================================

        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] Sistema iniciado en: " +
                gameObject.name
            );
        }
    }


    // =========================================================
    // DETECTAR AL PLAYER
    // =========================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (activado)
            return;


        if (!collision.gameObject.CompareTag("Player"))
            return;


        activado = true;


        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] PLAYER TOCÓ EL TILEMAP. " +
                "Iniciando caída de piezas."
            );
        }


        StartCoroutine(HacerCaerPlataformas());
    }


    // =========================================================
    // HACER CAER LAS PIEZAS UNA POR UNA
    // =========================================================

    private IEnumerator HacerCaerPlataformas()
    {
        yield return new WaitForSeconds(retrasoAntesDeCaer);


        if (tilemap == null)
        {
            Debug.LogError(
                "[PLATAFORMAS] No hay Tilemap. " +
                "No se puede iniciar la caída."
            );

            yield break;
        }


        // =====================================================
        // OBTENER TODAS LAS CELDAS
        // =====================================================

        BoundsInt bounds = tilemap.cellBounds;

        List<Vector3Int> posiciones =
            new List<Vector3Int>();


        foreach (Vector3Int posicion in bounds.allPositionsWithin)
        {
            if (tilemap.HasTile(posicion))
            {
                posiciones.Add(posicion);
            }
        }


        if (posiciones.Count == 0)
        {
            Debug.LogWarning(
                "[PLATAFORMAS] No se encontraron tiles " +
                "para hacer caer."
            );

            yield break;
        }


        // =====================================================
        // ORDENAR DE IZQUIERDA A DERECHA
        // =====================================================

        posiciones.Sort((a, b) =>
        {
            if (a.x != b.x)
                return a.x.CompareTo(b.x);

            return a.y.CompareTo(b.y);
        });


        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] Tiles encontrados: " +
                posiciones.Count
            );
        }


        // =====================================================
        // HACER CAER UNO POR UNO
        // =====================================================

        foreach (Vector3Int posicion in posiciones)
        {
            if (!tilemap.HasTile(posicion))
                continue;


            CrearTileQueCae(posicion);


            yield return new WaitForSeconds(
                tiempoEntreTiles
            );
        }


        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] Terminó la secuencia de caída."
            );
        }
    }


    // =========================================================
    // CREAR PIEZA QUE CAE
    // =========================================================

    private void CrearTileQueCae(Vector3Int posicion)
    {
        Sprite sprite = tilemap.GetSprite(posicion);


        if (sprite == null)
        {
            Debug.LogWarning(
                "[PLATAFORMAS] No se encontró Sprite en: " +
                posicion
            );

            tilemap.SetTile(posicion, null);

            return;
        }


        // =====================================================
        // POSICIÓN
        // =====================================================

        Vector3 posicionMundo =
            tilemap.GetCellCenterWorld(posicion);


        // =====================================================
        // CREAR GAMEOBJECT
        // =====================================================

        GameObject pieza = new GameObject(
            "TileCayendo_" +
            posicion.x +
            "_" +
            posicion.y
        );


        pieza.transform.position = posicionMundo;


        // =====================================================
        // SPRITE
        // =====================================================

        SpriteRenderer renderer =
            pieza.AddComponent<SpriteRenderer>();


        renderer.sprite = sprite;


        TilemapRenderer tilemapRenderer =
            GetComponent<TilemapRenderer>();


        if (tilemapRenderer != null)
        {
            renderer.sortingLayerID =
                tilemapRenderer.sortingLayerID;

            renderer.sortingOrder =
                tilemapRenderer.sortingOrder;
        }


        // =====================================================
        // COLLIDER
        // =====================================================

        BoxCollider2D collider =
            pieza.AddComponent<BoxCollider2D>();


        collider.isTrigger = false;


        // =====================================================
        // RIGIDBODY
        // =====================================================

        Rigidbody2D rb =
            pieza.AddComponent<Rigidbody2D>();


        rb.bodyType =
            RigidbodyType2D.Dynamic;


        rb.gravityScale =
            gravedad;


        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;


        // =====================================================
        // EVITAR QUE GIRE
        // =====================================================

        rb.freezeRotation = true;


        // =====================================================
        // COMENZAR SIN MOVIMIENTO HORIZONTAL
        // =====================================================

        rb.linearVelocity =
            new Vector2(0f, 0f);


        // =====================================================
        // IGNORAR PLAYER
        // =====================================================

        GameObject jugador =
            GameObject.FindGameObjectWithTag("Player");


        if (jugador != null)
        {
            Collider2D[] collidersJugador =
                jugador.GetComponentsInChildren<Collider2D>();


            foreach (Collider2D colliderJugador
                     in collidersJugador)
            {
                Physics2D.IgnoreCollision(
                    collider,
                    colliderJugador,
                    ignorarJugador
                );
            }


            if (mostrarDebug)
            {
                Debug.Log(
                    "[PLATAFORMAS] Colisión ignorada entre " +
                    pieza.name +
                    " y Player."
                );
            }
        }
        else
        {
            Debug.LogWarning(
                "[PLATAFORMAS] NO se encontró un objeto " +
                "con Tag Player."
            );
        }


        // =====================================================
        // IGNORAR OTRAS PIEZAS
        // =====================================================

        if (ignorarOtrasPiezas)
        {
            foreach (GameObject otraPieza
                     in piezasCayendo)
            {
                if (otraPieza == null)
                    continue;


                Collider2D otroCollider =
                    otraPieza.GetComponent<Collider2D>();


                if (otroCollider != null)
                {
                    Physics2D.IgnoreCollision(
                        collider,
                        otroCollider,
                        true
                    );


                    if (mostrarDebug)
                    {
                        Debug.Log(
                            "[PLATAFORMAS] " +
                            pieza.name +
                            " NO chocará con " +
                            otraPieza.name
                        );
                    }
                }
            }
        }


        // =====================================================
        // GUARDAR PIEZA
        // =====================================================

        piezasCayendo.Add(pieza);


        // =====================================================
        // QUITAR TILE ORIGINAL
        // =====================================================

        tilemap.SetTile(posicion, null);


        // =====================================================
        // DEBUG
        // =====================================================

        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] Tile creado para caer: " +
                pieza.name +
                " | Posición: " +
                posicionMundo +
                " | Gravedad: " +
                gravedad
            );
        }


        // =====================================================
        // CONTROLAR CAÍDA
        // =====================================================

        StartCoroutine(
            ControlarCaida(
                pieza,
                rb
            )
        );


        // =====================================================
        // DESTRUIR DESPUÉS DE X SEGUNDOS
        // =====================================================

        Destroy(
            pieza,
            tiempoDestruccion
        );
    }


    // =========================================================
    // CONTROLAR CAÍDA
    // =========================================================

    private IEnumerator ControlarCaida(
        GameObject pieza,
        Rigidbody2D rb
    )
    {
        if (mostrarDebug)
        {
            Debug.Log(
                "[TILE DEBUG] " +
                pieza.name +
                " comenzó a caer."
            );
        }


        float tiempo = 0f;


        while (
            pieza != null &&
            rb != null &&
            tiempo < tiempoDestruccion
        )
        {
            // =================================================
            // BLOQUEAR MOVIMIENTO HORIZONTAL
            // =================================================

            if (bloquearMovimientoHorizontal)
            {
                Vector2 velocidad =
                    rb.linearVelocity;


                if (Mathf.Abs(velocidad.x) > 0.01f)
                {
                    if (mostrarDebug)
                    {
                        Debug.LogWarning(
                            "[TILE DEBUG] " +
                            pieza.name +
                            " recibió VELOCIDAD HORIZONTAL: " +
                            "X=" +
                            velocidad.x +
                            " | Y=" +
                            velocidad.y
                        );
                    }
                }


                rb.linearVelocity =
                    new Vector2(
                        0f,
                        velocidad.y
                    );
            }


            tiempo +=
                Time.fixedDeltaTime;


            yield return new WaitForFixedUpdate();
        }
    }


    // =========================================================
    // DEBUG DE COLISIONES
    // =========================================================

    private void OnCollisionEnter2D_Debug(
        Collision2D collision
    )
    {
        if (!mostrarDebug)
            return;


        Debug.Log(
            "[PLATAFORMAS] " +
            gameObject.name +
            " colisionó con: " +
            collision.gameObject.name
        );
    }
}