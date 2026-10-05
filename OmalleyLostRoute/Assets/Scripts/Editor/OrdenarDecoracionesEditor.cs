#if UNITY_EDITOR

using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class OrdenarDecoracionesEditor : EditorWindow
{
    // =========================================================
    // ORDEN DE LAS CATEGORÍAS DE DECORACIONES
    // =========================================================

    private static readonly string[] ordenCategorias =
    {
        "PALMERAS",
        "ENREDADERAS",
        "PARA_PISO",
        "ARBUSTOS",
        "ROCAS",
        "OBJETOS_MAR",
        "MADERA",
        "MONEDAS"
    };


    // =========================================================
    // MENÚ
    // =========================================================

    [MenuItem("Herramientas/Decoraciones/Ordenar TODAS las decoraciones")]
    public static void OrdenarDesdeMenu()
    {
        GameObject decoraciones = GameObject.Find("Decoraciones");

        if (decoraciones == null)
        {
            EditorUtility.DisplayDialog(
                "No encontrado",
                "No encontré un objeto llamado 'Decoraciones' en la escena.",
                "OK"
            );

            return;
        }

        OrdenarDecoraciones(decoraciones.transform);
    }


    [MenuItem("Herramientas/Decoraciones/Ordenar SOLO monedas")]
    public static void OrdenarSoloMonedas()
    {
        GameObject coleccionables =
            GameObject.Find("Coleccionables");

        if (coleccionables == null)
        {
            EditorUtility.DisplayDialog(
                "No encontrado",
                "No encontré un objeto llamado 'Coleccionables' en la escena.",
                "OK"
            );

            return;
        }

        Transform monedas =
            coleccionables.transform.Find("Monedas");

        if (monedas == null)
        {
            EditorUtility.DisplayDialog(
                "No encontrado",
                "No encontré 'Coleccionables > Monedas'.",
                "OK"
            );

            return;
        }

        OrdenarMonedasColeccionables(monedas);
    }


    [MenuItem("Herramientas/Decoraciones/Mostrar ventana")]
    public static void MostrarVentana()
    {
        GetWindow<OrdenarDecoracionesEditor>(
            "Ordenar Decoraciones"
        );
    }


    // =========================================================
    // VENTANA
    // =========================================================

    private void OnGUI()
    {
        GUILayout.Space(10);

        GUILayout.Label(
            "ORDENADOR DE DECORACIONES",
            EditorStyles.boldLabel
        );

        GUILayout.Space(10);


        // BOTÓN TODO
        if (GUILayout.Button(
            "🧹 ORDENAR Y RENOMBRAR TODO",
            GUILayout.Height(45)))
        {
            GameObject seleccionado =
                Selection.activeGameObject;

            if (seleccionado == null ||
                seleccionado.name != "Decoraciones")
            {
                EditorUtility.DisplayDialog(
                    "Selecciona Decoraciones",
                    "Primero selecciona 'Decoraciones' en el Hierarchy.",
                    "OK"
                );

                return;
            }

            OrdenarDecoraciones(
                seleccionado.transform
            );
        }


        GUILayout.Space(10);


        // BOTÓN SOLO MONEDAS
        if (GUILayout.Button(
            "🪙 ORDENAR SOLO MONEDAS",
            GUILayout.Height(45)))
        {
            OrdenarSoloMonedas();
        }


        GUILayout.Space(15);

        EditorGUILayout.HelpBox(
            "El botón 'ORDENAR SOLO MONEDAS' únicamente modifica:\n\n" +
            "Coleccionables > Monedas\n\n" +
            "No toca las monedas de Decoraciones ni ningún otro objeto.",
            MessageType.Info
        );
    }


    // =========================================================
    // ORDENAR TODAS LAS DECORACIONES
    // =========================================================

    private static void OrdenarDecoraciones(
        Transform decoraciones)
    {
        Undo.RegisterFullObjectHierarchyUndo(
            decoraciones.gameObject,
            "Ordenar decoraciones"
        );

        OrdenarCategorias(
            decoraciones
        );

        foreach (Transform categoria in decoraciones)
        {
            ProcesarCategoria(
                categoria
            );
        }

        EditorUtility.SetDirty(
            decoraciones.gameObject
        );

        Debug.Log(
            "✅ TODAS las decoraciones fueron ordenadas."
        );

        EditorUtility.DisplayDialog(
            "¡Listo!",
            "Todas las decoraciones fueron ordenadas y renombradas.",
            "OK"
        );
    }


    // =========================================================
    // PROCESAR CATEGORÍA
    // =========================================================

    private static void ProcesarCategoria(
        Transform categoria)
    {
        string nombre =
            categoria.name.ToUpper();


        if (nombre == "OBJETOS_MAR")
        {
            ProcesarObjetosMar(
                categoria
            );

            return;
        }


        if (nombre == "MONEDAS")
        {
            ProcesarMonedas(
                categoria
            );

            return;
        }


        ProcesarCategoriaNormal(
            categoria
        );
    }


    // =========================================================
    // OBJETOS DEL MAR
    // =========================================================

    private static void ProcesarObjetosMar(
        Transform categoria)
    {
        List<Transform> grupos =
            new List<Transform>();

        foreach (Transform hijo in categoria)
        {
            grupos.Add(hijo);
        }

        if (grupos.Count == 0)
            return;


        grupos = grupos
            .OrderBy(
                x => ExtraerNumero(x.name)
            )
            .ThenBy(
                x => x.name,
                StringComparer.OrdinalIgnoreCase
            )
            .ToList();


        for (int i = 0; i < grupos.Count; i++)
        {
            Transform grupo =
                grupos[i];

            grupo.name =
                "ObjetoMar_" +
                (i + 1).ToString("00");

            grupo.SetSiblingIndex(i);

            ProcesarContenidoMar(
                grupo
            );
        }
    }


    // =========================================================
    // CONTENIDO MARINO
    // =========================================================

    private static void ProcesarContenidoMar(
        Transform grupo)
    {
        List<Transform> objetos =
            new List<Transform>();

        foreach (Transform hijo in grupo)
        {
            objetos.Add(hijo);
        }

        if (objetos.Count == 0)
            return;


        var gruposPorTipo =
            objetos
            .GroupBy(
                x => ObtenerPrefijo(x.name)
            )
            .OrderBy(
                x => x.Key
            );


        int posicion = 0;


        foreach (var grupoTipo in gruposPorTipo)
        {
            List<Transform> objetosTipo =
                grupoTipo
                .OrderBy(
                    x => ExtraerNumero(x.name)
                )
                .ThenBy(
                    x => x.name,
                    StringComparer.OrdinalIgnoreCase
                )
                .ToList();


            string prefijo =
                grupoTipo.Key;


            for (int i = 0;
                 i < objetosTipo.Count;
                 i++)
            {
                Transform objeto =
                    objetosTipo[i];


                objeto.name =
                    ConvertirNombreBonito(
                        prefijo
                    )
                    + "_"
                    + (i + 1).ToString("00");


                objeto.SetSiblingIndex(
                    posicion
                );

                posicion++;
            }
        }
    }


    // =========================================================
    // MONEDAS DE DECORACIONES
    // =========================================================

    private static void ProcesarMonedas(
        Transform categoria)
    {
        List<Transform> monedas =
            new List<Transform>();

        foreach (Transform hijo in categoria)
        {
            monedas.Add(hijo);
        }

        if (monedas.Count == 0)
            return;


        monedas = monedas
            .OrderBy(
                x => ExtraerNumero(x.name)
            )
            .ThenBy(
                x => x.name,
                StringComparer.OrdinalIgnoreCase
            )
            .ToList();


        for (int i = 0;
             i < monedas.Count;
             i++)
        {
            Transform moneda =
                monedas[i];


            moneda.name =
                "Moneda_" +
                (i + 1).ToString("00");


            moneda.SetSiblingIndex(i);
        }
    }


    // =========================================================
    // ⭐ NUEVO:
    // MONEDAS DE COLECCIONABLES
    // =========================================================

    private static void OrdenarMonedasColeccionables(
        Transform monedas)
    {
        Undo.RegisterFullObjectHierarchyUndo(
            monedas.gameObject,
            "Ordenar monedas"
        );


        List<Transform> lista =
            new List<Transform>();


        foreach (Transform moneda in monedas)
        {
            lista.Add(moneda);
        }


        if (lista.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Sin monedas",
                "No encontré monedas dentro de Coleccionables > Monedas.",
                "OK"
            );

            return;
        }


        // Ordenar usando el número actual
        lista = lista
            .OrderBy(
                x => ExtraerNumero(x.name)
            )
            .ThenBy(
                x => x.name,
                StringComparer.OrdinalIgnoreCase
            )
            .ToList();


        // Renombrar
        for (int i = 0;
             i < lista.Count;
             i++)
        {
            Transform moneda =
                lista[i];


            Undo.RecordObject(
                moneda.gameObject,
                "Renombrar moneda"
            );


            moneda.name =
                "Moneda_" +
                (i + 1).ToString("00");


            moneda.SetSiblingIndex(i);
        }


        EditorUtility.SetDirty(
            monedas.gameObject
        );


        Debug.Log(
            "🪙 " +
            lista.Count +
            " monedas ordenadas correctamente."
        );


        EditorUtility.DisplayDialog(
            "¡Monedas ordenadas!",
            "Se ordenaron " +
            lista.Count +
            " monedas dentro de:\n\n" +
            "Coleccionables > Monedas",
            "OK"
        );
    }


    // =========================================================
    // CATEGORÍAS NORMALES
    // =========================================================

    private static void ProcesarCategoriaNormal(
        Transform categoria)
    {
        List<Transform> objetos =
            new List<Transform>();


        foreach (Transform hijo in categoria)
        {
            objetos.Add(hijo);
        }


        if (objetos.Count == 0)
            return;


        objetos = objetos
            .OrderBy(
                x => ExtraerNumero(x.name)
            )
            .ThenBy(
                x => x.name,
                StringComparer.OrdinalIgnoreCase
            )
            .ToList();


        string nombreBase =
            ObtenerNombreBase(
                categoria.name
            );


        for (int i = 0;
             i < objetos.Count;
             i++)
        {
            Transform objeto =
                objetos[i];


            objeto.name =
                nombreBase +
                "_" +
                (i + 1).ToString("00");


            objeto.SetSiblingIndex(i);
        }
    }


    // =========================================================
    // ORDENAR CATEGORÍAS
    // =========================================================

    private static void OrdenarCategorias(
        Transform decoraciones)
    {
        List<Transform> categorias =
            new List<Transform>();


        foreach (Transform hijo in decoraciones)
        {
            categorias.Add(hijo);
        }


        int posicion = 0;


        foreach (string nombreCategoria
                 in ordenCategorias)
        {
            Transform encontrada =
                categorias.FirstOrDefault(
                    x => x.name.Equals(
                        nombreCategoria,
                        StringComparison.OrdinalIgnoreCase
                    )
                );


            if (encontrada != null)
            {
                encontrada.SetSiblingIndex(
                    posicion
                );

                posicion++;
            }
        }


        foreach (Transform categoria
                 in categorias)
        {
            if (!ordenCategorias.Any(
                x => x.Equals(
                    categoria.name,
                    StringComparison.OrdinalIgnoreCase
                )))
            {
                categoria.SetSiblingIndex(
                    posicion
                );

                posicion++;
            }
        }
    }


    // =========================================================
    // EXTRAER NÚMERO
    // =========================================================

    private static int ExtraerNumero(
        string nombre)
    {
        MatchCollection coincidencias =
            Regex.Matches(
                nombre,
                @"\d+"
            );


        if (coincidencias.Count == 0)
            return int.MaxValue;


        int numero;


        if (int.TryParse(
            coincidencias[
                coincidencias.Count - 1
            ].Value,
            out numero))
        {
            return numero;
        }


        return int.MaxValue;
    }


    // =========================================================
    // PREFIJO
    // =========================================================

    private static string ObtenerPrefijo(
        string nombre)
    {
        Match coincidencia =
            Regex.Match(
                nombre,
                @"^[^\d_]+"
            );


        if (coincidencia.Success)
        {
            return coincidencia.Value;
        }


        return "Objeto";
    }


    // =========================================================
    // NOMBRE BONITO
    // =========================================================

    private static string ConvertirNombreBonito(
        string nombre)
    {
        if (string.IsNullOrEmpty(nombre))
            return "Objeto";


        string limpio =
            nombre.Trim().ToLower();


        if (limpio == "caracola")
            return "Caracola";


        if (limpio == "estrella")
            return "Estrella";


        if (limpio == "pez")
            return "Pez";


        if (limpio == "concha")
            return "Concha";


        if (limpio == "coral")
            return "Coral";


        if (limpio == "algas")
            return "Algas";


        return char.ToUpper(
            limpio[0]
        ) + limpio.Substring(1);
    }


    // =========================================================
    // NOMBRES BASE
    // =========================================================

    private static string ObtenerNombreBase(
        string categoria)
    {
        switch (categoria.ToUpper())
        {
            case "PALMERAS":
                return "Palmera";

            case "ENREDADERAS":
                return "Enredadera";

            case "PARA_PISO":
                return "Piso";

            case "ARBUSTOS":
                return "Arbusto";

            case "ROCAS":
                return "Roca";

            case "MADERA":
                return "Madera";

            case "MONEDAS":
                return "Moneda";

            default:
                return categoria;
        }
    }
}

#endif