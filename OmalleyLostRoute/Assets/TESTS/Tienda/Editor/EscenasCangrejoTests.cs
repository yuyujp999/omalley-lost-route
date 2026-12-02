using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class EscenasCangrejoTests
{
    [TestCase("IslaTropical")]
    [TestCase("IslaPirata")]
    [TestCase("IslaTesoro")]
    public void CadaCangrejoConservaUnControladorEnSuRaizFisica(string escena)
    {
        var configuracionAnterior = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            EditorSceneManager.OpenScene("Assets/ESCENAS/" + escena + ".unity");
            var controlador = Type.GetType("Cangrejo, Assembly-CSharp", true);
            var movimiento = Type.GetType("CangrejoMovimiento, Assembly-CSharp", true);
            var enemigos = UnityEngine.Object.FindObjectsByType(controlador,
                FindObjectsInactive.Include, FindObjectsSortMode.None).Cast<Component>().ToArray();
            Assert.AreEqual(3, enemigos.Length, "Deben conservarse los tres enemigos originales.");
            foreach (var enemigo in enemigos)
            {
                Assert.IsNotNull(enemigo.GetComponent(movimiento), enemigo.name + ": movimiento en la raiz");
                Assert.IsNotEmpty(enemigo.GetComponentsInChildren<Collider2D>(true), enemigo.name + ": colision");
                var animador = enemigo.GetComponentInChildren<Animator>(true);
                Assert.IsNotNull(animador, enemigo.name + ": animador visual");
                Assert.IsNotNull(animador.runtimeAnimatorController, enemigo.name + ": controlador de animacion");
                Assert.AreEqual(1, enemigo.GetComponentsInChildren(controlador, true).Length,
                    enemigo.name + ": evitar controladores duplicados en objetos visuales");
            }
        }
        finally
        {
            if (configuracionAnterior.Any(s => s.isLoaded && s.isActive))
                EditorSceneManager.RestoreSceneManagerSetup(configuracionAnterior);
            else
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }
    }
}
