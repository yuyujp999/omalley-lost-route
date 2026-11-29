using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class TiendaIntegracionTests
{
    private const string Clave = "OMalley.Tienda.v1", Progreso = "OMalley.ProgresoIslas.v1";
    private const string Sesion = "TiendaQA.";
    private static Type Tipo(string nombre) => Type.GetType(nombre + ", Assembly-CSharp", true);
    private readonly List<string> erroresNuevos = new List<string>();

    private void RegistrarLog(string mensaje, string pila, LogType tipo)
    {
        if (tipo != LogType.Error && tipo != LogType.Exception && tipo != LogType.Assert) return;
        // Defectos previos de las islas, ajenos a la tienda. Se documentan, no se ocultan.
        bool previo = tipo == LogType.Error &&
            (mensaje.StartsWith("CANGREJO:") && mensaje.Contains("CangrejoMovimiento") ||
             mensaje.StartsWith("Cannot change the sibling position of GameObject 'TituloIslaFallida'") ||
             mensaje.StartsWith("Cannot change the sibling position of GameObject 'TituloIslaCompletada'"));
        if (previo)
        {
            Directory.CreateDirectory("Temp/TiendaQA");
            File.AppendAllText("Temp/TiendaQA/problemas-previos.txt", mensaje + "\n" + pila + "\n");
        }
        else erroresNuevos.Add(mensaje + "\n" + pila);
    }
    private static object Llamar(object objeto, string metodo, params object[] args) =>
        objeto.GetType().GetMethod(metodo, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                null, args.Select(a => a.GetType()).ToArray(), null)
            .Invoke(objeto, args);
    private static object Campo(object objeto, string nombre) => objeto.GetType().GetField(nombre,
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(objeto);
    private static void Establecer(object objeto, string nombre, object valor) => objeto.GetType().GetField(nombre,
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).SetValue(objeto, valor);
    private static Component Buscar(string nombre) => UnityEngine.Object.FindObjectsByType(
        Tipo(nombre), FindObjectsInactive.Include).Cast<Component>().First();
    private static TiendaDatos Leer() => JsonUtility.FromJson<TiendaDatos>(PlayerPrefs.GetString(Clave, "{}"));
    private static Bounds AreaDibujada(Image imagen)
    {
        Canvas.ForceUpdateCanvases();
        var mesh = imagen.canvasRenderer.GetMesh();
        Assert.IsNotNull(mesh);
        var area = mesh.bounds;
        Assert.Greater(area.size.x, 0);
        return area;
    }

    private static Bounds AreaVisibleBoton(Image imagen, Rect visible)
    {
        Bounds area = AreaDibujada(imagen);
        Sprite sprite = imagen.overrideSprite;
        Vector4 padding = UnityEngine.Sprites.DataUtility.GetPadding(sprite);
        Vector2 minimo = new Vector2(padding.x, padding.y);
        Vector2 extension = sprite.rect.size - minimo - new Vector2(padding.z, padding.w);
        Vector2 escala = new Vector2(area.size.x / extension.x, area.size.y / extension.y);
        return new Bounds((Vector2)area.min + Vector2.Scale(visible.center - minimo, escala),
            Vector2.Scale(visible.size, escala));
    }

    private static void ComprobarEstadosBoton(Component accion, Sprite esperado)
    {
        var imagen = accion.GetComponent<Image>();
        var boton = accion.GetComponent<Button>();
        var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        ExecuteEvents.Execute(accion.gameObject, e, ExecuteEvents.pointerEnterHandler);
        Assert.AreSame(esperado, imagen.overrideSprite);
        ExecuteEvents.Execute(accion.gameObject, e, ExecuteEvents.pointerDownHandler);
        Assert.AreSame(esperado, imagen.overrideSprite);
        ExecuteEvents.Execute(accion.gameObject, e, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(accion.gameObject, e, ExecuteEvents.pointerExitHandler);
        EventSystem.current.SetSelectedGameObject(accion.gameObject);
        Assert.AreSame(esperado, imagen.overrideSprite);
        boton.interactable = false;
        Assert.AreSame(esperado, imagen.overrideSprite);
        boton.interactable = true;
        EventSystem.current.SetSelectedGameObject(null);
        Assert.AreSame(esperado, imagen.overrideSprite);
    }

    private static void MismaArea(Bounds esperada, Bounds actual)
    {
        Assert.Less(Vector3.Distance(esperada.center, actual.center), 0.001f);
        Assert.Less(Vector3.Distance(esperada.size, actual.size), 0.001f);
    }
    private static IEnumerator Esperar(Func<bool> condicion, [System.Runtime.CompilerServices.CallerLineNumber] int linea = 0)
    {
        float limite = Time.realtimeSinceStartup + 3f;
        while (!condicion() && Time.realtimeSinceStartup < limite) yield return null;
        Assert.IsTrue(condicion(), "La accion arcade no termino en tres segundos. Linea: " + linea);
    }

    [UnitySetUp]
    public IEnumerator Preparar()
    {
        SessionState.SetBool(Sesion + "existe", PlayerPrefs.HasKey(Clave));
        SessionState.SetString(Sesion + "datos", PlayerPrefs.GetString(Clave, ""));
        SessionState.SetBool(Sesion + "progresoExiste", PlayerPrefs.HasKey(Progreso));
        SessionState.SetInt(Sesion + "progreso", PlayerPrefs.GetInt(Progreso));
        SessionState.SetString(Sesion + "escena", SceneManager.GetActiveScene().path);
        // No guardar una escena con cambios del usuario para ejecutar pruebas.
        Assert.IsFalse(SceneManager.GetActiveScene().isDirty, "Guardar o recargar la escena antes de las pruebas.");
        yield return new EnterPlayMode();
        erroresNuevos.Clear();
        Application.logMessageReceived += RegistrarLog;
        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new TiendaDatos()));
        PlayerPrefs.SetInt(Progreso, 7);
        PlayerPrefs.Save();
    }

    [UnityTearDown]
    public IEnumerator Restaurar()
    {
        Application.logMessageReceived -= RegistrarLog;
        if (SessionState.GetBool(Sesion + "existe", false))
            PlayerPrefs.SetString(Clave, SessionState.GetString(Sesion + "datos", ""));
        else PlayerPrefs.DeleteKey(Clave);
        if (SessionState.GetBool(Sesion + "progresoExiste", false))
            PlayerPrefs.SetInt(Progreso, SessionState.GetInt(Sesion + "progreso", 0));
        else PlayerPrefs.DeleteKey(Progreso);
        PlayerPrefs.Save();
        Time.timeScale = 1f;
        if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        string escena = SessionState.GetString(Sesion + "escena", "");
        if (!string.IsNullOrEmpty(escena)) EditorSceneManager.OpenScene(escena);
        Assert.IsEmpty(erroresNuevos, string.Join("\n", erroresNuevos));
    }

    [UnityTest]
    public IEnumerator SeleccionCompraEquipamientoYReaperturaEnEscenaReal()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        var ui = Buscar("TiendaUI");
        ui.gameObject.SetActive(true);
        yield return null;
        var personaje = (Image)Campo(ui, "personajeVistaPrevia");
        var banner = (Image)Campo(ui, "bannerDescripcion");
        var tarjetas = (Array)Campo(ui, "tarjetas");
        var texto = (TMP_Text)Campo(ui, "textoMonedas");
        var rects = ui.GetComponentsInChildren<RectTransform>(true).Where(r => !r.IsChildOf(((Component)Campo(ui, "avisoMonedas")).transform)).ToArray();
        var geometria = rects.Select(r => new { r, r.anchorMin, r.anchorMax, r.anchoredPosition, r.sizeDelta, r.localScale }).ToArray();
        Assert.AreEqual("0", texto.text);
        Llamar(ui, "Seleccionar", 1);
        Assert.AreSame(Campo(tarjetas.GetValue(1), "personaje"), personaje.sprite);
        Assert.AreSame(Campo(tarjetas.GetValue(1), "descripcion"), banner.sprite);
        Assert.IsFalse(Leer().Posee(1));
        Assert.AreEqual(0, Leer().equipado);
        var tarjetaCarmesi = (Component)Campo(tarjetas.GetValue(2), "seleccion");
        Assert.IsTrue(tarjetaCarmesi.GetComponent<Button>().IsInteractable());
        ExecuteEvents.Execute(tarjetaCarmesi.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
        yield return Esperar(() => personaje.sprite == (Sprite)Campo(tarjetas.GetValue(2), "personaje"));
        Assert.AreSame(Campo(tarjetas.GetValue(2), "personaje"), personaje.sprite);
        Assert.IsFalse(Leer().Posee(2));
        Llamar(ui, "Accionar", 1);
        Assert.AreEqual(0, Leer().monedas);
        Assert.IsFalse(Leer().Posee(1));
        Assert.AreEqual("0", texto.text);
        yield return null;
        Assert.IsTrue((bool)Campo(ui, "avisoMonedas").GetType().GetProperty("Visible").GetValue(Campo(ui, "avisoMonedas")));
        yield return new WaitForSecondsRealtime(3.3f);
        Tipo("TiendaGuardado").GetMethod("AcreditarVictoria").Invoke(null, new object[] { "qa", 800 });
        Assert.AreEqual("800", texto.text);
        var accion = (Component)Campo(tarjetas.GetValue(1), "accion");
        var areaPrecio = AreaVisibleBoton(accion.GetComponent<Image>(), new Rect(168, 9, 683, 206));
        var botonAccion = accion.GetComponent<Button>();
        botonAccion.onClick.Invoke(); // Misma accion que mouse/mando, tras el hundimiento.
        yield return Esperar(() => Leer().Posee(1));
        Assert.AreEqual(300, Leer().monedas);
        Assert.IsTrue(Leer().Posee(1));
        var menu = Buscar("MainMenuManager");
        Llamar(menu, "VolverAlMenu");
        Assert.IsFalse(ui.gameObject.activeSelf);
        Llamar(menu, "AbrirAjustes");
        Assert.IsTrue(((GameObject)Campo(menu, "ajustesPanel")).activeSelf);
        Llamar(menu, "VolverAlMenu");
        Llamar(menu, "AbrirTienda");
        Assert.IsTrue(ui.gameObject.activeSelf);
        Assert.AreEqual(1, Leer().equipado);
        Assert.AreSame(Campo(ui, "equipado"), accion.GetComponent<Image>().overrideSprite);
        ComprobarEstadosBoton(accion, (Sprite)Campo(ui, "equipado"));
        MismaArea(areaPrecio, AreaVisibleBoton(accion.GetComponent<Image>(), new Rect(4, 12, 620, 177)));
        botonAccion.onClick.Invoke(); // Repetir la accion conserva equipo y saldo.
        yield return new WaitForSecondsRealtime(0.2f);
        Assert.AreEqual(1, Leer().equipado);
        Assert.AreEqual(300, Leer().monedas);
        yield return new WaitForSecondsRealtime(0.3f);
        Llamar(ui, "Accionar", 1);
        Assert.AreEqual(1, Leer().equipado);
        MismaArea(areaPrecio, AreaVisibleBoton(accion.GetComponent<Image>(), new Rect(4, 12, 620, 177)));
        Llamar(ui, "Accionar", 0);
        Assert.AreEqual(0, Leer().equipado);
        ComprobarEstadosBoton(accion, (Sprite)Campo(ui, "equipar"));
        MismaArea(areaPrecio, AreaVisibleBoton(accion.GetComponent<Image>(), new Rect(0, 1, 2124, 673)));
        Llamar(ui, "Seleccionar", 1);
        Assert.AreEqual(1, Leer().equipado);
        Assert.AreEqual(300, Leer().monedas);
        int indicadores = tarjetas.Cast<object>().Count(t =>
            ((Component)Campo(t, "accion")).GetComponent<Image>().overrideSprite == (Sprite)Campo(ui, "equipado"));
        Assert.AreEqual(1, indicadores);
        foreach (var g in geometria)
        {
            Assert.AreEqual(g.anchorMin, g.r.anchorMin);
            Assert.AreEqual(g.anchorMax, g.r.anchorMax);
            Assert.AreEqual(g.anchoredPosition, g.r.anchoredPosition);
            Assert.AreEqual(g.sizeDelta, g.r.sizeDelta);
            Assert.AreEqual(g.localScale, g.r.localScale);
        }
        ui.gameObject.SetActive(false);
        ui.gameObject.SetActive(true);
        Assert.AreEqual("300", texto.text);
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        ui = Buscar("TiendaUI");
        ui.gameObject.SetActive(true);
        yield return null;
        Assert.AreEqual("300", ((TMP_Text)Campo(ui, "textoMonedas")).text);
        Assert.IsTrue(Leer().Posee(1));
        Assert.AreEqual(1, Leer().equipado);
    }

    [UnityTest]
    public IEnumerator CompraYEquiparSincronizanVistaPreviaDeTodosLosConjuntos()
    {
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        var ui = Buscar("TiendaUI");
        ui.gameObject.SetActive(true);
        yield return null;
        var tarjetas = (Array)Campo(ui, "tarjetas");
        var personaje = (Image)Campo(ui, "personajeVistaPrevia");
        var banner = (Image)Campo(ui, "bannerDescripcion");
        var r = personaje.rectTransform;
        Vector2 posicion = r.anchoredPosition, tamano = r.sizeDelta;
        Vector2 min = r.anchorMin, max = r.anchorMax, pivot = r.pivot;
        Vector3 escala = r.localScale;
        Action<int> comprobar = indice =>
        {
            Assert.AreEqual(indice, Leer().equipado);
            Assert.AreSame(Campo(tarjetas.GetValue(indice), "personaje"), personaje.sprite);
            Assert.AreSame(Campo(tarjetas.GetValue(indice), "descripcion"), banner.sprite);
            for (int i = 0; i < 4; i++)
                if (Leer().Posee(i)) Assert.AreSame(Campo(ui, i == indice ? "equipado" : "equipar"),
                    ((Component)Campo(tarjetas.GetValue(i), "accion")).GetComponent<Image>().overrideSprite);
            Assert.AreEqual(posicion, r.anchoredPosition);
            Assert.AreEqual(tamano, r.sizeDelta);
            Assert.AreEqual(min, r.anchorMin);
            Assert.AreEqual(max, r.anchorMax);
            Assert.AreEqual(pivot, r.pivot);
            Assert.AreEqual(escala, r.localScale);
        };
        // Mirar un conjunto sin comprar y recibir monedas no cambia la previsualizacion.
        Llamar(ui, "Seleccionar", 3);
        Tipo("TiendaGuardado").GetMethod("AcreditarVictoria").Invoke(null, new object[] { "previa", 2500 });
        Assert.AreSame(Campo(tarjetas.GetValue(3), "personaje"), personaje.sprite);
        int saldo = 2500;
        for (int i = 1; i < 4; i++)
        {
            Llamar(ui, "Accionar", i);
            saldo -= TiendaDatos.Precio(i);
            comprobar(i); // Inmediato, sin esperar otro frame ni seleccionar la tarjeta.
            Assert.AreEqual(saldo, Leer().monedas);
        }
        yield return new WaitForSecondsRealtime(0.5f);
        foreach (int i in new[] { 0, 1, 2, 3 })
        {
            var accion = (Component)Campo(tarjetas.GetValue(i), "accion");
            ExecuteEvents.Execute(accion.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Esperar(() => Campo(accion, "accionPendiente") == null && Leer().equipado == i);
            comprobar(i);
            Assert.AreEqual(saldo, Leer().monedas);
        }
        yield return new WaitForSecondsRealtime(0.5f);
        // El evento de guardado tambien sincroniza cambios ajenos al click de la tarjeta.
        Tipo("TiendaGuardado").GetMethod("Equipar").Invoke(null, new object[] { 0 });
        comprobar(0);
        ui.gameObject.SetActive(false);
        Tipo("TiendaGuardado").GetMethod("Equipar").Invoke(null, new object[] { 2 });
        ui.gameObject.SetActive(true);
        comprobar(2);
        Assert.AreEqual(saldo, Leer().monedas);
    }

    [UnityTest]
    public IEnumerator CuatroTarjetasConservanElDibujoNativoDelPrecio()
    {
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        var ui = Buscar("TiendaUI");
        ui.gameObject.SetActive(true);
        yield return null;
        var tarjetas = (Array)Campo(ui, "tarjetas");
        var visibles = new[] { new Rect(4, 12, 620, 177), new Rect(168, 9, 683, 206),
            new Rect(167, 4, 685, 208), new Rect(168, 7, 685, 208) };
        var referencias = new Bounds[4];
        var acciones = tarjetas.Cast<object>().Select(t => (Component)Campo(t, "accion")).ToArray();
        var geometria = acciones.Select(a => a.GetComponent<RectTransform>()).Select(r =>
            new { r, r.anchorMin, r.anchorMax, r.pivot, r.anchoredPosition, r.sizeDelta, r.localScale }).ToArray();
        for (int i = 0; i < 4; i++)
        {
            Image imagen = acciones[i].GetComponent<Image>();
            // Dibujo de Image sin efectos ni override: la misma referencia que muestra el editor.
            Sprite actual = imagen.overrideSprite;
            imagen.overrideSprite = null;
            using (var vertices = new VertexHelper())
            {
                typeof(Image).GetMethod("OnPopulateMesh", BindingFlags.NonPublic | BindingFlags.Instance,
                    null, new[] { typeof(VertexHelper) }, null).Invoke(imagen, new object[] { vertices });
                var malla = new Mesh();
                vertices.FillMesh(malla);
                Bounds nativa = malla.bounds;
                Vector4 padding = UnityEngine.Sprites.DataUtility.GetPadding(imagen.sprite);
                Vector2 escala = new Vector2(nativa.size.x / (imagen.sprite.rect.width - padding.x - padding.z),
                    nativa.size.y / (imagen.sprite.rect.height - padding.y - padding.w));
                referencias[i] = new Bounds((Vector2)nativa.min + Vector2.Scale(visibles[i].center -
                    new Vector2(padding.x, padding.y), escala), Vector2.Scale(visibles[i].size, escala));
                UnityEngine.Object.Destroy(malla);
            }
            imagen.overrideSprite = actual;
            MismaArea(referencias[i], AreaVisibleBoton(imagen, visibles[i]));
        }
        Tipo("TiendaGuardado").GetMethod("AcreditarVictoria").Invoke(null, new object[] { "alineacion", 2250 });
        for (int comprado = 1; comprado < 4; comprado++)
        {
            Llamar(ui, "Accionar", comprado);
            Assert.AreEqual(comprado, Leer().equipado);
            yield return null;
            for (int i = 0; i < 4; i++)
            {
                bool equipado = Leer().equipado == i;
                Rect visible = equipado ? new Rect(4, 12, 620, 177) :
                    Leer().Posee(i) ? new Rect(0, 1, 2124, 673) : visibles[i];
                Image imagen = acciones[i].GetComponent<Image>();
                ComprobarEstadosBoton(acciones[i], imagen.overrideSprite);
                yield return null; // Incluir LateUpdate y el render tras hover/foco.
                MismaArea(referencias[i], AreaVisibleBoton(imagen, visible));
            }
        }
        ui.gameObject.SetActive(false);
        ui.gameObject.SetActive(true);
        yield return null;
        for (int i = 0; i < 4; i++)
            MismaArea(referencias[i], AreaVisibleBoton(acciones[i].GetComponent<Image>(),
                i == 3 ? new Rect(4, 12, 620, 177) : new Rect(0, 1, 2124, 673)));
        foreach (var g in geometria)
        {
            Assert.AreEqual(g.anchorMin, g.r.anchorMin);
            Assert.AreEqual(g.anchorMax, g.r.anchorMax);
            Assert.AreEqual(g.pivot, g.r.pivot);
            Assert.AreEqual(g.anchoredPosition, g.r.anchoredPosition);
            Assert.AreEqual(g.sizeDelta, g.r.sizeDelta);
            Assert.AreEqual(g.localScale, g.r.localScale);
        }
        Assert.AreEqual(0, Leer().monedas);
    }

    [UnityTest]
    public IEnumerator TresIslasIntentosTemporalesVictoriasYConjuntos()
    {
        LogAssert.ignoreFailingMessages = true;
        int esperado = 0;
        foreach (string isla in new[] { "IslaTropical", "IslaPirata", "IslaTesoro" })
        {
            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            var contador = Buscar("ContadorMonedas");
            Assert.AreEqual(0, (int)contador.GetType().GetProperty("TotalMonedas").GetValue(contador));
            Llamar(contador, "AgregarMoneda", 10);
            Assert.AreEqual(esperado, Leer().monedas);
            var nivel = Buscar("LevelManager");
            Llamar(nivel, "ReintentarNivel");
            yield return null;
            yield return null;
            contador = Buscar("ContadorMonedas");
            nivel = Buscar("LevelManager");
            Assert.AreEqual(0, (int)contador.GetType().GetProperty("TotalMonedas").GetValue(contador));
            Assert.AreEqual(esperado, Leer().monedas);
            if (isla == "IslaTropical")
            {
                Llamar(contador, "AgregarMoneda", 5);
                Llamar(nivel, "PlayerDied");
                esperado += 5;
                Assert.AreEqual(esperado, Leer().monedas);
                Llamar(nivel, "VolverAlMenu");
                yield return null;
                yield return null;
                Assert.AreEqual(esperado, Leer().monedas);
                yield return SceneManager.LoadSceneAsync(isla);
                yield return null;
                contador = Buscar("ContadorMonedas");
                nivel = Buscar("LevelManager");
                Assert.AreEqual(0, (int)contador.GetType().GetProperty("TotalMonedas").GetValue(contador));
            }
            Llamar(contador, "AgregarMoneda", 15);
            Llamar(nivel, "RegistrarFragmentosMapa", 4);
            Llamar(nivel, "LevelComplete");
            esperado += 15;
            Assert.AreEqual(esperado, Leer().monedas);
            if (nivel != null) Llamar(nivel, "LevelComplete");
            Assert.AreEqual(esperado, Leer().monedas);
            Time.timeScale = 1;
        }
        // Repetir una isla terminada permite una nueva recompensa legitima.
        yield return SceneManager.LoadSceneAsync("IslaTropical");
        yield return null;
        var repetido = Buscar("LevelManager");
        Llamar(Buscar("ContadorMonedas"), "AgregarMoneda", 10);
        Llamar(repetido, "RegistrarFragmentosMapa", 4);
        Llamar(repetido, "LevelComplete");
        Assert.AreEqual(60, Leer().monedas);
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
    }

    private static int TotalIntento(Component contador) => (int)contador.GetType().GetProperty("TotalMonedas").GetValue(contador);
    private static string Resultado(Component nivel) => nivel.GetType().GetProperty("ResultadoActual").GetValue(nivel).ToString();
    private static void ComprobarSaldo(int esperado)
    {
        var datos = Leer();
        Assert.AreEqual(esperado, datos.monedas);
        Assert.AreEqual(7, datos.adquiridos, "Los resultados no alteran las compras previas.");
        Assert.AreEqual(2, datos.equipado, "Los resultados no alteran el conjunto equipado.");
    }

    [UnityTest]
    public IEnumerator Ejemplo100130130170195EnLasTresIslas()
    {
        LogAssert.ignoreFailingMessages = true;
        foreach (string isla in new[] { "IslaTropical", "IslaPirata", "IslaTesoro" })
        {
            PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new TiendaDatos { monedas = 100, adquiridos = 7, equipado = 2 }));
            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            var contador = Buscar("ContadorMonedas");
            var nivel = Buscar("LevelManager");
            Assert.AreEqual(0, TotalIntento(contador));
            Assert.AreEqual("EnCurso", Resultado(nivel));
            if (isla == "IslaTropical")
            {
                Llamar(contador, "ActivarMonedasDobles", 8f);
                var moneda = Buscar("Coin");
                int valor = (int)Campo(moneda, "value");
                var trigger = moneda.GetType().GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic);
                var collider = Buscar("PlayerController").GetComponent<Collider2D>();
                trigger.Invoke(moneda, new object[] { collider });
                trigger.Invoke(moneda, new object[] { collider });
                Assert.AreEqual(valor * 2, TotalIntento(contador), "Una moneda se recoge una vez y aplica x2 una vez.");
                Llamar(contador, "AgregarMonedas", 30 - TotalIntento(contador));
            }
            else Llamar(contador, "AgregarMonedas", 30);
            ComprobarSaldo(100); // Recoger no persiste.
            object cangrejo = Enum.Parse(Tipo("ImagenDerrotaUI").GetNestedType("TipoMuerte"), "Cangrejo");
            Llamar(Buscar("SistemaVidas"), "RecibirDano", 99, cangrejo);
            Assert.AreEqual("Muerte", Resultado(nivel));
            ComprobarSaldo(130); // Se guarda antes del panel de derrota.
            Assert.IsFalse(((GameObject)Campo(nivel, "panelDerrota")).activeSelf);
            Llamar(nivel, "IniciarSecuenciaDerrota");
            Llamar(nivel, "PlayerDied");
            Llamar(nivel, "PlayerDied");
            Llamar(nivel, "LevelComplete");
            Llamar(contador, "AgregarMoneda", 5);
            Llamar(contador, "AgregarMonedas", 5);
            Assert.AreEqual(30, TotalIntento(contador));
            ComprobarSaldo(130);
            Llamar(nivel, "ReintentarNivel");
            yield return null;
            yield return null;
            contador = Buscar("ContadorMonedas");
            Assert.AreEqual(0, TotalIntento(contador));
            Llamar(contador, "AgregarMonedas", 20);
            Llamar(Buscar("PausaUI"), "IrAlMenu");
            yield return null;
            yield return null;
            ComprobarSaldo(130);

            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            contador = Buscar("ContadorMonedas");
            nivel = Buscar("LevelManager");
            Assert.AreEqual(0, TotalIntento(contador));
            Llamar(contador, "AgregarMonedas", 40);
            Llamar(nivel, "RegistrarFragmentosMapa", 3);
            int progresoAnterior = PlayerPrefs.GetInt(Progreso);
            Llamar(nivel, "CompletarNivelPorCueva");
            Assert.AreEqual("ObjetivoIncompleto", Resultado(nivel));
            Assert.AreEqual(progresoAnterior, PlayerPrefs.GetInt(Progreso), "Faltar fragmentos no desbloquea islas.");
            ComprobarSaldo(170);
            Llamar(nivel, "LevelComplete");
            Llamar(nivel, "PlayerDied");
            var panel = (GameObject)Campo(nivel, "panelNivelCompletado");
            panel.SetActive(false);
            panel.SetActive(true);
            ComprobarSaldo(170);
            Llamar(nivel, "ReintentarNivel");
            yield return null;
            yield return null;
            contador = Buscar("ContadorMonedas");
            nivel = Buscar("LevelManager");
            Assert.AreEqual(0, TotalIntento(contador));
            Llamar(contador, "AgregarMonedas", 25);
            Llamar(nivel, "RegistrarFragmentosMapa", 4);
            Llamar(nivel, "CompletarNivelPorCueva");
            ComprobarSaldo(195);
            if (nivel != null) Llamar(nivel, "LevelComplete");
            ComprobarSaldo(195);
            Time.timeScale = 1;
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            var tienda = Buscar("TiendaUI");
            tienda.gameObject.SetActive(true);
            yield return null; // Start inicializa los enlaces y refresca el saldo al abrir por primera vez.
            Assert.AreEqual("195", ((TMP_Text)Campo(tienda, "textoMonedas")).text);
            ComprobarSaldo(195);
        }
    }

    [UnityTest]
    public IEnumerator TodasLasRutasDeMuerteAcreditanAntesDelPanelUnaSolaVez()
    {
        LogAssert.ignoreFailingMessages = true;
        int esperado = 0;
        foreach (string isla in new[] { "IslaTropical", "IslaPirata", "IslaTesoro" })
        foreach (string causa in new[] { "Cangrejo", "Serpiente", "Pirata", "Agua", "Estructura", "SinCausa", "JugadorDirecto" })
        {
            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            var contador = Buscar("ContadorMonedas");
            var nivel = Buscar("LevelManager");
            Assert.AreEqual(0, TotalIntento(contador));
            Llamar(contador, "AgregarMonedas", 7);
            Assert.AreEqual(esperado, Leer().monedas);
            var vidas = Buscar("SistemaVidas");
            if (causa == "JugadorDirecto") Llamar(Buscar("PlayerController"), "MorirJugador");
            else if (causa == "SinCausa") Llamar(vidas, "MuerteSinCausa");
            else if (causa == "Agua")
            {
                var agua = Buscar("AguaMuerte");
                var collider = Buscar("PlayerController").GetComponent<Collider2D>();
                agua.GetType().GetMethod("OnTriggerEnter2D", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(agua, new object[] { collider });
            }
            else
            {
                object tipo = Enum.Parse(Tipo("ImagenDerrotaUI").GetNestedType("TipoMuerte"), causa);
                if (causa == "Estructura") Llamar(vidas, "MuerteInstantanea", tipo);
                else Llamar(vidas, "RecibirDano", 99, tipo);
            }
            esperado += 7;
            Assert.AreEqual("Muerte", Resultado(nivel));
            Assert.AreEqual(esperado, Leer().monedas, isla + "/" + causa);
            Llamar(nivel, "IniciarSecuenciaDerrota");
            Llamar(nivel, "PlayerDied");
            Llamar(nivel, "PlayerDied");
            Assert.AreEqual(esperado, Leer().monedas);
            Llamar(nivel, "VolverAlMenu");
            yield return null;
            yield return null;
            Assert.AreEqual(esperado, Leer().monedas);
        }
    }

    [UnityTest]
    public IEnumerator AbandonoCambioExternoCierreYReinicioNoAcreditan()
    {
        LogAssert.ignoreFailingMessages = true;
        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new TiendaDatos { monedas = 100, adquiridos = 7, equipado = 2 }));
        foreach (string isla in new[] { "IslaTropical", "IslaPirata", "IslaTesoro" })
        foreach (string salida in new[] { "MenuNivel", "MenuPausa", "ReinicioPausa", "CambioExterno", "Cierre" })
        {
            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            var contador = Buscar("ContadorMonedas");
            var nivel = Buscar("LevelManager");
            Assert.AreEqual(0, TotalIntento(contador));
            Llamar(contador, "AgregarMoneda", 20);
            ComprobarSaldo(100);
            string guardado = PlayerPrefs.GetString(Clave);
            if (salida == "MenuNivel") Llamar(nivel, "VolverAlMenu");
            else if (salida == "MenuPausa") Llamar(Buscar("PausaUI"), "IrAlMenu");
            else if (salida == "ReinicioPausa") Llamar(Buscar("PausaUI"), "Reiniciar");
            else if (salida == "Cierre")
            {
                Llamar(nivel, "OnApplicationQuit"); // No cerrar el editor ni tocar el proceso del usuario.
                Assert.AreEqual("AbandonoVoluntario", Resultado(nivel));
                Llamar(nivel, "IniciarSecuenciaDerrota");
                Llamar(nivel, "LevelComplete");
                Assert.AreEqual("AbandonoVoluntario", Resultado(nivel));
            }
            else yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            yield return null;
            Assert.AreEqual(guardado, PlayerPrefs.GetString(Clave), "Abandonar no escribe ni cambia el guardado.");
            ComprobarSaldo(100);
            if (salida == "ReinicioPausa") Assert.AreEqual(0, TotalIntento(Buscar("ContadorMonedas")));
        }
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
    }

    [UnityTest]
    public IEnumerator RopaSeAplicaEnTresIslasSinCambiarAnimator()
    {
        LogAssert.ignoreFailingMessages = true;
        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new TiendaDatos { adquiridos = 15, equipado = 1 }));
        var catalogo = Resources.Load<ScriptableObject>("ConjuntosSprites");
        var fotogramas = (Array)Campo(catalogo, "fotogramas");
        Assert.AreEqual(65, fotogramas.Length);
        int i = 0;
        foreach (string isla in new[] { "IslaTropical", "IslaPirata", "IslaTesoro" })
        {
            int conjunto = ++i;
            PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new TiendaDatos { adquiridos = 15, equipado = conjunto }));
            yield return SceneManager.LoadSceneAsync(isla);
            yield return null;
            var ropa = Buscar("ConjuntoJugador");
            var animador = ropa.GetComponent<Animator>();
            var superficie = animador.GetComponent<SpriteRenderer>();
            var controlador = animador.runtimeAnimatorController;
            float velocidad = animador.speed;
            string variante = conjunto == 1 ? "azul" : conjunto == 2 ? "carmesi" : "imperial";
            foreach (object frame in fotogramas)
            {
                superficie.sprite = (Sprite)Campo(frame, "original");
                Llamar(ropa, "LateUpdate");
                Assert.AreSame(Campo(frame, variante), superficie.sprite);
            }
            Assert.AreSame(controlador, animador.runtimeAnimatorController);
            Assert.AreEqual(velocidad, animador.speed);
        }
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
    }

    [UnityTest]
    public IEnumerator ZonasArcadeSeparadasTipografiaYCuatroVistasPrevias()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        var ui = Buscar("TiendaUI");
        Llamar(Buscar("MainMenuManager"), "AbrirTienda");
        yield return Esperar(() => ui.gameObject.activeSelf);
        var tarjetas = (Array)Campo(ui, "tarjetas");
        var texto = (TMP_Text)Campo(ui, "textoMonedas");
        var personaje = (Image)Campo(ui, "personajeVistaPrevia");
        var descripcion = (Image)Campo(ui, "bannerDescripcion");
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Assert.AreSame(font, texto.font);
        Assert.AreSame(font.material, texto.fontSharedMaterial);
        Assert.AreEqual(Color.white, texto.color);
        Assert.AreEqual(30, texto.fontSize);
        Assert.AreEqual(FontStyles.Bold, texto.fontStyle);
        Assert.AreEqual(FontWeight.Regular, texto.fontWeight);
        Assert.AreEqual(TextAlignmentOptions.Center, texto.alignment);
        var geometria = ui.GetComponentsInChildren<RectTransform>(true).Where(r => !r.IsChildOf(((Component)Campo(ui, "avisoMonedas")).transform)).Select(r =>
            new { r, r.anchorMin, r.anchorMax, r.anchoredPosition, r.sizeDelta, r.localScale }).ToArray();

        for (int i = 0; i < 4; i++)
        {
            var tarjeta = (Component)Campo(tarjetas.GetValue(i), "seleccion");
            var accion = (Component)Campo(tarjetas.GetValue(i), "accion");
            var marco = (Image)Campo(tarjeta, "imagenObjetivo");
            var imagenBoton = (Image)Campo(accion, "imagenObjetivo");
            Assert.AreSame(accion, Campo(tarjeta, "zonaPrioritaria"));
            Assert.AreEqual(1, marco.GetComponentsInChildren<Image>(true).Count(x => x.name == "BordeArcadeMenu (runtime)"));
            Assert.AreEqual(1, imagenBoton.GetComponentsInChildren<Image>(true).Count(x => x.name == "BordeArcadeMenu (runtime)"));
            Assert.AreSame(tarjeta.gameObject, ExecuteEvents.GetEventHandler<IPointerClickHandler>(marco.gameObject));
            Assert.AreSame(accion.gameObject, ExecuteEvents.GetEventHandler<IPointerClickHandler>(imagenBoton.gameObject));
            EventSystem.current.SetSelectedGameObject(null);
            Llamar(ui, "Seleccionar", (i + 1) % 4); // Preparar una vista previa distinta de la accion.
            var vistaAnterior = personaje.sprite;
            var bannerAnterior = descripcion.sprite;
            var e = new PointerEventData(EventSystem.current) { pointerId = 88, button = PointerEventData.InputButton.Left };
            e.pointerEnter = marco.gameObject;
            for (Transform t = marco.transform; t != null; t = t.parent)
                ExecuteEvents.Execute(t.gameObject, e, ExecuteEvents.pointerEnterHandler);
            Llamar(tarjeta, "ActualizarVisuales", 1f);
            Llamar(accion, "ActualizarVisuales", 1f);
            Assert.AreEqual(1f, (float)Campo(tarjeta, "visibilidad"));
            Assert.AreEqual(0f, (float)Campo(accion, "visibilidad"));

            // Unity envia Enter tambien a los padres: conservar ese caso de propagacion.
            e.pointerEnter = imagenBoton.gameObject;
            for (Transform t = imagenBoton.transform; t != null; t = t.parent)
                ExecuteEvents.Execute(t.gameObject, e, ExecuteEvents.pointerEnterHandler);
            Llamar(tarjeta, "ActualizarVisuales", 1f);
            Llamar(accion, "ActualizarVisuales", 1f);
            Assert.AreEqual(0f, (float)Campo(tarjeta, "visibilidad"));
            Assert.AreEqual(1f, (float)Campo(accion, "visibilidad"));
            ExecuteEvents.ExecuteHierarchy(imagenBoton.gameObject, e, ExecuteEvents.pointerDownHandler);
            Llamar(tarjeta, "ActualizarVisuales", 1f);
            Llamar(accion, "ActualizarVisuales", 1f);
            Assert.AreEqual(0f, (float)Campo(tarjeta, "presion"));
            Assert.AreEqual(1f, (float)Campo(accion, "presion"));
            ExecuteEvents.ExecuteHierarchy(imagenBoton.gameObject, e, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.ExecuteHierarchy(imagenBoton.gameObject, e, ExecuteEvents.pointerClickHandler);
            Assert.IsNotNull(Campo(accion, "accionPendiente"));
            yield return Esperar(() => Campo(accion, "accionPendiente") == null);
            Assert.AreSame(Leer().Posee(i) ? Campo(tarjetas.GetValue(i), "personaje") : vistaAnterior, personaje.sprite);
            Assert.AreSame(Leer().Posee(i) ? Campo(tarjetas.GetValue(i), "descripcion") : bannerAnterior, descripcion.sprite);
            Assert.AreEqual(0, Leer().monedas);
            Assert.AreEqual(1, Leer().adquiridos);
            for (Transform t = imagenBoton.transform; t != null; t = t.parent)
                ExecuteEvents.Execute(t.gameObject, e, ExecuteEvents.pointerExitHandler);

            // Submit de teclado/mando selecciona la tarjeta, sin comprar/equipar.
            EventSystem.current.SetSelectedGameObject(tarjeta.gameObject);
            ExecuteEvents.Execute(tarjeta.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            yield return Esperar(() => personaje.sprite == (Sprite)Campo(tarjetas.GetValue(i), "personaje") && Campo(tarjeta, "accionPendiente") == null);
            Assert.AreSame(Campo(tarjetas.GetValue(i), "descripcion"), descripcion.sprite);
            Assert.AreEqual(0, Leer().equipado);
            EventSystem.current.SetSelectedGameObject(null);
            Llamar(tarjeta, "ActualizarVisuales", 1f);
            Assert.AreEqual(0.2f, (float)Campo(tarjeta, "visibilidad"));
            foreach (Material material in (Material[])Campo(tarjeta, "materialesAdicionales"))
                Assert.AreEqual(0f, material.GetFloat("_DeformationStrength"));
        }
        foreach (var g in geometria)
        {
            Assert.AreEqual(g.anchorMin, g.r.anchorMin);
            Assert.AreEqual(g.anchorMax, g.r.anchorMax);
            Assert.AreEqual(g.anchoredPosition, g.r.anchoredPosition);
            Assert.AreEqual(g.sizeDelta, g.r.sizeDelta);
            Assert.AreEqual(g.localScale, g.r.localScale);
        }
        var menu = Buscar("MainMenuManager");
        var navegador = Buscar("NavegacionMandoUI");
        yield return null;
        yield return null;
        for (int i = 0; i < tarjetas.Length; i++)
        {
            var seleccion = ((Component)Campo(tarjetas.GetValue(i), "seleccion")).GetComponent<Button>();
            var accion = ((Component)Campo(tarjetas.GetValue(i), "accion")).GetComponent<Button>();
            var anterior = i > 0 ? ((Component)Campo(tarjetas.GetValue(i - 1), "seleccion")).GetComponent<Button>() : null;
            var siguiente = i + 1 < tarjetas.Length ? ((Component)Campo(tarjetas.GetValue(i + 1), "seleccion")).GetComponent<Button>() : null;
            Assert.AreEqual(Navigation.Mode.Explicit, seleccion.navigation.mode);
            Assert.AreSame(anterior, seleccion.navigation.selectOnLeft);
            Assert.AreSame(anterior, seleccion.navigation.selectOnUp);
            Assert.AreSame(siguiente, seleccion.navigation.selectOnRight);
            Assert.AreSame(siguiente, seleccion.navigation.selectOnDown);
            Assert.AreEqual(Navigation.Mode.None, accion.navigation.mode);
            Assert.IsTrue((bool)ui.GetType().GetMethod("EsAccionSoloRaton").Invoke(ui, new object[] { accion }));
        }
        var regresar = ui.GetComponentsInChildren<Button>().Single(b => b.name == "BotonRegresar");
        Assert.Contains(regresar, (IList)Campo(navegador, "opciones"));
        Llamar(navegador, "Volver");
        yield return Esperar(() => !ui.gameObject.activeSelf);
        Assert.IsTrue(((GameObject)Campo(menu, "menuPrincipalPanel")).activeSelf);
        Llamar(menu, "AbrirTienda");
        yield return Esperar(() => ui.gameObject.activeSelf);
        regresar.onClick.Invoke();
        yield return Esperar(() => !ui.gameObject.activeSelf);
        Assert.IsTrue(((GameObject)Campo(menu, "menuPrincipalPanel")).activeSelf);
        Llamar(menu, "AbrirAjustes");
        yield return null;
        yield return null;
        var ajustes = (GameObject)Campo(menu, "ajustesPanel");
        Assert.IsTrue(ajustes.activeSelf);
        yield return Esperar(() => ajustes.GetComponent<CanvasGroup>().blocksRaycasts);
        yield return Esperar(() => Campo(navegador, "panel") == ajustes.transform);
        Llamar(navegador, "Volver"); // Misma ruta utilizada por Escape/Cancelar del mando.
        yield return Esperar(() => !ajustes.GetComponent<CanvasGroup>().blocksRaycasts);
        var selector = Buscar("SelectorIslasUI");
        Llamar(selector, "Abrir");
        yield return null;
        yield return null;
        Assert.IsTrue(((GameObject)Campo(selector, "panel")).activeSelf);
        Llamar(navegador, "Volver");
        yield return Esperar(() => !((GameObject)Campo(selector, "panel")).activeSelf);
        Llamar(menu, "AbrirCreditos");
        yield return Esperar(() => ((CanvasGroup)Campo(menu, "grupoCreditos")).alpha == 1 &&
            ((CanvasGroup)Campo(menu, "grupoCreditos")).blocksRaycasts);
        yield return null;
        yield return null;
        Assert.IsTrue(((CanvasGroup)Campo(menu, "grupoCreditos")).blocksRaycasts);
        Llamar(navegador, "Volver");
        yield return Esperar(() => ((CanvasGroup)Campo(menu, "grupoCreditos")).alpha == 0);
        Assert.IsTrue(((GameObject)Campo(menu, "menuPrincipalPanel")).activeSelf);
    }

    private static Rect ContenidoDibujado(Image imagen, Rect contenido)
    {
        Bounds area = AreaDibujada(imagen);
        var margen = UnityEngine.Sprites.DataUtility.GetPadding(imagen.sprite);
        Vector2 pixeles = imagen.sprite.rect.size - new Vector2(margen.x + margen.z, margen.y + margen.w);
        Vector2 escala = new Vector2(area.size.x / pixeles.x, area.size.y / pixeles.y);
        Assert.Less(Mathf.Abs(escala.x - escala.y), 0.0001f, "El sprite debe conservar su proporcion.");
        return new Rect(area.min.x + (contenido.xMin - margen.x) * escala.x,
            area.min.y + (contenido.yMin - margen.y) * escala.y,
            contenido.width * escala.x, contenido.height * escala.y);
    }

    [UnityTest]
    public IEnumerator AlineacionVisibleToastUnicoYContadorIntacto()
    {
        LogAssert.ignoreFailingMessages = true;
        yield return SceneManager.LoadSceneAsync("MainMenu");
        yield return null;
        var ui = Buscar("TiendaUI");
        ui.gameObject.SetActive(true);
        yield return null;
        var tarjetas = (Array)Campo(ui, "tarjetas");
        var imagen = (Image)Campo(ui, "personajeVistaPrevia");
        var rect = imagen.rectTransform;
        Vector2 posicion = rect.anchoredPosition, tamano = rect.sizeDelta;
        Llamar(ui, "Seleccionar", 0);
        Rect esperado = ContenidoDibujado(imagen, (Rect)Campo(tarjetas.GetValue(0), "contenidoVisible"));
        Debug.Log("Alineacion referencia: " + Campo(tarjetas.GetValue(0), "contenidoVisible") + " visible=" + esperado);
        for (int i = 1; i < 4; i++)
        {
            Llamar(ui, "Seleccionar", i);
            Rect actual = ContenidoDibujado(imagen, (Rect)Campo(tarjetas.GetValue(i), "contenidoVisible"));
            Debug.Log("Alineacion " + i + ": " + Campo(tarjetas.GetValue(i), "contenidoVisible") + " sprite=" + imagen.sprite.rect + " visible=" + actual);
            Assert.AreEqual(esperado.center.x, actual.center.x, 0.001f);
            Assert.AreEqual(esperado.yMin, actual.yMin, 0.001f);
            Assert.AreEqual(esperado.height, actual.height, 0.001f);
            Assert.AreEqual(posicion, rect.anchoredPosition);
            Assert.AreEqual(tamano, rect.sizeDelta);
        }
        var descripcion = (Image)Campo(ui, "bannerDescripcion");
        var rectDescripcion = descripcion.rectTransform;
        var posicionDescripcion = rectDescripcion.anchoredPosition;
        var tamanoDescripcion = rectDescripcion.sizeDelta;
        var fijo = descripcion.GetComponent(Tipo("BannerDescripcionFijoUI"));
        var contenidos = (Array)Campo(fijo, "banners");
        Rect? referenciaBanner = null;
        foreach (int indice in new[] { 1, 0, 2, 3, 1, 3, 0, 2, 1 })
        {
            Llamar(ui, "Seleccionar", indice);
            yield return null;
            var bounds = AreaDibujada(descripcion);
            Vector4 padding = UnityEngine.Sprites.DataUtility.GetPadding(descripcion.sprite);
            Vector2 minimo = new Vector2(padding.x, padding.y);
            Vector2 extension = descripcion.sprite.rect.size - minimo - new Vector2(padding.z, padding.w);
            var contenido = (Rect)Campo(contenidos.GetValue(indice), "visible");
            Vector2 escalaBanner = new Vector2(bounds.size.x / extension.x, bounds.size.y / extension.y);
            var dibujado = new Rect((Vector2)bounds.min + Vector2.Scale(contenido.position - minimo, escalaBanner),
                Vector2.Scale(contenido.size, escalaBanner));
            if (!referenciaBanner.HasValue) referenciaBanner = dibujado;
            Assert.AreEqual(referenciaBanner.Value.x, dibujado.x, 0.001f);
            Assert.AreEqual(referenciaBanner.Value.y, dibujado.y, 0.001f);
            Assert.AreEqual(referenciaBanner.Value.width, dibujado.width, 0.001f);
            Assert.AreEqual(referenciaBanner.Value.height, dibujado.height, 0.001f);
            Assert.AreEqual(posicionDescripcion, rectDescripcion.anchoredPosition);
            Assert.AreEqual(tamanoDescripcion, rectDescripcion.sizeDelta);
        }
        var aviso = (Component)Campo(ui, "avisoMonedas");
        var grupo = aviso.GetComponent<CanvasGroup>();
        Assert.IsEmpty(aviso.GetComponentsInChildren<TMP_Text>());
        var imagenBanner = aviso.GetComponentInChildren<Image>();
        Assert.AreEqual("Assets/IMAGENES/PANTALLA_INICIO/TIENDA/banner_monedas_insuficientes.png",
            AssetDatabase.GetAssetPath(imagenBanner.sprite));
        Assert.IsTrue(imagenBanner.preserveAspect);
        var rectAviso = (RectTransform)aviso.transform;
        Assert.Greater(rectAviso.anchoredPosition.x, rectAviso.rect.width);
        Assert.IsFalse(grupo.blocksRaycasts);
        Assert.IsFalse(grupo.interactable);
        Assert.IsTrue(aviso.GetComponentsInChildren<Graphic>().All(g => !g.raycastTarget));
        int cantidad = ui.GetComponentsInChildren(Tipo("AvisoMonedasUI"), true).Length;
        Assert.AreEqual(1, cantidad);
        Llamar(ui, "Accionar", 1);
        yield return Esperar(() => Mathf.Abs(rectAviso.anchoredPosition.x + 1.520737f) < 0.001f);
        // Capturar desde el render del juego: el toast puede desaparecer durante una captura de escritorio.
        ScreenCapture.CaptureScreenshot(Path.GetFullPath("Temp/TiendaQA/Toast.png"));
        Assert.AreEqual("0", ((TMP_Text)Campo(ui, "textoMonedas")).text);
        Llamar(aviso, "Mostrar");
        Llamar(aviso, "Mostrar");
        Assert.AreEqual(1, ui.GetComponentsInChildren(Tipo("AvisoMonedasUI"), true).Length);
        Assert.AreEqual(1, grupo.alpha);
        var posicionVisible = rectAviso.anchoredPosition;
        yield return new WaitForSecondsRealtime(2.3f);
        Assert.Less(Vector2.Distance(posicionVisible, rectAviso.anchoredPosition), 0.001f);
        Assert.AreEqual(1, grupo.alpha);
        yield return Esperar(() => grupo.alpha == 0);
        Assert.Greater(rectAviso.anchoredPosition.x, rectAviso.rect.width);
        // Reintentar durante la salida vuelve desde el punto actual, sin teletransporte.
        Llamar(aviso, "Mostrar");
        yield return Esperar(() => Mathf.Abs(rectAviso.anchoredPosition.x + 1.520737f) < 0.001f);
        yield return new WaitForSecondsRealtime(2.65f);
        var salida = rectAviso.anchoredPosition;
        Assert.Greater(salida.x, -1.520737f);
        Llamar(aviso, "Mostrar");
        Assert.AreEqual(salida, rectAviso.anchoredPosition);
        yield return Esperar(() => Mathf.Abs(rectAviso.anchoredPosition.x + 1.520737f) < 0.001f);
        Assert.AreEqual(0, Leer().monedas);
        Assert.IsFalse(Leer().Posee(1));
        Llamar(aviso, "Mostrar");
        yield return null;
        ui.gameObject.SetActive(false);
        Assert.AreEqual(0, grupo.alpha);
        ui.gameObject.SetActive(true);
        yield return null;
        Assert.AreEqual(0, grupo.alpha);
    }
}
