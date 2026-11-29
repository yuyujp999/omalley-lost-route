#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Genera automáticamente la escena base del Mapa 1 — Isla Tropical:
/// fondo con parallax, suelo, Player, enemigos (Cangrejo/Serpiente),
/// monedas, los 4 fragmentos de mapa, power-ups, obstáculos, cámara
/// y el HUD (monedas, fragmentos, vidas, escudo, panel de victoria/derrota).
///
/// Requiere que ya tengas copiados en tu proyecto los scripts:
/// PlayerController, EnemyBase, Cangrejo, Serpiente, Coin, MapFragment,
/// PowerUpBase, EscudoPirata, BolsaDeOro, LevelManager, CameraFollow,
/// ParallaxBackground, Obstacle (los que te di antes).
///
/// Cómo usarlo:
/// 1. Coloca este script en una carpeta "Editor" (ej. Assets/Editor/NivelBuilder.cs).
/// 2. Crea una escena nueva y vacía, y guárdala con el mismo nombre que
///    pusiste en "Game Scene Name" del MainMenuManager (ej. "IslaTropical").
/// 3. Con esa escena abierta, ve a Tools > O'Malley > Crear Nivel 1 (Isla Tropical).
/// 4. Todo se genera con cuadros de color como placeholder — reemplázalos
///    por tus sprites y ajusta posiciones a tu gusto.
/// 5. Agrega la escena a File > Build Settings.
/// </summary>
public static class NivelBuilder
{
    [MenuItem("Tools/O'Malley/Crear Nivel 1 (Isla Tropical)")]
    public static void CrearNivel1()
    {
        CrearTagSiNoExiste("Enemy");
        CrearTagSiNoExiste("Hazard");
        CrearLayerSiNoExiste("Ground");
        CrearLayerSiNoExiste("Enemy");

        // --- Cámara ---
        Camera camExistente = Camera.main;
        GameObject camaraGO = camExistente != null ? camExistente.gameObject : new GameObject("Main Camera", typeof(Camera));
        if (camExistente == null) camaraGO.tag = "MainCamera";
        camaraGO.transform.position = new Vector3(2f, 1f, -10f);
        CameraFollow camFollow = camaraGO.GetComponent<CameraFollow>();
        if (camFollow == null) camFollow = camaraGO.AddComponent<CameraFollow>();

        // --- EventSystem ---
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        // --- Fondo con parallax ---
        GameObject fondo = new GameObject("Fondo", typeof(ParallaxBackground));
        GameObject cielo = CrearRectangulo("Cielo", fondo.transform, new Color(0.55f, 0.8f, 0.95f), new Vector3(10, 3f, 10), new Vector2(80, 20), -50);
        GameObject marLejano = CrearRectangulo("MarLejano", fondo.transform, new Color(0.2f, 0.55f, 0.75f), new Vector3(10, -1f, 8), new Vector2(80, 6), -40);
        GameObject palmeras = CrearRectangulo("PalmerasLejanas", fondo.transform, new Color(0.15f, 0.45f, 0.25f), new Vector3(10, 1.5f, 6), new Vector2(80, 4), -30);
        GameObject rocasFondo = CrearRectangulo("RocasCercanas", fondo.transform, new Color(0.45f, 0.4f, 0.35f), new Vector3(10, -1.5f, 4), new Vector2(80, 2), -20);

        ParallaxBackground parallax = fondo.GetComponent<ParallaxBackground>();
        parallax.camara = camaraGO.transform;
        parallax.capas = new ParallaxBackground.Capa[]
        {
            new ParallaxBackground.Capa { nombre = "Cielo", transform = cielo.transform, velocidadParallax = 0.1f },
            new ParallaxBackground.Capa { nombre = "MarLejano", transform = marLejano.transform, velocidadParallax = 0.3f },
            new ParallaxBackground.Capa { nombre = "PalmerasLejanas", transform = palmeras.transform, velocidadParallax = 0.5f },
            new ParallaxBackground.Capa { nombre = "RocasCercanas", transform = rocasFondo.transform, velocidadParallax = 0.8f },
        };

        // --- Suelo ---
        GameObject suelo = new GameObject("Suelo");
        int segmentos = 6;
        float anchoSegmento = 12f;
        for (int i = 0; i < segmentos; i++)
        {
            GameObject seg = CrearRectangulo("Suelo_" + (i + 1), suelo.transform, new Color(0.76f, 0.7f, 0.5f),
                new Vector3(i * anchoSegmento, -2f, 0), new Vector2(anchoSegmento, 1f));
            seg.layer = LayerMask.NameToLayer("Ground");
            seg.AddComponent<BoxCollider2D>();
        }

        // --- Player ---
        GameObject player = new GameObject("Player", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D));
        player.transform.position = new Vector3(1f, -1f, 0);
        player.tag = "Player";
        player.transform.localScale = new Vector3(0.8f, 1.6f, 1f);
        player.GetComponent<SpriteRenderer>().sprite = CrearSpriteColor(new Color(0.8f, 0.2f, 0.2f));

        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        playerRb.gravityScale = 3f;
        playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform, false);
        groundCheck.transform.localPosition = new Vector3(0, -0.55f, 0);

        GameObject attackPoint = new GameObject("AttackPoint");
        attackPoint.transform.SetParent(player.transform, false);
        attackPoint.transform.localPosition = new Vector3(0.5f, 0, 0);

        PlayerController pc = player.AddComponent<PlayerController>();
        pc.groundCheck = groundCheck.transform;
        pc.attackPoint = attackPoint.transform;
        pc.groundLayer = LayerMask.GetMask("Ground");
        pc.enemyLayer = LayerMask.GetMask("Enemy");

        camFollow.target = player.transform;

        // --- Enemigos ---
        GameObject enemigos = new GameObject("Enemigos");
        CrearCangrejo("Cangrejo_01", enemigos.transform, new Vector3(15, -1.4f, 0));
        CrearCangrejo("Cangrejo_02", enemigos.transform, new Vector3(38, -1.4f, 0));
        CrearSerpiente("Serpiente_01", enemigos.transform, new Vector3(25, -1.2f, 0));
        CrearSerpiente("Serpiente_02", enemigos.transform, new Vector3(50, -1.2f, 0));

        // --- Coleccionables ---
        GameObject coleccionables = new GameObject("Coleccionables");

        GameObject monedas = new GameObject("Monedas");
        monedas.transform.SetParent(coleccionables.transform);
        for (int i = 0; i < 12; i++)
            CrearMoneda("Moneda_" + (i + 1), monedas.transform, new Vector3(4 + i * 5f, -1f, 0));

        GameObject fragmentos = new GameObject("Fragmentos");
        fragmentos.transform.SetParent(coleccionables.transform);
        CrearFragmento("Fragmento_01", fragmentos.transform, new Vector3(10, 0.5f, 0));
        CrearFragmento("Fragmento_02", fragmentos.transform, new Vector3(24, 1f, 0));
        CrearFragmento("Fragmento_03", fragmentos.transform, new Vector3(40, 0.5f, 0));
        CrearFragmento("Fragmento_04", fragmentos.transform, new Vector3(55, 1f, 0));

        // --- PowerUps ---
        GameObject powerUps = new GameObject("PowerUps");
        CrearPowerUp<EscudoPirata>("EscudoPirata_01", powerUps.transform, new Vector3(20, -1f, 0), new Color(0.3f, 0.6f, 1f));
        CrearPowerUp<BolsaDeOro>("BolsaDeOro_01", powerUps.transform, new Vector3(45, -1f, 0), new Color(1f, 0.85f, 0.2f));

        // --- Obstáculos ---
        GameObject obstaculos = new GameObject("Obstaculos");
        CrearObstaculo("Roca_01", obstaculos.transform, new Vector3(30, -1.6f, 0));
        CrearObstaculo("Roca_02", obstaculos.transform, new Vector3(48, -1.6f, 0));

        // --- Managers ---
        GameObject managers = new GameObject("Managers");
        GameObject levelManagerGO = new GameObject("LevelManager");
        levelManagerGO.transform.SetParent(managers.transform);
        LevelManager levelManager = levelManagerGO.AddComponent<LevelManager>();

        // --- UI / HUD ---
        CrearCanvasHUD(levelManager);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = player;
        Debug.Log("Nivel 1 (Isla Tropical) generado. Reemplaza los cuadros de color por tus sprites y ajusta posiciones.");
    }

    // ---------- Enemigos / coleccionables / power-ups / obstáculos ----------

    private static void CrearCangrejo(string nombre, Transform padre, Vector3 posicion)
    {
        GameObject go = CrearRectangulo(nombre, padre, new Color(0.85f, 0.3f, 0.2f), posicion, new Vector2(0.8f, 0.5f));
        go.tag = "Enemy";
        go.layer = LayerMask.NameToLayer("Enemy");
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<Cangrejo>();
    }

    private static void CrearSerpiente(string nombre, Transform padre, Vector3 posicion)
    {
        GameObject go = CrearRectangulo(nombre, padre, new Color(0.25f, 0.6f, 0.3f), posicion, new Vector2(0.5f, 0.8f));
        go.tag = "Enemy";
        go.layer = LayerMask.NameToLayer("Enemy");
        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<Serpiente>();
    }

    private static void CrearMoneda(string nombre, Transform padre, Vector3 posicion)
    {
        GameObject go = CrearRectangulo(nombre, padre, new Color(1f, 0.85f, 0.2f), posicion, new Vector2(0.35f, 0.35f));
        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        go.AddComponent<Coin>();
    }

    private static void CrearFragmento(string nombre, Transform padre, Vector3 posicion)
    {
        GameObject go = CrearRectangulo(nombre, padre, new Color(0.9f, 0.8f, 0.6f), posicion, new Vector2(0.6f, 0.6f));
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        go.AddComponent<FragmentoMapa>();
    }

    private static void CrearPowerUp<T>(string nombre, Transform padre, Vector3 posicion, Color color) where T : PowerUpBase
    {
        GameObject go = CrearRectangulo(nombre, padre, color, posicion, new Vector2(0.5f, 0.5f));
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        go.AddComponent<T>();
    }

    private static void CrearObstaculo(string nombre, Transform padre, Vector3 posicion)
    {
        GameObject go = CrearRectangulo(nombre, padre, new Color(0.5f, 0.5f, 0.5f), posicion, new Vector2(1f, 1f));
        go.tag = "Hazard";
        go.AddComponent<BoxCollider2D>();
        go.AddComponent<Obstacle>();
    }

    // ---------- HUD ----------

    private static void CrearCanvasHUD(LevelManager levelManager)
    {
        GameObject canvasGO = new GameObject("CanvasHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject hud = new GameObject("HUD", typeof(RectTransform));
        hud.transform.SetParent(canvasGO.transform, false);
        StretchFull(hud.GetComponent<RectTransform>());

        TextMeshProUGUI coinsText = CrearTextoUI("CoinsText", hud.transform, "0", 48, new Vector2(0.15f, 0.95f));
        TextMeshProUGUI fragmentsText = CrearTextoUI("FragmentsText", hud.transform, "0/4", 48, new Vector2(0.5f, 0.95f));
        Image shieldIcon = CrearImagenUI("ShieldIcon", hud.transform, new Color(0.3f, 0.6f, 1f), new Vector2(0.85f, 0.95f), new Vector2(70, 70));
        shieldIcon.enabled = false;

        GameObject[] vidas = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            vidas[i] = CrearImagenUI("Vida_" + (i + 1), hud.transform, new Color(1f, 0.2f, 0.2f),
                new Vector2(0.85f - i * 0.06f, 0.88f), new Vector2(40, 40)).gameObject;
        }

        GameObject panelCompletado = CrearPanelMensaje("PanelNivelCompletado", canvasGO.transform, "¡MAPA COMPLETADO!", new Color(0.1f, 0.4f, 0.15f, 0.9f));

        GameObject panelDerrota = CrearPanelMensaje("PanelDerrota", canvasGO.transform, "¡HAS PERDIDO!", new Color(0.4f, 0.1f, 0.1f, 0.9f));
        GameObject btnReintentar = CrearBotonUI("BtnReintentar", panelDerrota.transform, "REINTENTAR", 0.35f);
        GameObject btnMenu = CrearBotonUI("BtnMenuPrincipal", panelDerrota.transform, "MENÚ PRINCIPAL", 0.22f);

        UnityEditor.Events.UnityEventTools.AddPersistentListener(
            btnReintentar.GetComponent<Button>().onClick, (UnityEngine.Events.UnityAction)levelManager.ReintentarNivel);
        UnityEditor.Events.UnityEventTools.AddPersistentListener(
            btnMenu.GetComponent<Button>().onClick, (UnityEngine.Events.UnityAction)levelManager.VolverAlMenu);

        levelManager.coinsText = coinsText;
        levelManager.fragmentsText = fragmentsText;
        levelManager.shieldIcon = shieldIcon;
        levelManager.lifeIcons = vidas;
        levelManager.panelNivelCompletado = panelCompletado;
        levelManager.panelDerrota = panelDerrota;
    }

    private static TextMeshProUGUI CrearTextoUI(string nombre, Transform padre, string texto, int tamano, Vector2 anchor)
    {
        GameObject go = new GameObject(nombre, typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = new Vector2(320, 80);
        rt.anchoredPosition = Vector2.zero;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = tamano;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    private static Image CrearImagenUI(string nombre, Transform padre, Color color, Vector2 anchor, Vector2 tamanoPx)
    {
        GameObject go = new GameObject(nombre, typeof(Image));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = tamanoPx;
        rt.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return go.GetComponent<Image>();
    }

    private static GameObject CrearPanelMensaje(string nombre, Transform padre, string texto, Color fondo)
    {
        GameObject panel = new GameObject(nombre, typeof(Image));
        panel.transform.SetParent(padre, false);
        StretchFull(panel.GetComponent<RectTransform>());
        panel.GetComponent<Image>().color = fondo;
        CrearTextoUI("Mensaje", panel.transform, texto, 64, new Vector2(0.5f, 0.65f));
        panel.SetActive(false);
        return panel;
    }

    private static GameObject CrearBotonUI(string nombre, Transform padre, string texto, float posY)
    {
        GameObject go = new GameObject(nombre, typeof(Image), typeof(Button));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, posY);
        rt.anchorMax = new Vector2(0.5f, posY);
        rt.sizeDelta = new Vector2(500, 110);
        rt.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.55f, 0.32f, 0.12f);

        GameObject textoGO = new GameObject("Text", typeof(TextMeshProUGUI));
        textoGO.transform.SetParent(go.transform, false);
        StretchFull(textoGO.GetComponent<RectTransform>());
        TextMeshProUGUI tmp = textoGO.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = 36;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return go;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // ---------- Placeholders visuales ----------

    private static GameObject CrearRectangulo(string nombre, Transform padre, Color color, Vector3 posicion, Vector2 tamano, int ordenDibujo = 0)
    {
        GameObject go = new GameObject(nombre, typeof(SpriteRenderer));
        go.transform.SetParent(padre, false);
        go.transform.position = posicion;
        go.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = CrearSpriteColor(color);
        sr.sortingOrder = ordenDibujo;
        return go;
    }

    private static Sprite CrearSpriteColor(Color color)
    {
        Texture2D tex = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    // ---------- Tags y Layers ----------

    private static void CrearTagSiNoExiste(string tag)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) return;
        }

        tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
        tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }

    private static void CrearLayerSiNoExiste(string layerName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layersProp = tagManager.FindProperty("layers");

        for (int i = 0; i < layersProp.arraySize; i++)
        {
            if (layersProp.GetArrayElementAtIndex(i).stringValue == layerName) return;
        }

        for (int i = 8; i < layersProp.arraySize; i++)
        {
            SerializedProperty slot = layersProp.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(slot.stringValue))
            {
                slot.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return;
            }
        }

        Debug.LogWarning("No quedan layers libres para crear '" + layerName + "'. Créala manualmente en Edit > Project Settings > Tags and Layers.");
    }
}
#endif
