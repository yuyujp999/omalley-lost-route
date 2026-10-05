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

    [Header("Límites de cámara")]
    public Transform leftLimit;
    public Transform rightLimit;

    [Header("Evitar movimiento accidental")]
    public bool usarLimites = true;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (cam == null)
            cam = GetComponent<Camera>();

        // ==========================================
        // POSICIÓN DESEADA
        // ==========================================

        Vector3 desiredPosition = target.position + offset;

        // ==========================================
        // BLOQUEAR ALTURA
        // ==========================================

        if (lockY)
        {
            desiredPosition.y = fixedY;
        }

        // ==========================================
        // CALCULAR MITAD DEL ANCHO DE LA CÁMARA
        // ==========================================

        float cameraHalfWidth = cam.orthographicSize * cam.aspect;

        // ==========================================
        // APLICAR LÍMITE IZQUIERDO
        // ==========================================

        if (usarLimites && leftLimit != null)
        {
            float minCameraX =
                leftLimit.position.x + cameraHalfWidth;

            desiredPosition.x = Mathf.Max(
                desiredPosition.x,
                minCameraX
            );
        }

        // ==========================================
        // APLICAR LÍMITE DERECHO
        // ==========================================

        if (usarLimites && rightLimit != null)
        {
            float maxCameraX =
                rightLimit.position.x - cameraHalfWidth;

            desiredPosition.x = Mathf.Min(
                desiredPosition.x,
                maxCameraX
            );
        }

        // ==========================================
        // MOVIMIENTO SUAVE
        // ==========================================

        Vector3 nuevaPosicion = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // ==========================================
        // SEGURIDAD:
        // VOLVER A CLAMPear DESPUÉS DEL LERP
        // ==========================================

        if (usarLimites)
        {
            float minX = float.MinValue;
            float maxX = float.MaxValue;

            if (leftLimit != null)
            {
                minX =
                    leftLimit.position.x + cameraHalfWidth;
            }

            if (rightLimit != null)
            {
                maxX =
                    rightLimit.position.x - cameraHalfWidth;
            }

            nuevaPosicion.x = Mathf.Clamp(
                nuevaPosicion.x,
                minX,
                maxX
            );
        }

        // Mantener Z
        nuevaPosicion.z = transform.position.z;

        // Mantener Y fija si está activado
        if (lockY)
        {
            nuevaPosicion.y = fixedY;
        }

        transform.position = nuevaPosicion;
    }
}