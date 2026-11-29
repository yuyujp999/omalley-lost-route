using UnityEngine;
using UnityEngine.UI;

// Mantiene la luz del componente original encendida sin simular hover ni seleccion.
[DisallowMultipleComponent, RequireComponent(typeof(BotonAnimadoUI))]
public class LuzArcadePausaUI : MonoBehaviour
{
    [Range(0f, 1f)] public float intensidad = 1f;
    private BotonAnimadoUI arcade;
    private Button boton;
    private Image borde;
    private void Awake()
    {
        arcade = GetComponent<BotonAnimadoUI>();
        boton = GetComponent<Button>();
    }
    private void LateUpdate()
    {
        if (!arcade.isActiveAndEnabled || arcade.imagenSuperficie == null) return;
        if (borde == null)
        {
            Transform hijo = arcade.imagenSuperficie.transform.Find("BrilloBorde");
            if (hijo == null) return;
            borde = hijo.GetComponent<Image>();
        }
        bool visible = boton.IsActive() && boton.IsInteractable() && borde.sprite != null;
        borde.enabled = visible && intensidad > 0f;
        if (!visible) return;
        Material material = borde.material;
        Vector4 efecto = material.GetVector("_Effect");
        efecto.w = intensidad;
        material.SetVector("_Effect", efecto);
        Material render = borde.materialForRendering;
        if (render != material) render.SetVector("_Effect", efecto);
    }
    private void OnDisable() { if (borde != null) borde.enabled = false; }
}
