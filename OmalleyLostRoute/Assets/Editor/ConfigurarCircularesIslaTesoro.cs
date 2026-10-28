#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Operates on the OPEN scene, including the user's unsaved duplicate and centers.
// Nothing runs automatically on compilation or entering Play.
public static class ConfigurarCircularesIslaTesoro
{
    struct Banco { public float izquierda, derecha, altura; public string detalle; }
    struct Plan { public Vector2 a, b; public float radio; }
    struct Agua { public float izquierda, derecha, altura; public string detalle; }
    sealed class Diagnostico
    {
        public int probados;
        public readonly Dictionary<string, int> motivos = new Dictionary<string, int>();
        public readonly Dictionary<string, int> bloqueos = new Dictionary<string, int>();
        public readonly Dictionary<string, string> detalles = new Dictionary<string, string>();
        public void Rechazar(string motivo) { if (!motivos.ContainsKey(motivo)) motivos[motivo] = 0; motivos[motivo]++; }
        public void Bloqueo(Collider2D col, Vector2 punto, Vector2 tam, bool personaje, Bounds? barrido = null)
        {
            string ruta = Ruta(col.transform);
            string celda = "";
            float techo = (barrido ?? col.bounds).max.y;
            var tm = col.GetComponent<Tilemap>();
            if (tm != null)
            {
                Vector3Int origen = tm.WorldToCell(punto);
                bool encontrado = false;
                for (int dx = -Mathf.CeilToInt(tam.x); dx <= Mathf.CeilToInt(tam.x) && !encontrado; dx++)
                for (int dy = -Mathf.CeilToInt(tam.y); dy <= Mathf.CeilToInt(tam.y) && !encontrado; dy++)
                {
                    Vector3Int c = origen + new Vector3Int(dx, dy, 0);
                    if (!tm.HasTile(c)) continue;
                    Vector3 l = tm.CellToWorld(c), r = tm.CellToWorld(c + Vector3Int.one);
                    if (r.x < punto.x - tam.x / 2 || l.x > punto.x + tam.x / 2 || r.y < punto.y - tam.y / 2 || l.y > punto.y + tam.y / 2) continue;
                    celda = " celda " + c; techo = r.y; encontrado = true;
                }
            }
            string clave = ruta + celda + (personaje ? " [espacio del Player]" : " [plataforma]");
            if (!bloqueos.ContainsKey(clave)) bloqueos[clave] = 0;
            bloqueos[clave]++;
            float subida = Mathf.Max(.05f, techo - (punto.y - tam.y / 2) + .1f);
            detalles[clave] = "punto " + punto.ToString("F2") + "; bounds " + (barrido ?? col.bounds) +
                "; para liberar esta muestra por arriba: subir " + subida.ToString("F2") +
                " unidades, o apartar ese obstaculo del barrido. Requiere volver a validar saltos y agua.";
        }
        public string Resumen()
        {
            var sb = new StringBuilder("Candidatos: " + probados + ". Rechazos: ");
            foreach (var m in motivos.OrderByDescending(x => x.Value)) sb.Append(m.Key + "=" + m.Value + "; ");
            sb.AppendLine();
            foreach (var b in bloqueos.OrderByDescending(x => x.Value).Take(8)) sb.AppendLine(b.Key + " (" + b.Value + " rechazos): " + detalles[b.Key]);
            return sb.ToString();
        }
    }
    const float Velocidad = 60f;
    static string Ruta(Transform t) => t.parent == null ? t.name : Ruta(t.parent) + "/" + t.name;

