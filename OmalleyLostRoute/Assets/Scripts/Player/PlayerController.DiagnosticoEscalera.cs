using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Instrumentacion temporal. No agrega componentes ni modifica estados,
// parametros, sprites, movimiento o tiempos del Animator.
public partial class PlayerController
{
    [Header("Diagnostico temporal de escalada (Editor / Development Build)")]
    [SerializeField] private bool diagnosticarEscalada = true;

    private bool diagEscaleraActiva;
    private int diagEscaleraNumero;
    private int diagEscaleraLogs;
    private int diagPlayCantidad;
    private int diagUpdateCantidad;
    private int diagRebobinados;
    private float diagFinEscalera = -1f;
    private float diagDistanciaEnLiberacion = -1f;
    private Vector3 diagPosicionEnLiberacion;
    private string diagFirmaAntes;
    private string diagFirmaDespues;
    private string diagFirmaRender;
    private readonly HashSet<string> diagEventos = new HashSet<string>();
    private readonly HashSet<string> diagIntervenciones = new HashSet<string>();
    private readonly HashSet<string> diagPosesSalida = new HashSet<string>();

    private bool DiagnosticoEscaleraHabilitado
    {
        get
        {
            return (Application.isEditor || Debug.isDebugBuild) &&
                diagnosticarEscalada && diagEscaleraActiva;
        }
    }

    private struct FotoEscalera
    {
        public int actual, siguiente, transicion;
        public float tiempo, tiempoSiguiente, tiempoTransicion, speed, restante;
        public bool enTransicion, parametro, tieneParametro, interno, salida, muerto;
        public string sprite;

        // El avance normal del reloj NO genera mensajes por fotograma.
        public string Firma => actual + "/" + siguiente + "/" + transicion + "/" +
            enTransicion + "/" + parametro + "/" + interno + "/" + salida + "/" +
            muerto + "/" + speed.ToString("F3") + "/" + sprite;
    }

    private void IniciarDiagnosticoEscalera()
    {
        if (!(Application.isEditor || Debug.isDebugBuild) || !diagnosticarEscalada ||
            (gameObject.scene.name != "IslaTropical" && gameObject.scene.name != "IslaPirata"))
            return;
        CerrarDiagnosticoEscalera();
        diagEscaleraActiva = true;
        diagEscaleraNumero++;
        diagEscaleraLogs = diagPlayCantidad = diagUpdateCantidad = diagRebobinados = 0;
        diagFinEscalera = -1f;
        diagDistanciaEnLiberacion = -1f;
        diagFirmaAntes = diagFirmaDespues = diagFirmaRender = null;
        diagEventos.Clear();
        diagIntervenciones.Clear();
        diagPosesSalida.Clear();
        EventoDiagnosticoEscalera("INICIO (antes de configurar parametros)", false);
        Debug.Log(PrefijoEscalera() + "CONFIG controlador=" +
            (anim != null && anim.runtimeAnimatorController != null ? anim.runtimeAnimatorController.name : "null") +
            " | clipSincronizado=" + (clipEscaleraSincronizado != null ? clipEscaleraSincronizado.name : "null") +
            " | destino=" + (destinoEscalera != null ? destinoEscalera.name : "null") +
            " | destinoCalculado=" + ObtenerPosicionFinalEscalera(destinoEscalera).ToString("F3") +
            " | velocidad=" + velocidadEscalera.ToString("F3"), this);
        StartCoroutine(ObservarFinFrameDiagnosticoEscalera());
    }

    private System.Collections.IEnumerator ObservarFinFrameDiagnosticoEscalera()
    {
        var esperar = new WaitForEndOfFrame();
        int ciclo = diagEscaleraNumero;
        while (DiagnosticoEscaleraHabilitado && ciclo == diagEscaleraNumero)
        {
            yield return esperar;
            if (ciclo == diagEscaleraNumero)
                ObservarDiagnosticoEscalera("FIN_DE_FRAME (despues de todos los LateUpdate)", true);
        }
    }

