using System;
using UnityEngine;

/// <summary>Correspondencias explicitas de sprites importados; no modifica clips ni texturas.</summary>
public sealed class ConjuntosSprites : ScriptableObject
{
    [Serializable]
    public struct Fotograma
    {
        public Sprite original;
        public Sprite azul;
        public Sprite carmesi;
        public Sprite imperial;
        public Sprite Para(int conjunto) => conjunto == 1 ? azul : conjunto == 2 ? carmesi :
            conjunto == 3 ? imperial : original;
    }

    public Fotograma[] fotogramas;
}
