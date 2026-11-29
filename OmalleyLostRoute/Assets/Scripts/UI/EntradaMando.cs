using Input = EntradaTeclado;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Controles fisicos normalizados por Unity, sin indices de joystick por fabricante.</summary>
public static class EntradaMando
{
    public static bool Conectado
    {
        get
        {
            foreach (Gamepad pad in Gamepad.all)
                if (pad.added && pad.enabled) return true;
            return false;
        }
    }

    public static Vector2 Direccion
    {
        get
        {
            Vector2 resultado = Vector2.zero;
            foreach (Gamepad pad in Gamepad.all)
            {
                Vector2 valor = pad.dpad.ReadValue();
                if (valor == Vector2.zero) valor = pad.leftStick.ReadValue();
                if (valor.sqrMagnitude > resultado.sqrMagnitude) resultado = valor;
            }
            return resultado;
        }
    }

    public static bool Confirmar => Pulsado(0);
    public static bool Cancelar => Pulsado(1);
    public static bool Atacar => Pulsado(2);
    public static bool Pausa => Pulsado(3);
    public static bool Agacharse
    {
        get
        {
            foreach (Gamepad pad in Gamepad.all)
                if (pad.buttonEast.isPressed) return true;
            return false;
        }
    }

    private static bool Pulsado(int accion)
    {
        foreach (Gamepad pad in Gamepad.all)
        {
            var boton = accion == 0 ? pad.buttonSouth : accion == 1 ? pad.buttonEast :
                accion == 2 ? pad.buttonWest : pad.startButton;
            if (boton.wasPressedThisFrame) return true;
        }
        return false;
    }

    // Las teclas conservan prioridad. Se evita leer los mismos mandos por dos backends.
    public static float Horizontal
    {
        get
        {
            if (Input.GetKey(KeyCode.A)) return -1f;
            if (Input.GetKey(KeyCode.D)) return 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) return -1f;
            if (Input.GetKey(KeyCode.RightArrow)) return 1f;
            return Direccion.x;
        }
    }
}
