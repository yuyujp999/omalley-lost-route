using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(CreditosCinematograficos))]
public sealed class CreditosCinematograficosEditor : Editor
{
    [MenuItem("O'Malley/Créditos/Verificar continuidad musical en Play")]
    static void VerificarMusica()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Inicia Play en MainMenu para verificar la transición musical.");
            return;
        }
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/AUDIOS/CREDITOS/Underwater World.mp3");
        var pelicula = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>("Assets/IMAGENES/FINAL/CinematicaFinal_OMalley.mp4");
        if (!clip || !pelicula || FinCinematicaFinal.ObtenerMusicaCreditos(clip)) return;
        var objeto = new GameObject("QA_ContinuidadCreditos");
        objeto.SetActive(false);
        var video = objeto.AddComponent<UnityEngine.Video.VideoPlayer>();
        var fuente = objeto.AddComponent<AudioSource>();
        video.clip = pelicula;
        video.playOnAwake = false;
        video.renderMode = UnityEngine.Video.VideoRenderMode.APIOnly;
        video.audioOutputMode = UnityEngine.Video.VideoAudioOutputMode.AudioSource;
        video.controlledAudioTrackCount = 1;
        video.EnableAudioTrack(0, true);
        video.SetTargetAudioSource(0, fuente);
        var fin = objeto.AddComponent<FinCinematicaFinal>();
        var datos = new SerializedObject(fin);
        datos.FindProperty("musicaCreditos").objectReferenceValue = clip;
        datos.ApplyModifiedPropertiesWithoutUndo();
        objeto.SetActive(true);
        fin.StartCoroutine(ComprobarContinuidad(video, fuente, fin, clip));
    }

    static System.Collections.IEnumerator ComprobarContinuidad(UnityEngine.Video.VideoPlayer video,
        AudioSource fuente, FinCinematicaFinal fin, AudioClip clip)
    {
        var escenaInicial = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        double limite = Time.realtimeSinceStartupAsDouble + 25;
        video.Prepare();
        while (!video.isPrepared && Time.realtimeSinceStartupAsDouble < limite) yield return null;
        if (!video.isPrepared) { Object.Destroy(fin.gameObject); throw new System.Exception("QA música: no se pudo preparar el video."); }
        video.time = 44.5;
        video.Play();
        while (FinCinematicaFinal.ObtenerMusicaCreditos(clip) == null && Time.realtimeSinceStartupAsDouble < limite) yield return null;
        if (FinCinematicaFinal.ObtenerMusicaCreditos(clip) != fuente || fin.GetComponents<AudioSource>().Length != 1)
            throw new System.Exception("QA música: no se reutilizó el único AudioSource de la cinemática.");
        double desfase = video.time - (double)fuente.timeSamples / clip.frequency;
        if (System.Math.Abs(desfase - 2.266625) > 0.15)
            throw new System.Exception("QA música: desfase incorrecto: " + desfase);
        int muestraInicial = fuente.timeSamples;
        while (UnityEngine.SceneManagement.SceneManager.GetActiveScene() == escenaInicial && Time.realtimeSinceStartupAsDouble < limite)
            yield return null;
        yield return new WaitForSecondsRealtime(0.3f);
        if (!fuente || !fuente.isPlaying || fuente.timeSamples <= muestraInicial ||
            UnityEngine.SceneManagement.SceneManager.GetActiveScene() == escenaInicial)
            throw new System.Exception("QA música: el audio no continuó al cargar MainMenu.");
        var menu = Object.FindAnyObjectByType<MainMenuManager>();
        var campo = typeof(MainMenuManager).GetField("fuenteMusicaCreditos", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (!menu || (AudioSource)campo.GetValue(menu) != fuente)
            throw new System.Exception("QA música: el menú no adoptó la fuente persistente.");
        Debug.Log("Créditos audio QA: misma fuente antes/después de cargar MainMenu; un AudioSource, desfase=" +
            desfase.ToString("F4") + " s; canción avanzando en " + fuente.time.ToString("F2") + " s, sin reiniciar.");
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("Los créditos se abren en la primera sección. En Play: recorrido automático continuo; el mouse no lo pausa. Ajusta Velocidad para cambiar las unidades de Canvas por segundo. Los enlaces subrayados abren las fuentes de audio.", MessageType.Info);
        if (Application.isPlaying || !GUILayout.Button("Vista previa de distribución")) return;
        var creditos = (CreditosCinematograficos)target;
        Undo.RegisterFullObjectHierarchyUndo(creditos.gameObject, "Distribuir créditos actuales");
        Canvas.ForceUpdateCanvases();
        creditos.Distribuir();
        var rect = (RectTransform)creditos.transform;
        var mascara = rect.parent as RectTransform;
        if (mascara) rect.anchoredPosition = new Vector2(0, mascara.rect.height - 24);
        EditorSceneManager.MarkSceneDirty(creditos.gameObject.scene);
    }

    [MenuItem("O'Malley/Créditos/Verificar distribución en Play")]
    static void VerificarDistribucion()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Abre los créditos en Play antes de verificar su distribución.");
            return;
        }
        var creditos = Object.FindAnyObjectByType<CreditosCinematograficos>();
        if (!creditos || !creditos.enabled)
        {
            Debug.LogWarning("Abre el panel de créditos antes de verificar.");
            return;
        }
        var contenido = (RectTransform)creditos.transform;
        var mascara = (RectTransform)contenido.parent;
        Vector2 tamanoOriginal = mascara.sizeDelta;
        Vector2 posicionOriginal = contenido.anchoredPosition;
        int comprobaciones = 0;
        try
        {
            var scroll = mascara.GetComponent<UnityEngine.UI.ScrollRect>();
            if (scroll && scroll.enabled)
                throw new System.InvalidOperationException("Créditos: ScrollRect no está preparado para lectura.");
            var imagen = mascara.GetComponent<UnityEngine.UI.Image>();
            Debug.Log("Créditos interacción: máscara raycast=" + (imagen && imagen.raycastTarget) +
                ", scroll activo=" + (scroll && scroll.IsActive()));
            foreach (float ancho in new[] { 360f, 480f, 680f, 900f })
            {
                mascara.sizeDelta = new Vector2(ancho, tamanoOriginal.y);
                mascara.ForceUpdateRectTransforms();
                creditos.Distribuir();
                var filas = new System.Collections.Generic.List<RectTransform>();
                foreach (Transform hijo in contenido)
                    if (hijo.gameObject.activeSelf && hijo is RectTransform fila) filas.Add(fila);
                filas.Sort((a, b) => b.anchoredPosition.y.CompareTo(a.anchoredPosition.y));
                float finAnterior = 0;
                int enlaces = 0;
                foreach (var fila in filas)
                {
                    float inicio = -fila.anchoredPosition.y;
                    if (inicio < finAnterior - 0.5f || fila.rect.width > contenido.rect.width + 0.5f)
                        throw new System.InvalidOperationException("Créditos: solapamiento o ancho incorrecto en " + fila.name);
                    finAnterior = inicio + fila.rect.height;
                    var texto = fila.GetComponent<TMPro.TMP_Text>();
                    if (texto)
                    {
                        texto.ForceMeshUpdate();
                        if (texto.preferredHeight > fila.rect.height + 0.5f)
                            throw new System.InvalidOperationException("Créditos: altura insuficiente en " + fila.name);
                        enlaces += texto.textInfo.linkCount;
                    }
                    comprobaciones++;
                }
                if (enlaces != 7 || filas.Count != 35 || finAnterior > contenido.rect.height + 0.5f)
                    throw new System.InvalidOperationException("Créditos: faltan filas, enlaces o altura de contenido.");
            }
            Debug.Log("Créditos QA: 4 anchos (360, 480, 680, 900), " + comprobaciones +
                " filas verificadas, sin solapamientos ni recortes; 7 enlaces por distribución.");
        }
        finally
        {
            mascara.sizeDelta = tamanoOriginal;
            mascara.ForceUpdateRectTransforms();
            creditos.Distribuir();
            contenido.anchoredPosition = posicionOriginal;
        }
    }
}
