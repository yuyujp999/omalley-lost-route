using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class PuenteAnimado : MonoBehaviour
{
    // =========================================================
    // CONFIGURACIÓN
    // =========================================================

    [Header("Tilemap donde está dibujado el puente")]
    public Tilemap tilemap;

    [Header("Tile que formará el puente")]
    public TileBase tilePuente;

    [Header("Velocidad de aparición")]
    public float tiempoEntreTiles = 0.15f;

    [Header("Espera al llegar al final")]
    public float tiempoEnLaPunta = 1f;

    [Header("Espera antes de volver a empezar")]
    public float tiempoAntesDeRepetir = 0.5f;


    // =========================================================
    // RUTA
    // =========================================================

    private List<Vector3Int> ruta = new List<Vector3Int>();


    // =========================================================
    // INICIO
    // =========================================================

    void Start()
    {
        CrearRuta();

        if (ruta.Count > 0)
        {
            StartCoroutine(AnimarPuente());
        }
        else
        {
            Debug.LogWarning(
                "PuenteAnimado: No se encontraron tiles en el Tilemap."
            );
        }
    }


    // =========================================================
    // CREAR RUTA
    // =========================================================
    // IMPORTANTE:
    // NO CREA TILES NUEVOS.
    // SOLAMENTE GUARDA LOS TILES QUE TÚ DIBUJASTE.
    // =========================================================

    void CrearRuta()
    {
        ruta.Clear();

        if (tilemap == null)
        {
            Debug.LogError(
                "PuenteAnimado: No has asignado el Tilemap."
            );

            return;
        }

        if (tilePuente == null)
        {
            Debug.LogError(
                "PuenteAnimado: No has asignado el Tile Puente."
            );

            return;
        }


        // =====================================================
        // BUSCAR TODOS LOS TILES DIBUJADOS
        // =====================================================

        List<Vector3Int> tiles = new List<Vector3Int>();

        BoundsInt limites = tilemap.cellBounds;

        foreach (Vector3Int posicion in limites.allPositionsWithin)
        {
            if (tilemap.HasTile(posicion))
            {
                tiles.Add(posicion);
            }
        }


        if (tiles.Count == 0)
        {
            Debug.LogWarning(
                "PuenteAnimado: El Tilemap no tiene tiles."
            );

            return;
        }


        // =====================================================
        // ORDENAR DE IZQUIERDA A DERECHA
        // =====================================================
        //
        // Primero avanza en X.
        //
        // Si hay varios tiles en la misma columna,
        // los ordena de abajo hacia arriba.
        //
        // Esto respeta la forma que dibujaste.
        // =====================================================

        tiles.Sort((a, b) =>
        {
            if (a.x != b.x)
            {
                return a.x.CompareTo(b.x);
            }

            return a.y.CompareTo(b.y);
        });


        // =====================================================
        // GUARDAR LA RUTA
        // =====================================================

        ruta.AddRange(tiles);


        Debug.Log(
            "PuenteAnimado: Ruta creada con "
            + ruta.Count
            + " tiles."
        );


        // =====================================================
        // OCULTAR TODOS LOS TILES
        // =====================================================

        tilemap.ClearAllTiles();


        // =====================================================
        // DEJAR VISIBLE SOLAMENTE EL PRIMERO
        // =====================================================

        tilemap.SetTile(ruta[0], tilePuente);
    }


    // =========================================================
    // ANIMACIÓN
    // =========================================================

    IEnumerator AnimarPuente()
    {
        if (ruta.Count == 0)
        {
            yield break;
        }


        while (true)
        {
            // =================================================
            // LIMPIAR EL PUENTE
            // =================================================

            tilemap.ClearAllTiles();


            // =================================================
            // DEJAR EL PRIMER TILE
            // =================================================

            tilemap.SetTile(ruta[0], tilePuente);

            yield return new WaitForSeconds(
                tiempoEntreTiles
            );


            // =================================================
            // APARECER TILE POR TILE
            // =================================================

            for (int i = 1; i < ruta.Count; i++)
            {
                tilemap.SetTile(
                    ruta[i],
                    tilePuente
                );

                yield return new WaitForSeconds(
                    tiempoEntreTiles
                );
            }


            // =================================================
            // PUENTE COMPLETO
            // =================================================

            yield return new WaitForSeconds(
                tiempoEnLaPunta
            );


            // =================================================
            // DESAPARECER DESDE EL FINAL
            // =================================================

            for (int i = ruta.Count - 1; i > 0; i--)
            {
                tilemap.SetTile(
                    ruta[i],
                    null
                );

                yield return new WaitForSeconds(
                    tiempoEntreTiles
                );
            }


            // =================================================
            // DEJAR EL PRIMER TILE
            // =================================================

            tilemap.SetTile(
                ruta[0],
                tilePuente
            );


            // =================================================
            // ESPERAR
            // =================================================

            yield return new WaitForSeconds(
                tiempoAntesDeRepetir
            );
        }
    }
}