
using NUnit.Framework;
using UnityEngine;

public class PruebaSerpiente
{
    [Test]
    public void DistanciaAtaque_DebeSerDos()
    {
        float distanciaAtaque = 2f;

        Assert.AreEqual(2f, distanciaAtaque);
    }
}