    private FotoEscalera CapturarEscalera()
    {
        FotoEscalera foto = new FotoEscalera
        {
            interno = subiendoEscalera, salida = salidaVisualEscalera, muerto = isDead,
            restante = destinoEscalera != null
                ? Vector2.Distance(transform.position, ObtenerPosicionFinalEscalera(destinoEscalera)) : -1f,
            sprite = "null"
        };
        SpriteRenderer visual = anim != null ? anim.GetComponent<SpriteRenderer>() : null;
        if (visual == null) visual = GetComponentInChildren<SpriteRenderer>();
        if (visual != null && visual.sprite != null) foto.sprite = visual.sprite.name;
        if (anim == null || !anim.isInitialized || anim.layerCount == 0) return foto;
        AnimatorStateInfo actual = anim.GetCurrentAnimatorStateInfo(0);
        foto.actual = actual.shortNameHash;
        foto.tiempo = actual.normalizedTime;
        foto.enTransicion = anim.IsInTransition(0);
        if (foto.enTransicion)
        {
            AnimatorStateInfo siguiente = anim.GetNextAnimatorStateInfo(0);
            foto.siguiente = siguiente.shortNameHash;
            foto.tiempoSiguiente = siguiente.normalizedTime;
            AnimatorTransitionInfo transicion = anim.GetAnimatorTransitionInfo(0);
            foto.transicion = transicion.fullPathHash;
            foto.tiempoTransicion = transicion.normalizedTime;
        }
        foreach (AnimatorControllerParameter parametro in anim.parameters)
        {
            if (parametro.type == AnimatorControllerParameterType.Bool &&
                parametro.name == nombreParametroSubiendo)
            {
                foto.tieneParametro = true;
                foto.parametro = anim.GetBool(parametro.nameHash);
            }
            if (parametro.name == "Speed" && parametro.type == AnimatorControllerParameterType.Float)
                foto.speed = anim.GetFloat(parametro.nameHash);
        }
        return foto;
    }

    private string NombreEstadoEscalera(int hash)
    {
        if (hash == 0) return "ninguno";
        string[] nombres = { nombreEstadoEscalera, "Omalley_Espera", "Omalley_Correr",
            "Omalley_Saltar", "Omalley_Atacar", "Omalley_Abajo", "Omalley_Muerte",
            "Omalley_Ahogado", "Omalley_EsperaEscudo 0", "Omalley_CorrerEscudo",
            "Omalley_SaltarEscudo", "Omalley_AtaqueEscudo", "CaminarMeta" };
        foreach (string nombre in nombres)
            if (Animator.StringToHash(nombre) == hash) return nombre;
        return "hash:" + hash;
    }

    private string PrefijoEscalera()
    {
        return "[ESCALERA-DIAG] " + gameObject.scene.name + " player=" + gameObject.name +
            " ciclo=" + diagEscaleraNumero + " frame=" + Time.frameCount +
            " t=" + Time.unscaledTime.ToString("F3") + " ";
    }

    private string DescribirEscalera(FotoEscalera foto)
    {
        return "actual=" + NombreEstadoEscalera(foto.actual) + "@" + foto.tiempo.ToString("F4") +
            " | siguiente=" + NombreEstadoEscalera(foto.siguiente) + "@" + foto.tiempoSiguiente.ToString("F4") +
            " | transicion=" + foto.enTransicion + " hash=" + foto.transicion +
            "@" + foto.tiempoTransicion.ToString("F4") +
            " | SubiendoEscalera=" + (foto.tieneParametro ? foto.parametro.ToString() : "NO_ENCONTRADO") +
            " | Speed=" + foto.speed.ToString("F3") + " | interno=" + foto.interno +
            " | salida=" + foto.salida + " progresoEspacialSalidaEnClip=" + tiempoSalidaEscalera.ToString("F4") +
            " frameFinSalida=" + frameFinSalidaEscalera + " | sprite=" + foto.sprite +
            " | distanciaActualAlDestino=" + foto.restante.ToString("F4") +
            " | distanciaEnLiberacion=" + diagDistanciaEnLiberacion.ToString("F4") +
            " | desplazamientoTrasLiberar=" + (diagFinEscalera >= 0f
                ? Vector2.Distance(transform.position, diagPosicionEnLiberacion).ToString("F4") : "no_liberado") +
            " | posicion=" + transform.position.ToString("F3") +
            " | muerto=" + foto.muerto + " animatorEnabled=" + (anim != null && anim.enabled);
    }

