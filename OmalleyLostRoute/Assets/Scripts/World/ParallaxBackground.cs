using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [System.Serializable]
    public class Capa
    {
        public string nombre;
        public Transform transform;
        [Range(0f, 1f)] public float velocidadParallax = 0.5f;
    }

    [Tooltip("De atrás hacia adelante: cielo, mar lejano, palmeras, rocas cercanas, etc.")]
    public Capa[] capas;
    public Transform camara;

    private Vector3 ultimaPosicionCamara;

    void Start()
    {
        if (camara == null && Camera.main != null) camara = Camera.main.transform;
        if (camara != null) ultimaPosicionCamara = camara.position;
    }

    void LateUpdate()
    {
        if (camara == null) return;

        Vector3 delta = camara.position - ultimaPosicionCamara;

        foreach (var capa in capas)
        {
            if (capa.transform == null) continue;
            capa.transform.position += new Vector3(delta.x * capa.velocidadParallax, 0f, 0f);
        }

        ultimaPosicionCamara = camara.position;
    }
}
