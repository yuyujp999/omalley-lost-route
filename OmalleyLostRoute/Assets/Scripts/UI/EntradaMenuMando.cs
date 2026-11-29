using Input = EntradaTeclado;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Un solo modulo procesa raton, teclado y mando. El raton conserva BaseInput.</summary>
public sealed class EntradaMenuMando : BaseInput
{
    public NavegacionMandoUI navegacion;
    // El modulo conserva la navegacion existente en escritorio sin consultar Input Legacy.
    public override bool mousePresent => UnityEngine.InputSystem.Mouse.current != null;
    public override Vector2 mousePosition => UnityEngine.InputSystem.Mouse.current?.position.ReadValue() ?? Vector2.zero;
    public override Vector2 mouseScrollDelta => (UnityEngine.InputSystem.Mouse.current?.scroll.ReadValue() ?? Vector2.zero) / 120f;
    public override bool GetMouseButton(int button) => Input.BotonRaton(button)?.isPressed ?? false;
    public override bool GetMouseButtonDown(int button) => Input.GetMouseButtonDown(button);
    public override bool GetMouseButtonUp(int button) => Input.GetMouseButtonUp(button);
    public override bool touchSupported => false; // Android utiliza InputSystemUIInputModule.
    public override int touchCount => 0;

    public override float GetAxisRaw(string axisName)
    {
        if (navegacion == null || !navegacion.TienePanel) return 0f;
        bool horizontal = axisName == "Horizontal";
        if (!horizontal && axisName != "Vertical") return 0f;
        float teclado = horizontal
            ? (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 :
                Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? -1 : 0)
            : (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) ? 1 :
                Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) ? -1 : 0);
        float mando = horizontal ? EntradaMando.Direccion.x : EntradaMando.Direccion.y;
        return teclado != 0f ? teclado : Mathf.Abs(mando) >= 0.5f ? Mathf.Sign(mando) : 0f;
    }

    public override bool GetButtonDown(string buttonName)
    {
        // Cancel se resuelve una sola vez por el controlador del panel.
        if (buttonName == "Cancel") return false;
        if (buttonName == "Submit")
            return navegacion != null && navegacion.PuedeConfirmar &&
                !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonUp(0) &&
                !EntradaMando.Cancelar && !EntradaMando.Pausa && !Input.GetKeyDown(KeyCode.Escape) &&
                (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
                 Input.GetKeyDown(KeyCode.Space) || EntradaMando.Confirmar);
        if (buttonName == "Horizontal")
            return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) ||
                Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D);
        if (buttonName == "Vertical")
            return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S);
        return false;
    }
}
