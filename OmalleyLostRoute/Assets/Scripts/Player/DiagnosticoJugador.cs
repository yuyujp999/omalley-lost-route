using Input = EntradaTeclado;
using UnityEngine;

// Pónselo al objeto Player (Add Component > DiagnosticoJugador).
// Solo escribe en la consola cuando mantienes D / derecha y el jugador
// NO avanza o RETROCEDE, y dice con qué colliders está en contacto.
// Cuando termines de probar, quítalo del Player.

[RequireComponent(typeof(Rigidbody2D))]
public class DiagnosticoJugador : MonoBehaviour
{
    [SerializeField] private float intervaloLog = 0.1f;
    [SerializeField] private int maxLogs = 60;

    private Rigidbody2D rb;
    private PlayerController controlador;

    private readonly ContactPoint2D[] contactos = new ContactPoint2D[16];

    private float ultimoX;
    private float proximoLog;
    private int logsHechos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controlador = GetComponent<PlayerController>();
        ultimoX = rb.position.x;
    }

    private void FixedUpdate()
    {
        float x = rb.position.x;
        float delta = x - ultimoX;
        ultimoX = x;

        bool derecha =
            Input.GetKey(KeyCode.D) ||
            Input.GetAxisRaw("Horizontal") > 0.1f;

        if (!derecha)
            return;

        float velocidad = controlador != null ? controlador.runSpeed : 5f;
        float esperado = velocidad * Time.fixedDeltaTime;

        bool retrocede = delta < -0.005f;
        bool bloqueado = delta < esperado * 0.3f;

        if (!bloqueado)
            return;

        if (Time.time < proximoLog || logsHechos >= maxLogs)
            return;

        proximoLog = Time.time + intervaloLog;
        logsHechos++;

        int n = rb.GetContacts(contactos);

        string texto =
            "[DIAG] " + (retrocede ? "RETROCEDE" : "BLOQUEADO") +
            " | x=" + x.ToString("F2") +
            " dx=" + delta.ToString("F3") +
            " (esperado " + esperado.ToString("F3") + ")" +
            " | vel=" + rb.linearVelocity +
            " | FPS=" + (1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f)).ToString("F0") +
            " | contactos=" + n;

        for (int i = 0; i < n; i++)
        {
            ContactPoint2D c = contactos[i];

            if (c.collider == null)
                continue;

            string lado = c.point.x < x ? "IZQ" : "DER";

            texto +=
                "\n   - " + c.collider.name +
                " | capa " + LayerMask.LayerToName(c.collider.gameObject.layer) +
                " | lado " + lado +
                " | normal " + c.normal.ToString("F2") +
                " | punto.y relativo " + (c.point.y - rb.position.y).ToString("F2") +
                " | fricción " + c.collider.friction.ToString("F2");
        }

        Debug.Log(texto);
    }
}