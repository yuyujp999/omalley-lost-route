using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Jugador")]
    public Transform target;

    [Header("Movimiento de cámara")]
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(2f, 1f, -10f);

    [Header("Bloquear altura")]
    public bool lockY = true;
    public float fixedY = 1f;

    [Header("Límite izquierdo")]
    public Transform leftLimit;

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = target.position + offset;

        // Mantener la cámara a una altura fija
        if (lockY)
        {
            desiredPosition.y = fixedY;
        }

        // Calcular el ancho que ve la cámara
        Camera cam = GetComponent<Camera>();

        float cameraHalfWidth =
            cam.orthographicSize * cam.aspect;

        // Límite izquierdo de la cámara
        float minCameraX =
            leftLimit.position.x + cameraHalfWidth;

        // Impedir que la cámara salga por la izquierda
        desiredPosition.x = Mathf.Max(
            desiredPosition.x,
            minCameraX
        );

        // Movimiento suave
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}