    private void EventoDiagnosticoEscalera(string evento, bool unaVez)
    {
        if (!DiagnosticoEscaleraHabilitado || (unaVez && !diagEventos.Add(evento))) return;
        Debug.Log(PrefijoEscalera() + evento + " | " + DescribirEscalera(CapturarEscalera()), this);
    }

    private void MarcarFinDiagnosticoEscalera()
    {
        if (!DiagnosticoEscaleraHabilitado) return;
        FotoEscalera foto = CapturarEscalera();
        diagDistanciaEnLiberacion = foto.restante;
        diagPosicionEnLiberacion = transform.position;
        diagFinEscalera = Time.unscaledTime;
        // Medir en el momento de liberar, no contra un destino antiguo
        // despues de devolver al jugador el movimiento o la gravedad.
        if (!foto.muerto && foto.restante > 0.031f)
            AvisarDiagnosticoEscalera("LIBERACION_CON_DISTANCIA_FISICA_PENDIENTE", foto);
        EventoDiagnosticoEscalera("POSICION_EN_LIBERACION", false);
    }

    private void ObservarDiagnosticoEscalera(string punto, bool poseFinal)
    {
        if (!DiagnosticoEscaleraHabilitado) return;
        FotoEscalera foto = CapturarEscalera();
        bool finFrame = punto.StartsWith("FIN_DE_FRAME");
        string anterior = finFrame ? diagFirmaRender : (poseFinal ? diagFirmaDespues : diagFirmaAntes);
        if (foto.Firma != anterior && diagEscaleraLogs < 160)
        {
            diagEscaleraLogs++;
            Debug.Log(PrefijoEscalera() + "CAMBIO " + punto + " | " + DescribirEscalera(foto), this);
        }
        if (finFrame) diagFirmaRender = foto.Firma;
        else if (poseFinal) diagFirmaDespues = foto.Firma;
        else diagFirmaAntes = foto.Firma;

        if (poseFinal && foto.interno && !foto.muerto)
        {
            if (foto.actual != hashCortoEstadoEscalera)
                AvisarDiagnosticoEscalera("ESTADO_AJENO_DURANTE_ESCALADA:" + NombreEstadoEscalera(foto.actual), foto);
            if (!foto.parametro)
                AvisarDiagnosticoEscalera("PARAMETRO_FALSE_MIENTRAS_INTERNO_TRUE", foto);
            if (foto.speed > 0.1f)
                AvisarDiagnosticoEscalera("SPEED_ACTIVO_DURANTE_ESCALADA", foto);
            if (!foto.salida && foto.sprite.StartsWith("subiendo_2_"))
                AvisarDiagnosticoEscalera("POSE_SALIDA_ANTES_DE_FASE_FINAL", foto);
            if (foto.salida && tiempoSalidaEscalera > 0.02f &&
                foto.actual == hashCortoEstadoEscalera && foto.sprite.StartsWith("subiendo_") &&
                !foto.sprite.StartsWith("subiendo_2_"))
                AvisarDiagnosticoEscalera("POSE_ASCENSO_EN_FASE_SALIDA", foto);
            if (finFrame && foto.salida && foto.sprite.StartsWith("subiendo_2_"))
                diagPosesSalida.Add(foto.sprite);
        }
        if (poseFinal && !foto.interno && !foto.muerto && diagFinEscalera < 0f && foto.restante > 0.031f)
            AvisarDiagnosticoEscalera("ESTADO_LIBERADO_CON_RECORRIDO_PENDIENTE", foto);
        if (!foto.interno && diagFinEscalera < 0f)
        {
            EventoDiagnosticoEscalera("INTERRUPCION (sin FIN_LOGICO; revisar muerte/desactivacion)", true);
            diagFinEscalera = Time.unscaledTime;
        }
        if (diagFinEscalera >= 0f && Time.unscaledTime - diagFinEscalera >= 0.75f)
            CerrarDiagnosticoEscalera();
    }

