using NUnit.Framework;
using UnityEngine;

public sealed class TiendaDatosTests
{
    [Test]
    public void IntentoUsaElGuardadoAnteriorSinPerderSaldoComprasNiIdempotencia()
    {
        const string anterior = "{\"version\":1,\"monedas\":100,\"adquiridos\":7,\"equipado\":2,\"ultimaVictoria\":\"viejo\"}";
        var datos = JsonUtility.FromJson<TiendaDatos>(anterior);
        Assert.IsFalse(datos.AcreditarIntento("viejo", 20));
        Assert.IsTrue(datos.AcreditarIntento("muerte", 30));
        Assert.IsFalse(datos.AcreditarVictoria("muerte", 30));
        var recargado = JsonUtility.FromJson<TiendaDatos>(JsonUtility.ToJson(datos));
        Assert.IsFalse(recargado.AcreditarIntento("muerte", 30));
        Assert.AreEqual(130, recargado.monedas);
        Assert.AreEqual(7, recargado.adquiridos);
        Assert.AreEqual(2, recargado.equipado);
    }

    [Test]
    public void NuevaPartidaSoloPoseeClasicoEquipado()
    {
        var datos = new TiendaDatos();
        Assert.AreEqual(0, datos.monedas);
        Assert.AreEqual(0, datos.equipado);
        Assert.IsTrue(datos.Posee(0));
        for (int i = 1; i < 4; i++) Assert.IsFalse(datos.Posee(i));
    }

    [TestCase(1, 500)]
    [TestCase(2, 750)]
    [TestCase(3, 1000)]
    public void CompraDescuentaUnaSolaVezYEquipa(int conjunto, int precio)
    {
        var datos = new TiendaDatos { monedas = precio + 300 };
        Assert.IsTrue(datos.Comprar(conjunto));
        Assert.AreEqual(300, datos.monedas);
        Assert.IsTrue(datos.Posee(conjunto));
        Assert.AreEqual(conjunto, datos.equipado);
        Assert.IsFalse(datos.Comprar(conjunto));
        Assert.AreEqual(300, datos.monedas);
    }

    [Test]
    public void SaldoInsuficienteNoCambiaNada()
    {
        var datos = new TiendaDatos { monedas = 499 };
        Assert.IsFalse(datos.Comprar(1));
        Assert.AreEqual(499, datos.monedas);
        Assert.IsFalse(datos.Posee(1));
        Assert.IsFalse(datos.Equipar(1));
    }

    [Test]
    public void EquiparEsExclusivoYClasicoSiempreDisponible()
    {
        var datos = new TiendaDatos { monedas = 2250 };
        for (int i = 1; i < 4; i++)
        {
            Assert.IsTrue(datos.Comprar(i));
            Assert.IsFalse(datos.Equipar(i)); // La compra ya lo equipo.
            Assert.AreEqual(i, datos.equipado);
        }
        Assert.IsTrue(datos.Equipar(0));
        Assert.AreEqual(0, datos.equipado);
        Assert.AreEqual(15, datos.adquiridos);
        Assert.AreEqual(0, datos.monedas);
    }

    [Test]
    public void VictoriaUnicaYRepeticionesDeLaMismaIslaAcumulan()
    {
        var datos = new TiendaDatos();
        Assert.IsTrue(datos.AcreditarVictoria("tropical-intento1", 10));
        Assert.IsFalse(datos.AcreditarVictoria("tropical-intento1", 10));
        Assert.AreEqual(10, datos.monedas);
        Assert.IsTrue(datos.AcreditarVictoria("tropical-intento2", 15));
        Assert.AreEqual(25, datos.monedas);
        Assert.IsTrue(datos.AcreditarVictoria("pirata-intento1", 5));
        Assert.IsTrue(datos.AcreditarVictoria("tesoro-intento1", 20));
        Assert.AreEqual(50, datos.monedas);
    }

    [Test]
    public void ReiniciarDatosDesdeJsonConservaSaldoComprasEquipoEIdempotencia()
    {
        var datos = new TiendaDatos();
        datos.AcreditarVictoria("victoria", 800);
        datos.Comprar(1);
        datos.Equipar(1);
        var cargado = JsonUtility.FromJson<TiendaDatos>(JsonUtility.ToJson(datos));
        cargado.Validar();
        Assert.AreEqual(300, cargado.monedas);
        Assert.AreEqual(1, cargado.equipado);
        Assert.IsTrue(cargado.Posee(1));
        Assert.IsFalse(cargado.Comprar(1));
        Assert.IsFalse(cargado.AcreditarVictoria("victoria", 800));
    }

    [Test]
    public void SaldoNoEsNegativoNiDesborda()
    {
        var datos = new TiendaDatos { monedas = -2, equipado = 9, adquiridos = 0 };
        datos.Validar();
        Assert.AreEqual(0, datos.monedas);
        Assert.AreEqual(0, datos.equipado);
        Assert.IsTrue(datos.Posee(0));
        Assert.IsFalse(datos.AcreditarVictoria("invalida", -1));
        datos.monedas = int.MaxValue;
        datos.AcreditarVictoria("max", 1);
        Assert.AreEqual(int.MaxValue, datos.monedas);
    }
}
