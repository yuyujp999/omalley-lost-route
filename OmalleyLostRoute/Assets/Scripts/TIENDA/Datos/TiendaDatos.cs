using System;

/// <summary>Estado de una sola transaccion. No contiene progreso de las islas.</summary>
[Serializable]
public sealed class TiendaDatos
{
    public int version = 1;
    public int monedas;
    public int adquiridos = 1;
    public int equipado;
    public string ultimaVictoria = ""; // Ultimo intento acreditado: conservar el nombre del JSON existente.

    public static int Precio(int conjunto)
    {
        switch (conjunto)
        {
            case 0: return 0;
            case 1: return 500;
            case 2: return 750;
            case 3: return 1000;
            default: throw new ArgumentOutOfRangeException(nameof(conjunto));
        }
    }

    public void Validar()
    {
        monedas = Math.Max(0, monedas);
        adquiridos = (adquiridos & 15) | 1;
        if (!Posee(equipado)) equipado = 0;
    }

    public bool Posee(int conjunto) => conjunto >= 0 && conjunto < 4 && (adquiridos & (1 << conjunto)) != 0;

    public bool Comprar(int conjunto)
    {
        if (conjunto < 1 || conjunto > 3 || Posee(conjunto)) return false;
        int precio = Precio(conjunto);
        if (monedas < precio) return false;
        monedas -= precio;
        adquiridos |= 1 << conjunto;
        equipado = conjunto;
        return true;
    }

    public bool Equipar(int conjunto)
    {
        if (!Posee(conjunto) || equipado == conjunto) return false;
        equipado = conjunto;
        return true;
    }

    public bool AcreditarIntento(string intento, int cantidad)
    {
        if (string.IsNullOrEmpty(intento) || intento == ultimaVictoria || cantidad < 0) return false;
        monedas = (int)Math.Min(int.MaxValue, (long)monedas + cantidad);
        ultimaVictoria = intento;
        return true;
    }

    public bool AcreditarVictoria(string intento, int cantidad) => AcreditarIntento(intento, cantidad);
}