    private void AvisarDiagnosticoEscalera(string motivo, FotoEscalera foto)
    {
        if (diagEventos.Add(motivo))
            Debug.LogWarning(PrefijoEscalera() + "INCONSISTENCIA " + motivo + " | " + DescribirEscalera(foto), this);
    }

    private void CerrarDiagnosticoEscalera()
    {
        if (!DiagnosticoEscaleraHabilitado) return;
        Debug.Log(PrefijoEscalera() + "RESUMEN Play=" + diagPlayCantidad + " Update=" + diagUpdateCantidad +
            " retrocesosTiempo=" + diagRebobinados + " | posesSalidaObservadas=" +
            string.Join(",", diagPosesSalida) + " | cambiosPublicados=" + diagEscaleraLogs +
            " | distanciaEnLiberacion=" + diagDistanciaEnLiberacion.ToString("F4") +
            " (tope 160; eventos y resumen no se omiten). " +
            "Retroceso manual no prueba por si solo un fallo: puede ser el bucle previsto.", this);
        diagEscaleraActiva = false;
    }

    private void RegistrarIntervencionEscalera(string operacion, string origen, int linea,
        FotoEscalera antes, FotoEscalera despues, string solicitado)
    {
        if (!DiagnosticoEscaleraHabilitado) return;
        bool retroceso = antes.actual == despues.actual && despues.tiempo < antes.tiempo - 0.0001f;
        if (retroceso) diagRebobinados++;
        bool primeraSolicitud = operacion == "Animator.Play" &&
            diagIntervenciones.Add("solicitud/" + origen + "/" + solicitado.Split('@')[0]);
        if (antes.Firma == despues.Firma && !retroceso && !primeraSolicitud) return;
        string firma = operacion + origen + antes.actual + "/" + despues.actual + "/" +
            antes.sprite + "/" + despues.sprite + "/" + retroceso;
        // Una muestra por consecuencia/fuente; los totales incluyen todas.
        if (!diagIntervenciones.Add(firma) || diagEscaleraLogs >= 160) return;
        diagEscaleraLogs++;
        Debug.Log(PrefijoEscalera() + "INTERVENCION " + operacion + " origen=" + origen + ":" + linea +
            " solicitado=" + solicitado + " retroceso=" + retroceso +
            "\nANTES " + DescribirEscalera(antes) + "\nDESPUES " + DescribirEscalera(despues), this);
    }

    private void ReproducirAnimatorDiagnosticado(int estado, int capa, float tiempo,
        [CallerMemberName] string origen = "", [CallerLineNumber] int linea = 0)
    {
        bool registrar = DiagnosticoEscaleraHabilitado;
        FotoEscalera antes = registrar ? CapturarEscalera() : default;
        anim.Play(estado, capa, tiempo);
        if (!registrar) return;
        diagPlayCantidad++;
        RegistrarIntervencionEscalera("Animator.Play", origen, linea, antes, CapturarEscalera(),
            estado + "@" + tiempo.ToString("F4"));
    }

    private void ReproducirAnimatorDiagnosticado(string estado, int capa, float tiempo,
        [CallerMemberName] string origen = "", [CallerLineNumber] int linea = 0)
    {
        bool registrar = DiagnosticoEscaleraHabilitado;
        FotoEscalera antes = registrar ? CapturarEscalera() : default;
        anim.Play(estado, capa, tiempo);
        if (!registrar) return;
        diagPlayCantidad++;
        RegistrarIntervencionEscalera("Animator.Play", origen, linea, antes, CapturarEscalera(),
            estado + "@" + tiempo.ToString("F4"));
    }

    private void EvaluarAnimatorDiagnosticado(float delta,
        [CallerMemberName] string origen = "", [CallerLineNumber] int linea = 0)
    {
        bool registrar = DiagnosticoEscaleraHabilitado;
        FotoEscalera antes = registrar ? CapturarEscalera() : default;
        anim.Update(delta);
        if (!registrar) return;
        diagUpdateCantidad++;
        RegistrarIntervencionEscalera("Animator.Update", origen, linea, antes, CapturarEscalera(), delta.ToString("F4"));
    }
}
