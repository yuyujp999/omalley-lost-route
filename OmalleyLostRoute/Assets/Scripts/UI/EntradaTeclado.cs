using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>Las mismas teclas del juego, leidas por el backend nuevo.</summary>
public static class EntradaTeclado
{
    private static KeyControl Tecla(KeyCode codigo)
    {
        var teclado = Keyboard.current;
        if (teclado == null) return null;
        switch (codigo)
        {
            case KeyCode.A: return teclado.aKey;
            case KeyCode.D: return teclado.dKey;
            case KeyCode.W: return teclado.wKey;
            case KeyCode.S: return teclado.sKey;
            case KeyCode.Q: return teclado.qKey;
            case KeyCode.Space: return teclado.spaceKey;
            case KeyCode.Escape: return teclado.escapeKey;
            case KeyCode.Return: return teclado.enterKey;
            case KeyCode.KeypadEnter: return teclado.numpadEnterKey;
            case KeyCode.LeftArrow: return teclado.leftArrowKey;
            case KeyCode.RightArrow: return teclado.rightArrowKey;
            case KeyCode.UpArrow: return teclado.upArrowKey;
            case KeyCode.DownArrow: return teclado.downArrowKey;
            default: return null;
        }
    }

    public static bool GetKey(KeyCode codigo) => Tecla(codigo)?.isPressed ?? false;
    public static bool GetKeyDown(KeyCode codigo) => Tecla(codigo)?.wasPressedThisFrame ?? false;
    public static float GetAxisRaw(string eje) => eje == "Horizontal"
        ? (GetKey(KeyCode.D) || GetKey(KeyCode.RightArrow) ? 1f : 0f) -
          (GetKey(KeyCode.A) || GetKey(KeyCode.LeftArrow) ? 1f : 0f) : 0f;
    public static ButtonControl BotonRaton(int boton) => Mouse.current == null ? null :
        boton == 0 ? Mouse.current.leftButton : boton == 1 ? Mouse.current.rightButton :
        boton == 2 ? Mouse.current.middleButton : null;
    public static bool GetMouseButtonDown(int boton) => BotonRaton(boton)?.wasPressedThisFrame ?? false;
    public static bool GetMouseButtonUp(int boton) => BotonRaton(boton)?.wasReleasedThisFrame ?? false;
}
