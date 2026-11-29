using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlataformaTilemapCae : MonoBehaviour
{
    [Header("Caída al pisar")]
    [Tooltip("Segundos que tarda en caer cada pieza DESPUÉS de que el jugador la pisa. " +
             "Se corrige solo para no ser menor de lo que el jugador necesita para " +
             "cruzar (1.5 tiles / Run Speed), así siempre se puede pasar corriendo.")]
    [SerializeField] private float retrasoAlPisar = 0.35f;

    [Header("Piezas que caen")]
    [SerializeField] private float gravedad = 3f;
    [SerializeField] private float tiempoDestruccion = 3f;

    [Header("Salto")]
    [Tooltip("Si está activo, la plataforma pasa sola a la capa de suelo del jugador " +
             "(Ground Layer de PlayerController) para que pueda SALTAR encima de ella.")]
    [SerializeField] private bool permitirSaltar = true;

    [Header("Seguridad física")]
    [SerializeField] private bool ignorarJugador = true;
    [SerializeField] private bool ignorarOtrasPiezas = true;
    [SerializeField] private bool bloquearMovimientoHorizontal = true;

    [Header("Debug")]
    [SerializeField] private bool mostrarDebug = false;

    private Tilemap tilemap;
    private TilemapCollider2D tilemapCollider;
    private TilemapRenderer tilemapRenderer;

    // Se guardan la primera vez que el jugador toca la plataforma.
    private Collider2D[] collidersJugador;
    private PlayerController jugadorController;

    // Celdas que ya tienen programada su caída.
    private readonly HashSet<Vector3Int> programadas =
        new HashSet<Vector3Int>();

    // Colliders de las piezas que ya están cayendo.
    private readonly List<Collider2D> piezasCayendo =
        new List<Collider2D>();


    // =========================================================
    // INICIO
    // =========================================================

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        tilemapCollider = GetComponent<TilemapCollider2D>();
        tilemapRenderer = GetComponent<TilemapRenderer>();

        if (tilemap == null)
        {
            Debug.LogError(
                "[PLATAFORMAS] ERROR: No se encontró Tilemap en " +
                gameObject.name
            );
        }

        if (permitirSaltar)
        {
            AsignarCapaDeSuelo();
        }
    }


    // =========================================================
    // CAPA DE SUELO (para poder saltar sobre la plataforma)
    // El PlayerController solo detecta como suelo los objetos de
    // su 'Ground Layer'. Si el tilemap está en otra capa
    // (por ejemplo Default), isGrounded nunca es verdadero y el
    // jugador no puede saltar encima.
    // =========================================================

    private void AsignarCapaDeSuelo()
    {
        PlayerController jugador =
            FindFirstObjectByType<PlayerController>();

        if (jugador == null)
            return;

        int mascara = jugador.groundLayer.value;

        if (mascara == 0)
            return;

        // Si ya está en una capa de suelo, no hay nada que hacer
        if ((mascara & (1 << gameObject.layer)) != 0)
            return;

        for (int i = 0; i < 32; i++)
        {
            if ((mascara & (1 << i)) != 0)
            {
                gameObject.layer = i;

                if (mostrarDebug)
                {
                    Debug.Log(
                        "[PLATAFORMAS] '" + gameObject.name +
                        "' pasó a la capa '" +
                        LayerMask.LayerToName(i) +
                        "' para poder saltar sobre ella."
                    );
                }

                return;
            }
        }
    }


    // =========================================================
    // DETECTAR AL PLAYER PISANDO
    // =========================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcesarContacto(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ProcesarContacto(collision);
    }

    private void ProcesarContacto(Collision2D collision)
    {
        if (tilemap == null)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Guardar datos del jugador la primera vez
        if (collidersJugador == null)
        {
            collidersJugador =
                collision.gameObject.GetComponentsInChildren<Collider2D>();

            jugadorController =
                collision.gameObject.GetComponent<PlayerController>();
        }

        // -----------------------------------------------------
        // TILES QUE TIENE BAJO LOS PIES
        // Se recorre el ancho del jugador justo debajo de sus pies
        // y cada tile que haya ahí empieza a caer.
        // -----------------------------------------------------

        Bounds caja = collision.collider.bounds;

        float anchoTile = ObtenerAnchoTile();
        float yPies = caja.min.y - 0.05f;
        float paso = Mathf.Max(anchoTile * 0.5f, 0.1f);

        for (float x = caja.min.x; x < caja.max.x; x += paso)
        {
            ProgramarCaida(
                tilemap.WorldToCell(new Vector3(x, yPies, 0f))
            );
        }

        // Borde derecho
        ProgramarCaida(
            tilemap.WorldToCell(new Vector3(caja.max.x, yPies, 0f))
        );
    }

    private void ProgramarCaida(Vector3Int celda)
    {
        if (!tilemap.HasTile(celda))
            return;

        // Si ya estaba programada, no hacer nada
        if (!programadas.Add(celda))
            return;

        if (mostrarDebug)
        {
            Debug.Log(
                "[PLATAFORMAS] Pisada la celda " + celda +
                ". Caerá en " + RetrasoEfectivo().ToString("F2") + " s."
            );
        }

        StartCoroutine(CaerTrasRetraso(celda));
    }


    // =========================================================
    // ESPERAR Y HACER CAER UNA PIEZA
    // =========================================================

    private IEnumerator CaerTrasRetraso(Vector3Int celda)
    {
        // Momento exacto medido con Time.time: los FPS no cambian el ritmo
        float momento = Time.time + RetrasoEfectivo();

        while (Time.time < momento)
            yield return null;

        if (tilemap != null && tilemap.HasTile(celda))
            CrearTileQueCae(celda);
    }

    private float RetrasoEfectivo()
    {
        float retraso = retrasoAlPisar;

        // Nunca menos de lo que el jugador necesita para que, cuando
        // caiga la pieza que pisó, ya esté sobre la siguiente.
        if (jugadorController != null && jugadorController.runSpeed > 0.1f)
        {
            float minimo =
                (ObtenerAnchoTile() * 1.5f) / jugadorController.runSpeed;

            retraso = Mathf.Max(retraso, minimo);
        }

        return retraso;
    }

    private float ObtenerAnchoTile()
    {
        if (tilemap != null && tilemap.layoutGrid != null)
            return tilemap.layoutGrid.cellSize.x;

        return 1f;
    }


    // =========================================================
    // CREAR PIEZA QUE CAE
    // (las piezas quedan en la capa Default a propósito: así no
    // cuentan como suelo mientras caen y no permiten saltar en el aire)
    // =========================================================

    private void CrearTileQueCae(Vector3Int posicion)
    {
        Sprite sprite = tilemap.GetSprite(posicion);

        if (sprite == null)
        {
            tilemap.SetTile(posicion, null);
            return;
        }

        // GameObject
        GameObject pieza = new GameObject(
            "TileCayendo_" + posicion.x + "_" + posicion.y
        );

        pieza.transform.position =
            tilemap.GetCellCenterWorld(posicion);

        // Sprite
        SpriteRenderer sr = pieza.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;

        if (tilemapRenderer != null)
        {
            sr.sortingLayerID = tilemapRenderer.sortingLayerID;
            sr.sortingOrder = tilemapRenderer.sortingOrder;
        }

        // Collider
        BoxCollider2D box = pieza.AddComponent<BoxCollider2D>();
        box.isTrigger = false;

        // Rigidbody
        Rigidbody2D rb = pieza.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravedad;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Sin giro y (opcional) sin movimiento horizontal.
        rb.constraints = bloquearMovimientoHorizontal
            ? RigidbodyConstraints2D.FreezePositionX |
              RigidbodyConstraints2D.FreezeRotation
            : RigidbodyConstraints2D.FreezeRotation;

        // La pieza nace encima del tile original, que sigue existiendo
        // unos instantes: se ignora el collider del propio Tilemap.
        if (tilemapCollider != null)
        {
            Physics2D.IgnoreCollision(box, tilemapCollider, true);
        }

        // Ignorar al jugador
        if (collidersJugador != null)
        {
            foreach (Collider2D colliderJugador in collidersJugador)
            {
                if (colliderJugador == null)
                    continue;

                Physics2D.IgnoreCollision(
                    box,
                    colliderJugador,
                    ignorarJugador
                );
            }
        }

        // Ignorar otras piezas
        piezasCayendo.RemoveAll(c => c == null);

        if (ignorarOtrasPiezas)
        {
            foreach (Collider2D otro in piezasCayendo)
            {
                Physics2D.IgnoreCollision(box, otro, true);
            }
        }

        piezasCayendo.Add(box);

        // Quitar el tile original
        tilemap.SetTile(posicion, null);

        // Destruir después de X segundos
        Destroy(pieza, tiempoDestruccion);
    }
}