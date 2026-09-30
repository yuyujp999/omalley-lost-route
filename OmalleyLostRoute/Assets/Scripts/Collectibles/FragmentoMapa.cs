using UnityEngine;

public class FragmentoMapa : MonoBehaviour
{
    [Header("Progreso del mapa")]
    public ProgresoMapa progresoMapa;

    private bool recogido = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogido)
            return;

        if (other.CompareTag("Player"))
        {
            recogido = true;

            // Avisar al sistema del mapa
            progresoMapa.AgregarFragmento();

            // Desaparecer el fragmento
            gameObject.SetActive(false);

            Debug.Log("Fragmento recogido. Progreso actualizado.");
        }
    }
}