    [MenuItem("Tools/Isla Tesoro/Configurar pareja circular y guardar")]
    public static void Configurar()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Sal de Play Mode antes de configurar.");
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "IslaTesoro" || !scene.path.EndsWith("/IslaTesoro.unity"))
            throw new InvalidOperationException("Abre IslaTesoro antes de ejecutar esta herramienta.");
        var objetos = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
        Transform ta = Unico(objetos, "PlataformaMovil_1", true);
        Transform tb = Unico(objetos, "PlataformaMovil_1 (1)", true);
        var a = ta.GetComponent<PlataformaMovil>();
        var b = tb.GetComponent<PlataformaMovil>();
        if (a == null || b == null) throw new InvalidOperationException("Ambas plataformas deben conservar PlataformaMovil.");
        if (ta.IsChildOf(tb) || tb.IsChildOf(ta)) throw new InvalidOperationException("Las plataformas no pueden ser hijas entre si.");
        Physics2D.SyncTransforms();
        Bounds ba = Limites(ta), bb = Limites(tb);
        var suelo = objetos.Select(t => t.GetComponent<Tilemap>()).FirstOrDefault(t => t != null && t.name == "SueloTropical");
        if (suelo == null || suelo.GetComponent<TilemapCollider2D>() == null)
            throw new InvalidOperationException("No se encontro SueloTropical con su collider.");
        var player = objetos.Select(t => t.GetComponent<PlayerController>()).FirstOrDefault(t => t != null);
        if (player == null) throw new InvalidOperationException("No se encontro el Player para calcular los saltos.");
        var playerBody = player.GetComponent<Rigidbody2D>();
        float gravedad = Mathf.Abs(Physics2D.gravity.y * playerBody.gravityScale);
        if (gravedad <= 0f || player.runSpeed <= 0f || player.jumpForce <= 0f)
            throw new InvalidOperationException("Los parametros del Player no permiten verificar saltos balisticos.");
        var bancos = Bancos(suelo);
        var obstaculos = objetos.SelectMany(t => t.GetComponents<Collider2D>())
            .Where(c => c.enabled && !c.isTrigger && c.gameObject.activeInHierarchy &&
                !c.transform.IsChildOf(ta) && !c.transform.IsChildOf(tb) &&
                !c.transform.IsChildOf(player.transform)).Distinct().ToArray();
        var aguas = LeerAgua(objetos);
        var camara = objetos.Select(t => t.GetComponent<Camera>()).FirstOrDefault(c => c != null && c.CompareTag("MainCamera"));
        var pc = player.GetComponent<Collider2D>();
        Vector2 tamPlayer = pc != null ? (Vector2)pc.bounds.size : new Vector2(1.44f, 1.98f);
        var diagnostico = new Diagnostico();
        Debug.Log("Dimensiones reales: A " + ba + ", offset raiz " + (ba.center - ta.position) +
            "; B " + bb + ", offset raiz " + (bb.center - tb.position) +
            "; Player " + tamPlayer + "; salto " + player.jumpForce + ", velocidad " + player.runSpeed +
            ", gravedad " + gravedad + ". Se prueban radios 2/1.5/1/.75/.5/.35 y separaciones .4/.7/1/1.3.");
        Plan? elegido = null;
        // Ordered search: prefer radius 2, then smaller circles. No scene mutation during search.
        try
        {
            foreach (float radio in new[] { 2f, 1.5f, 1f, .75f, .5f, .35f })
            {
                if (elegido.HasValue) break;
                for (int k = 0; k + 1 < bancos.Count && !elegido.HasValue; k++)
                {
                    Banco izq = bancos[k], der = bancos[k + 1];
                    float hueco = der.izquierda - izq.derecha;
                    if (hueco < Mathf.Max(ba.size.x, bb.size.x) + .4f || hueco > 26f) continue;
                    if (EditorUtility.DisplayCancelableProgressBar("Pareja circular", "Radio " + radio + "; hueco X " + izq.derecha.ToString("F2") + " a " + der.izquierda.ToString("F2"), k / (float)bancos.Count))
                    { Debug.Log("Busqueda cancelada. Escena sin cambios."); return; }
                    foreach (float margen in new[] { .4f, .7f, 1f, 1.3f })
                    {
                        if (elegido.HasValue) break;
                        // Horizontal envelopes are exact here: equal radii, same Y, opposite phases.
                        float separacion = 2f * radio + (ba.size.x + bb.size.x) / 2f + margen;
                        for (float desplazamiento = 0; desplazamiento <= 3.5f && !elegido.HasValue; desplazamiento += .5f)
                        foreach (float signo in desplazamiento == 0 ? new[] { 1f } : new[] { -1f, 1f })
                        {
                            if (elegido.HasValue) break;
                            for (float y = Mathf.Min(izq.altura, der.altura) - .5f; y <= Mathf.Max(izq.altura, der.altura) + radio + 1f; y += .25f)
                            {
                                diagnostico.probados++;
                                float medio = (izq.derecha + der.izquierda) * .5f + desplazamiento * signo;
                                var plan = new Plan { a = new Vector2(medio - separacion / 2f, y), b = new Vector2(medio + separacion / 2f, y), radio = radio };
                                if (camara != null && camara.orthographic)
                                {
                                    float minimo = camara.transform.position.y - camara.orthographicSize + .15f;
                                    float maximo = camara.transform.position.y + camara.orthographicSize - .15f;
                                    if (y - radio - Mathf.Max(ba.extents.y, bb.extents.y) < minimo ||
                                        y + radio + Mathf.Max(ba.extents.y, bb.extents.y) + tamPlayer.y > maximo)
                                    { diagnostico.Rechazar("encuadre vertical de " + camara.name); continue; }
                                }
                                string aguaError;
                                if (!SobreAgua(aguas, plan, ba.size, bb.size, out aguaError)) { diagnostico.Rechazar(aguaError); continue; }
                                if (!Salto(izq, plan.a, ba.size, radio, true, player.runSpeed, player.jumpForce, gravedad, tamPlayer, obstaculos, diagnostico)) { diagnostico.Rechazar("entrada desde " + izq.detalle + " borde X=" + izq.derecha.ToString("F2") + " Y=" + izq.altura.ToString("F2")); continue; }
                                if (!Salto(der, plan.b, bb.size, radio, false, player.runSpeed, player.jumpForce, gravedad, tamPlayer, obstaculos, diagnostico)) { diagnostico.Rechazar("salida hacia " + der.detalle + " borde X=" + der.izquierda.ToString("F2") + " Y=" + der.altura.ToString("F2")); continue; }
                                if (!Transferencia(plan, ba.size, bb.size, player.runSpeed, player.jumpForce, gravedad, tamPlayer, obstaculos, diagnostico)) { diagnostico.Rechazar("salto A a B"); continue; }
                                if (!Libre(plan, ba.size, bb.size, tamPlayer, obstaculos, diagnostico)) { diagnostico.Rechazar("colision o espacio del personaje"); continue; }
                                elegido = plan;
                                break;
                            }
                        }
                    }
                }
            }
        }
        finally { EditorUtility.ClearProgressBar(); }
        if (!elegido.HasValue)
        {
            Debug.LogError("No hay configuracion aprobada dentro de los rangos probados. No se modifico ni guardo la escena.\n" + diagnostico.Resumen() +
                "Si predomina agua/encuadre: se necesita mas altura visible libre o menor radio. Si predomina salto: acercar los bordes de apoyo o liberar una zona mas cercana al terreno. Los bloqueos incluyen ruta, coordenadas y ajuste local necesario; no se elimina ningun objeto.");
            return;
        }
        string carpeta = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Backups"));
        Directory.CreateDirectory(carpeta);
        string copia = Path.Combine(carpeta, "IslaTesoro-antes-pareja-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".unity");
        // SaveAsCopy preserves unsaved user objects too, without changing the open scene path.
        if (!EditorSceneManager.SaveScene(scene, copia, true)) throw new IOException("No se pudo crear la copia de seguridad.");
        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configurar pareja circular IslaTesoro");
        try
        {
            Transform ca = Centro(objetos, "CentroCircular_A");
            Transform cb = Centro(objetos, "CentroCircular_B");
            if (ca == cb || ca == ta || ca == tb || cb == ta || cb == tb)
                throw new InvalidOperationException("Referencias de centros invalidas.");
            NormalizarPivote(ta, ba.center);
            NormalizarPivote(tb, bb.center);
            var plan = elegido.Value;
            Preparar(a, b, ca, plan.a, plan.radio, 180f, PlataformaMovil.TipoMovimiento.CircularDerecha);
            Preparar(b, a, cb, plan.b, plan.radio, 0f, PlataformaMovil.TipoMovimiento.CircularIzquierda);
            Physics2D.SyncTransforms();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar IslaTesoro.");
            Undo.CollapseUndoOperations(grupo);
            Selection.objects = new UnityEngine.Object[] { a.gameObject, b.gameObject };
            Debug.Log("Pareja configurada y GUARDADA. Centros: " + plan.a + " / " + plan.b +
                ". Radio " + plan.radio + ", velocidad 60, fases A=180/B=0. Copia: " + copia +
                ". Calculo balistico aprobado; verificar transporte y saltos reales en Play.");
        }
        catch { Undo.RevertAllDownToGroup(grupo); throw; }
    }

    static Transform Unico(Transform[] todos, string nombre, bool obligatorio)
    {
        var encontrados = todos.Where(t => t.name == nombre).ToArray();
        if (encontrados.Length > 1 || (obligatorio && encontrados.Length != 1))
            throw new InvalidOperationException("Debe existir exactamente un objeto llamado " + nombre + ". No se crearon duplicados.");
        return encontrados.FirstOrDefault();
    }
    static Transform Centro(Transform[] todos, string nombre)
    {
        Transform t = Unico(todos, nombre, false);
        if (t == null) { var g = new GameObject(nombre); Undo.RegisterCreatedObjectUndo(g, "Crear centro"); t = g.transform; }
        Undo.SetTransformParent(t, null, "Centro independiente");
        return t;
    }
    static Bounds Limites(Transform t)
    {
        var cols = t.GetComponentsInChildren<Collider2D>().Where(c => c.enabled && !c.isTrigger).ToArray();
        if (cols.Length == 0) throw new InvalidOperationException(t.name + " no tiene collider fisico activo.");
        Bounds b = cols[0].bounds;
        foreach (var c in cols) b.Encapsulate(c.bounds);
        if (b.size.x <= 0 || b.size.y <= 0) throw new InvalidOperationException("Collider sin limites validos: " + t.name);
        return b;
    }
    static void NormalizarPivote(Transform t, Vector3 centro)
    {
        // Preserve every child's WORLD position and each root collider's WORLD shape.
        var hijos = t.Cast<Transform>().ToArray();
        var posiciones = hijos.Select(h => h.position).ToArray();
        var cols = t.GetComponents<Collider2D>();
        Vector2 deltaLocal = t.InverseTransformVector(centro - t.position);
        Undo.RecordObject(t, "Centrar raiz");
        Undo.RecordObjects(hijos.Cast<UnityEngine.Object>().ToArray(), "Conservar sprites");
        Undo.RecordObjects(cols.Cast<UnityEngine.Object>().ToArray(), "Conservar colliders");
        t.position = centro;
        for (int i = 0; i < hijos.Length; i++) hijos[i].position = posiciones[i];
        foreach (var c in cols) { c.offset -= deltaLocal; PrefabUtility.RecordPrefabInstancePropertyModifications(c); }
        foreach (var h in hijos) PrefabUtility.RecordPrefabInstancePropertyModifications(h);
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }
    static void Preparar(PlataformaMovil p, PlataformaMovil pareja, Transform centro, Vector2 posicion, float radio, float fase, PlataformaMovil.TipoMovimiento tipo)
    {
        Undo.RecordObject(centro, "Colocar centro");
        centro.position = new Vector3(posicion.x, posicion.y, p.transform.position.z);
        Undo.RecordObject(p.gameObject, "Activar plataforma");
        p.gameObject.SetActive(true);
        Undo.RecordObject(p, "Configurar circulo");
        p.tipoMovimiento = tipo; p.radioCircular = radio; p.velocidadCircular = Velocidad;
        p.centroCircular = centro; p.desfaseAngular = fase; p.sincronizarCircular = true;
        p.plataformaPareja = pareja; p.llevarJugador = true; p.enabled = true;
        Undo.RecordObject(p.transform, "Colocar plataforma");
        p.transform.position = centro.position + Vector3.right * (fase == 0f ? radio : -radio);
        var rb = p.GetComponent<Rigidbody2D>();
        if (rb == null) rb = Undo.AddComponent<Rigidbody2D>(p.gameObject);
        Undo.RecordObject(rb, "Configurar Rigidbody");
        rb.bodyType = RigidbodyType2D.Kinematic; rb.simulated = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        PrefabUtility.RecordPrefabInstancePropertyModifications(p);
        PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(rb);
        PrefabUtility.RecordPrefabInstancePropertyModifications(centro);
        EditorUtility.SetDirty(p);
    }
    static List<Banco> Bancos(Tilemap tm)
    {
        var columnas = new SortedDictionary<int, int>();
        foreach (var c in tm.cellBounds.allPositionsWithin)
            if (tm.HasTile(c) && (!columnas.ContainsKey(c.x) || c.y > columnas[c.x])) columnas[c.x] = c.y;
        var salida = new List<Banco>();
        foreach (var c in columnas)
        {
            Vector3 l = tm.CellToWorld(new Vector3Int(c.Key, c.Value + 1, 0));
            Vector3 r = tm.CellToWorld(new Vector3Int(c.Key + 1, c.Value + 1, 0));
            if (salida.Count > 0 && Mathf.Abs(salida[salida.Count - 1].derecha - l.x) < .01f && Mathf.Abs(salida[salida.Count - 1].altura - l.y) < .01f)
            { var b = salida[salida.Count - 1]; b.derecha = r.x; salida[salida.Count - 1] = b; }
            else salida.Add(new Banco { izquierda = l.x, derecha = r.x, altura = l.y, detalle = Ruta(tm.transform) + " desde celda " + new Vector3Int(c.Key, c.Value, 0) });
        }
        return salida;
    }
    static Vector2 Orbita(Vector2 c, float grados, float radio) => c + radio * new Vector2(Mathf.Cos(grados * Mathf.Deg2Rad), Mathf.Sin(grados * Mathf.Deg2Rad));
    static List<Agua> LeerAgua(Transform[] objetos)
    {
        var salida = new List<Agua>();
        foreach (var tm in objetos.Select(t => t.GetComponent<Tilemap>()).Where(t => t != null))
        foreach (var celda in tm.cellBounds.allPositionsWithin)
        {
            var tile = tm.GetTile(celda);
            if (tile == null || tile.name.IndexOf("Agua", StringComparison.OrdinalIgnoreCase) < 0) continue;
            Vector3 l = tm.CellToWorld(celda), r = tm.CellToWorld(celda + Vector3Int.one);
            salida.Add(new Agua { izquierda = l.x, derecha = r.x, altura = r.y, detalle = Ruta(tm.transform) + " celda " + celda });
        }
        return salida;
    }
    static bool SobreAgua(List<Agua> aguas, Plan p, Vector2 a, Vector2 b, out string motivo)
    {
        bool encontrada = false;
        float izquierda = p.a.x - p.radio - a.x / 2f, derecha = p.b.x + p.radio + b.x / 2f;
        foreach (var agua in aguas)
        {
            if (agua.derecha <= izquierda || agua.izquierda >= derecha) continue;
            encontrada = true;
            // Check the local lower arc above this water column, not the lowest point of the entire circle.
            foreach (var item in new[] { (centro: p.a, tam: a), (centro: p.b, tam: b) })
            {
                float dx = Mathf.Max(0f, Mathf.Max(agua.izquierda - item.centro.x - item.tam.x / 2f, item.centro.x - item.tam.x / 2f - agua.derecha));
                if (dx > p.radio) continue;
                float fondo = item.centro.y - Mathf.Sqrt(Mathf.Max(0f, p.radio * p.radio - dx * dx)) - item.tam.y / 2f;
                if (agua.altura + .05f > fondo)
                { motivo = "agua " + agua.detalle + " (techo Y=" + agua.altura.ToString("F2") + ")"; return false; }
            }
        }
        motivo = "sin agua bajo el cruce";
        return encontrada;
    }
    static bool Libre(Plan p, Vector2 tamA, Vector2 tamB, Vector2 tamPlayer, Collider2D[] obstaculos, Diagnostico diagnostico)
    {
        float reserva = 2f * p.radio + (tamA.x + tamB.x) / 2f + .15f;
        if (Vector2.Distance(p.a, p.b) < reserva) return false;
        // Sampling plus movement-sized inflation covers the entire orbit conservatively.
        const float paso = 5f;
        float inflado = 2f * p.radio * Mathf.Sin(paso * Mathf.Deg2Rad / 4f);
        var permitidos = new HashSet<Collider2D>(obstaculos);
        var resultados = new List<Collider2D>();
        var filtro = ContactFilter2D.noFilter; filtro.useTriggers = false;
        for (float ang = 0; ang < 360; ang += paso)
        {
            Vector2 pa = Orbita(p.a, ang, p.radio), pb = Orbita(p.b, 180f - ang, p.radio);
            foreach (var punto in new[] { pa, pb })
            {
                resultados.Clear();
                Vector2 tam = punto == pa ? tamA : tamB;
                Physics2D.OverlapBox(punto, tam + Vector2.one * (2f * inflado), 0f, filtro, resultados);
                var colision = resultados.FirstOrDefault(c => permitidos.Contains(c));
                if (colision != null) { diagnostico.Bloqueo(colision, punto, tam, false); return false; }
                Vector2 cabeza = punto + Vector2.up * (tam.y / 2f + tamPlayer.y / 2f + .05f);
                resultados.Clear();
                Physics2D.OverlapBox(cabeza, tamPlayer + Vector2.one * (2f * inflado), 0f, filtro, resultados);
                colision = resultados.FirstOrDefault(c => permitidos.Contains(c));
                if (colision != null) { diagnostico.Bloqueo(colision, cabeza, tamPlayer, true); return false; }
            }
        }
        // Other moving platforms occupy more than their current position.
        foreach (var c in obstaculos)
        {
            var movil = c.GetComponentInParent<PlataformaMovil>();
            if (movil == null) continue;
            Bounds barrido = c.bounds;
            float d = Mathf.Abs(movil.distancia);
            Vector3 delta = Vector3.zero;
            bool circular = false;
            if (movil.tipoMovimiento == PlataformaMovil.TipoMovimiento.Horizontal) delta = Vector3.right * d;
            else if (movil.tipoMovimiento == PlataformaMovil.TipoMovimiento.VerticalArriba) delta = Vector3.up * d;
            else if (movil.tipoMovimiento == PlataformaMovil.TipoMovimiento.VerticalAbajo) delta = Vector3.down * d;
            else
            {
                Vector3 centro = movil.centroCircular != null ? movil.centroCircular.position : movil.transform.position - Vector3.right * movil.radioCircular;
                barrido.center = centro + (c.bounds.center - movil.transform.position);
                barrido.Expand(2f * Mathf.Abs(movil.radioCircular));
                circular = true;
            }
            if (!circular) { var extremo = c.bounds; extremo.center += delta; barrido.Encapsulate(extremo); }
            for (float ang = 0; ang < 360; ang += paso)
            {
                var cajaA = new Bounds(Orbita(p.a, ang, p.radio), tamA + Vector2.one * (2f * inflado));
                var cajaB = new Bounds(Orbita(p.b, 180f - ang, p.radio), tamB + Vector2.one * (2f * inflado));
                if (cajaA.Intersects(barrido) || cajaB.Intersects(barrido))
                { diagnostico.Bloqueo(c, cajaA.Intersects(barrido) ? (Vector2)cajaA.center : (Vector2)cajaB.center, cajaA.Intersects(barrido) ? tamA : tamB, false, barrido); return false; }
                var cabezaA = new Bounds(cajaA.center + Vector3.up * (tamA.y / 2f + tamPlayer.y / 2f + .05f), tamPlayer + Vector2.one * (2f * inflado));
                var cabezaB = new Bounds(cajaB.center + Vector3.up * (tamB.y / 2f + tamPlayer.y / 2f + .05f), tamPlayer + Vector2.one * (2f * inflado));
                if (cabezaA.Intersects(barrido) || cabezaB.Intersects(barrido))
                { diagnostico.Bloqueo(c, cabezaA.Intersects(barrido) ? (Vector2)cabezaA.center : (Vector2)cabezaB.center, tamPlayer, true, barrido); return false; }
            }
        }
        return true;
    }
    static bool VueloLibre(Vector2 inicio, Vector2 fin, float tiempo, float impulso, float gravedad, Vector2 tam, Collider2D[] obstaculos, Diagnostico diagnostico)
    {
        var permitidos = new HashSet<Collider2D>(obstaculos);
        var encontrados = new List<Collider2D>();
        var filtro = ContactFilter2D.noFilter; filtro.useTriggers = false;
        const int muestras = 32;
        for (int i = 1; i < muestras; i++)
        {
            float t = tiempo * i / muestras;
            Vector2 pies = new Vector2(Mathf.Lerp(inicio.x, fin.x, t / tiempo), inicio.y + impulso * t - .5f * gravedad * t * t);
            encontrados.Clear();
            Physics2D.OverlapBox(pies + Vector2.up * (tam.y / 2f + .03f), tam * .98f, 0f, filtro, encontrados);
            var bloqueo = encontrados.FirstOrDefault(c => permitidos.Contains(c));
            if (bloqueo != null) { diagnostico.Bloqueo(bloqueo, pies + Vector2.up * tam.y / 2f, tam, true); return false; }
        }
        return true;
    }
    static bool Salto(Banco banco, Vector2 centro, Vector2 tam, float radio, bool entrada, float rapidez, float impulso, float gravedad, Vector2 tamPlayer, Collider2D[] obstaculos, Diagnostico diagnostico)
    {
        // Find a departure/arrival window using the Player's unchanged ballistic parameters.
        for (float t = 0; t < 6f; t += .05f)
        for (float vuelo = .15f; vuelo <= 1.1f; vuelo += .025f)
        {
            Vector2 plataforma = Orbita(centro, entrada ? 180f - Velocidad * (t + vuelo) : Velocidad * t, radio);
            float saltoY = impulso * vuelo - .5f * gravedad * vuelo * vuelo;
            float desdeY = entrada ? banco.altura : plataforma.y + tam.y / 2f;
            float haciaY = entrada ? plataforma.y + tam.y / 2f : banco.altura;
            if (Mathf.Abs(desdeY + saltoY - haciaY) > .12f || impulso - gravedad * vuelo >= 0f) continue;
            float distancia = entrada ? plataforma.x - tam.x / 2f - banco.derecha : banco.izquierda - plataforma.x - tam.x / 2f;
            if (distancia < .1f || distancia + tamPlayer.x / 2f + .2f >= rapidez * vuelo) continue;
            Vector2 inicio = entrada ? new Vector2(banco.derecha - tamPlayer.x / 2f - .05f, desdeY)
                : new Vector2(plataforma.x + tam.x / 2f - tamPlayer.x / 2f - .05f, desdeY);
            Vector2 fin = entrada ? new Vector2(plataforma.x - tam.x / 2f + tamPlayer.x / 2f + .05f, haciaY)
                : new Vector2(banco.izquierda + tamPlayer.x / 2f + .05f, haciaY);
            if (fin.x - inicio.x <= rapidez * vuelo && VueloLibre(inicio, fin, vuelo, impulso, gravedad, tamPlayer, obstaculos, diagnostico)) return true;
        }
        return false;
    }
    static bool Transferencia(Plan p, Vector2 a, Vector2 b, float rapidez, float impulso, float gravedad, Vector2 tamPlayer, Collider2D[] obstaculos, Diagnostico diagnostico)
    {
        for (float t = 0; t < 6; t += .05f)
        for (float vuelo = .2f; vuelo < 1.1f; vuelo += .025f)
        {
            Vector2 desde = Orbita(p.a, 180 - Velocidad * t, p.radio);
            Vector2 hacia = Orbita(p.b, Velocidad * (t + vuelo), p.radio);
            float altura = impulso * vuelo - .5f * gravedad * vuelo * vuelo;
            float distancia = hacia.x - b.x / 2f - (desde.x + a.x / 2f);
            if (impulso - gravedad * vuelo >= 0 || Mathf.Abs(desde.y + a.y / 2f + altura - hacia.y - b.y / 2f) >= .12f) continue;
            Vector2 inicio = new Vector2(desde.x + a.x / 2f - tamPlayer.x / 2f - .05f, desde.y + a.y / 2f);
            Vector2 fin = new Vector2(hacia.x - b.x / 2f + tamPlayer.x / 2f + .05f, hacia.y + b.y / 2f);
            if (fin.x >= inicio.x && fin.x - inicio.x < rapidez * vuelo && VueloLibre(inicio, fin, vuelo, impulso, gravedad, tamPlayer, obstaculos, diagnostico)) return true;
        }
        return false;
    }
}
#endif
