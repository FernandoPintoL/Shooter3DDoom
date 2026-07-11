using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public static class ParcialSetup
{
    [MenuItem("Parcial2/Configurar Armas del Jugador")]
    public static void ConfigurarArmasJugador()
    {
        GameObject jugador = GameObject.Find("Jugador");
        if (jugador == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro 'Jugador' en la escena activa.", "Ok");
            return;
        }

        Disparar disparar = jugador.GetComponent<Disparar>();
        if (disparar == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "El Jugador no tiene el script Disparar.", "Ok");
            return;
        }

        AudioClip sonidoDisparo = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/disparo.wav");
        Sprite spriteArma = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/arma.png");

        Arma pistola = new Arma
        {
            nombre = "Pistola",
            dano = 1,
            alcance = 100f,
            cadencia = 1.5f,
            municionMax = 8,
            tiempoRecarga = 1.5f,
            sonidoDisparo = sonidoDisparo,
            spriteArma = spriteArma,
            colorArma = Color.white,
        };

        Arma escopeta = new Arma
        {
            nombre = "Escopeta",
            dano = 5,
            alcance = 15f,
            cadencia = 1f,
            municionMax = 2,
            tiempoRecarga = 2.5f,
            sonidoDisparo = sonidoDisparo,
            spriteArma = spriteArma,
            colorArma = new Color(1f, 0.55f, 0.15f),
        };

        disparar.armas = new Arma[] { pistola, escopeta };

        GameObject armaGO = GameObject.Find("Arma");
        if (armaGO != null) disparar.imagenArma = armaGO.GetComponent<Image>();

        EditorUtility.SetDirty(jugador);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Parcial2", "Listo. El Jugador ahora tiene 2 armas (Pistola y Escopeta). Presiona Q en juego para cambiar entre ellas.\n\nNota: como no hay sprites/sonidos distintos en el proyecto para la escopeta, reutilice los mismos que la pistola — reemplazalos en el Inspector si consigues arte propio.", "Ok");
    }

    [MenuItem("Parcial2/Reparar Barra de Vida de Enemigos")]
    public static void RepararBarraVidaEnemigos()
    {
        string prefabPath = "Assets/Prefabs/Enemigo.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro Assets/Prefabs/Enemigo.prefab.", "Ok");
            return;
        }

        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);

        Transform relleno = prefabRoot.transform.Find("CanvasVida/Relleno");
        Transform fondo = prefabRoot.transform.Find("CanvasVida/Fondo");

        if (relleno == null || fondo == null)
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
            EditorUtility.DisplayDialog("Parcial2", "No se encontro CanvasVida/Relleno en el prefab. Corre primero 'Parcial2 > Agregar Barra de Vida a Enemigos'.", "Ok");
            return;
        }

        Sprite spriteUI = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        Image imgFondo = fondo.GetComponent<Image>();
        imgFondo.sprite = spriteUI;
        imgFondo.type = Image.Type.Simple;

        Image imgRelleno = relleno.GetComponent<Image>();
        imgRelleno.sprite = spriteUI;
        imgRelleno.type = Image.Type.Filled;
        imgRelleno.fillMethod = Image.FillMethod.Horizontal;
        imgRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;
        imgRelleno.fillAmount = 1f;
        imgRelleno.color = Color.red;

        PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
        PrefabUtility.UnloadPrefabContents(prefabRoot);

        EditorUtility.DisplayDialog("Parcial2", "Listo. Se forzo el tipo 'Filled' en la barra de vida del prefab Enemigo. Prueba de nuevo en Play.", "Ok");
    }

    [MenuItem("Parcial2/Agregar Marcador Visual a la Meta")]
    public static void AgregarMarcadorMeta()
    {
        GameObject meta = GameObject.Find("Meta");
        if (meta == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro 'Meta' en la escena activa. Corre primero 'Parcial2 > Configurar Escena'.", "Ok");
            return;
        }

        if (meta.transform.Find("MetaVisual") != null)
        {
            EditorUtility.DisplayDialog("Parcial2", "La Meta ya tiene un marcador visual.", "Ok");
            return;
        }

        Material mat = CrearMaterialMeta();

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        visual.name = "MetaVisual";
        Object.DestroyImmediate(visual.GetComponent<Collider>());
        visual.transform.position = meta.transform.position;
        visual.transform.localScale = new Vector3(0.5f, 3f, 0.5f);
        visual.transform.SetParent(meta.transform, true);
        visual.GetComponent<MeshRenderer>().sharedMaterial = mat;
        visual.AddComponent<RotarObjeto>();

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Parcial2", "Listo. Se agrego un pilar verde brillante y giratorio sobre la Meta, alto para verse por encima de las paredes.", "Ok");
    }

    static Material CrearMaterialMeta()
    {
        string path = "Assets/Materiales/MatMeta.mat";
        Material existente = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existente != null) return existente;

        Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        Color colorMeta = new Color(0.2f, 1f, 0.3f);
        mat.color = colorMeta;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", colorMeta * 2.5f);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    [MenuItem("Parcial2/Agregar Crosshair")]
    public static void AgregarCrosshair()
    {
        GameObject canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro 'Canvas' en la escena activa.", "Ok");
            return;
        }

        if (canvasGO.transform.Find("Crosshair") != null)
        {
            EditorUtility.DisplayDialog("Parcial2", "Ya existe un 'Crosshair' en el Canvas.", "Ok");
            return;
        }

        CrearCrosshair(canvasGO.transform);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("Parcial2", "Listo. Se agrego una cruceta fija en el centro de la pantalla, justo donde apunta el Raycast del disparo.", "Ok");
    }

    static void CrearCrosshair(Transform canvas)
    {
        RectTransform raiz = CrearElementoUI("Crosshair", canvas);
        raiz.anchorMin = new Vector2(0.5f, 0.5f);
        raiz.anchorMax = new Vector2(0.5f, 0.5f);
        raiz.pivot = new Vector2(0.5f, 0.5f);
        raiz.anchoredPosition = Vector2.zero;
        raiz.sizeDelta = new Vector2(20, 20);

        CrearBarraCrosshair(raiz, new Vector2(16, 2));
        CrearBarraCrosshair(raiz, new Vector2(2, 16));
    }

    static void CrearBarraCrosshair(Transform padre, Vector2 tamano)
    {
        RectTransform rt = CrearElementoUI("Barra", padre);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = tamano;

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;
        img.raycastTarget = false;
        rt.gameObject.AddComponent<Outline>().effectColor = Color.black;
    }

    [MenuItem("Parcial2/Agregar Texto de Vida del Jugador")]
    public static void AgregarTextoVidaJugador()
    {
        GameObject jugador = GameObject.Find("Jugador");
        GameObject canvasGO = GameObject.Find("Canvas");

        if (jugador == null || canvasGO == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro 'Jugador' o 'Canvas' en la escena activa.", "Ok");
            return;
        }

        if (canvasGO.transform.Find("VidaTexto") != null)
        {
            EditorUtility.DisplayDialog("Parcial2", "Ya existe un 'VidaTexto' en el Canvas.", "Ok");
            return;
        }

        Vida vidaJugador = jugador.GetComponent<Vida>();
        Text vidaTexto = CrearTextoVida(canvasGO.transform);
        vidaJugador.vidaTexto = vidaTexto;

        EditorUtility.SetDirty(jugador);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Parcial2", "Listo. Se agrego el texto de Vida arriba a la izquierda y se conecto al Vida del Jugador.", "Ok");
    }

    [MenuItem("Parcial2/Agregar Barra de Vida a Enemigos")]
    public static void AgregarBarraVidaEnemigos()
    {
        string prefabPath = "Assets/Prefabs/Enemigo.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontro Assets/Prefabs/Enemigo.prefab. Corre primero 'Parcial2 > Configurar Escena'.", "Ok");
            return;
        }

        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);

        if (prefabRoot.transform.Find("CanvasVida") != null)
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
            EditorUtility.DisplayDialog("Parcial2", "El prefab Enemigo ya tiene una barra de vida.", "Ok");
            return;
        }

        GameObject canvasGO = new GameObject("CanvasVida", typeof(RectTransform));
        canvasGO.transform.SetParent(prefabRoot.transform, false);
        canvasGO.transform.localPosition = new Vector3(0, 1.3f, 0);
        canvasGO.transform.localScale = Vector3.one * 0.01f;

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        RectTransform canvasRT = canvasGO.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(100, 14);

        GameObject fondoGO = new GameObject("Fondo", typeof(RectTransform));
        fondoGO.transform.SetParent(canvasGO.transform, false);
        RectTransform fondoRT = fondoGO.GetComponent<RectTransform>();
        fondoRT.anchorMin = Vector2.zero;
        fondoRT.anchorMax = Vector2.one;
        fondoRT.offsetMin = Vector2.zero;
        fondoRT.offsetMax = Vector2.zero;
        fondoGO.AddComponent<Image>().color = new Color(0, 0, 0, 0.6f);

        GameObject rellenoGO = new GameObject("Relleno", typeof(RectTransform));
        rellenoGO.transform.SetParent(canvasGO.transform, false);
        RectTransform rellenoRT = rellenoGO.GetComponent<RectTransform>();
        rellenoRT.anchorMin = Vector2.zero;
        rellenoRT.anchorMax = Vector2.one;
        rellenoRT.offsetMin = new Vector2(2, 2);
        rellenoRT.offsetMax = new Vector2(-2, -2);
        Image relleno = rellenoGO.AddComponent<Image>();
        relleno.color = Color.red;
        relleno.type = Image.Type.Filled;
        relleno.fillMethod = Image.FillMethod.Horizontal;
        relleno.fillAmount = 1f;

        BarraVidaEnemigo barra = canvasGO.AddComponent<BarraVidaEnemigo>();
        barra.vida = prefabRoot.GetComponent<Vida>();
        barra.relleno = relleno;

        PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
        PrefabUtility.UnloadPrefabContents(prefabRoot);

        EditorUtility.DisplayDialog("Parcial2", "Listo. El prefab Enemigo ahora tiene una barra de vida flotante que se actualiza y mira siempre a la camara.", "Ok");
    }

    [MenuItem("Parcial2/Configurar Escena")]
    public static void ConfigurarEscena()
    {
        if (GameObject.Find("GameManager") != null)
        {
            EditorUtility.DisplayDialog("Parcial2", "La escena ya parece estar configurada (existe un GameManager). Si quieres rehacerla, borra el GameManager, el Enemigo(s), la Meta y los elementos de UI agregados, y vuelve a correr este comando.", "Ok");
            return;
        }

        GameObject jugador = GameObject.Find("Jugador");
        GameObject piso = GameObject.Find("Piso");
        GameObject canvasGO = GameObject.Find("Canvas");

        if (jugador == null || piso == null || canvasGO == null)
        {
            EditorUtility.DisplayDialog("Parcial2", "No se encontraron 'Jugador', 'Piso' o 'Canvas' en la escena activa. Abre SampleScene y vuelve a intentar.", "Ok");
            return;
        }

        BakearNavMesh(piso);
        GameObject prefabEnemigo = CrearPrefabEnemigo();
        InstanciarEnemigos(prefabEnemigo);
        CrearMeta();
        CrearBotiquin();

        Text municionTexto = CrearTextoMunicion(canvasGO.transform);
        Text enemigosTexto = CrearTextoEnemigos(canvasGO.transform);
        Text vidaTexto = CrearTextoVida(canvasGO.transform);
        CrearCrosshair(canvasGO.transform);
        DamageFlash flash = CrearDamageFlash(canvasGO.transform);
        GameObject panelGameOver = CrearPanelGameOver(canvasGO.transform, out Button botonReintentar);
        GameObject panelVictoria = CrearPanelVictoria(canvasGO.transform);

        GameObject gmGO = new GameObject("GameManager");
        GameManager gm = gmGO.AddComponent<GameManager>();
        gm.enemigosTexto = enemigosTexto;
        gm.panelGameOver = panelGameOver;
        gm.panelVictoria = panelVictoria;
        gm.sonidoVictoria = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/victoria.wav");
        UnityEventTools.AddPersistentListener(botonReintentar.onClick, gm.ReintentarNivel);

        Disparar disparar = jugador.GetComponent<Disparar>();
        disparar.municionTexto = municionTexto;

        Vida vidaJugador = jugador.GetComponent<Vida>();
        vidaJugador.flashDano = flash;
        vidaJugador.vidaTexto = vidaTexto;
        vidaJugador.sonidoDano = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/jugador_dano.wav");

        EditorUtility.SetDirty(gmGO);
        EditorUtility.SetDirty(jugador);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        Selection.activeGameObject = gmGO;
        EditorUtility.DisplayDialog("Parcial2", "Listo. Se creo el prefab de Enemigo (3 instancias), el NavMesh, la UI, el GameManager y un Botiquin de prueba.\n\nFalta a mano: reubicar los 3 'Enemigo', la 'Meta' y el 'Botiquin' donde quieras dentro del nivel (arrastralos en la vista de escena), y opcionalmente asignarle un AudioClip al campo 'Sonido Curacion' del Botiquin (no hay un sonido de recoger item en el proyecto).", "Ok");
    }

    static void BakearNavMesh(GameObject piso)
    {
        NavMeshSurface surface = piso.GetComponent<NavMeshSurface>();
        if (surface == null) surface = piso.AddComponent<NavMeshSurface>();
        surface.BuildNavMesh();
    }

    static GameObject CrearPrefabEnemigo()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        GameObject enemigoGO = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemigoGO.name = "Enemigo";

        NavMeshAgent agente = enemigoGO.AddComponent<NavMeshAgent>();
        agente.baseOffset = 1f;

        AudioSource fuente = enemigoGO.AddComponent<AudioSource>();
        fuente.playOnAwake = false;

        Vida vida = enemigoGO.AddComponent<Vida>();
        vida.vidaMax = 3;
        vida.esJugador = false;
        vida.sonidoDano = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/enemigo_dano.wav");

        EnemigoIA ia = enemigoGO.AddComponent<EnemigoIA>();
        ia.sonidoDisparo = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/disparo.wav");

        MeshRenderer renderer = enemigoGO.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materiales/MatEnemigo.mat");

        string prefabPath = "Assets/Prefabs/Enemigo.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemigoGO, prefabPath);
        Object.DestroyImmediate(enemigoGO);
        return prefab;
    }

    static void InstanciarEnemigos(GameObject prefab)
    {
        Vector3[] posiciones =
        {
            new Vector3(6, 1, 6),
            new Vector3(-6, 1, 6),
            new Vector3(0, 1, -6),
        };

        foreach (Vector3 pos in posiciones)
        {
            GameObject instancia = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instancia.transform.position = pos;
        }
    }

    static GameObject CrearMeta()
    {
        GameObject meta = GameObject.CreatePrimitive(PrimitiveType.Cube);
        meta.name = "Meta";
        meta.transform.position = new Vector3(0, 1, 10);
        meta.transform.localScale = new Vector3(2, 2, 2);

        Object.DestroyImmediate(meta.GetComponent<MeshRenderer>());
        Object.DestroyImmediate(meta.GetComponent<MeshFilter>());

        BoxCollider col = meta.GetComponent<BoxCollider>();
        col.isTrigger = true;

        meta.AddComponent<Meta>();
        return meta;
    }

    static GameObject CrearBotiquin()
    {
        GameObject go = new GameObject("Botiquin");
        go.transform.position = new Vector3(3, 1, -3);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/botiquin.png");

        SphereCollider col = go.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.6f;

        go.AddComponent<Botiquin>();
        return go;
    }

    static RectTransform CrearElementoUI(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }

    static Font ObtenerFuente()
    {
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static Text CrearTextoMunicion(Transform canvas)
    {
        RectTransform rt = CrearElementoUI("MunicionTexto", canvas);
        rt.anchorMin = new Vector2(1, 0);
        rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(1, 0);
        rt.anchoredPosition = new Vector2(-20, 20);
        rt.sizeDelta = new Vector2(320, 40);

        Text texto = rt.gameObject.AddComponent<Text>();
        texto.font = ObtenerFuente();
        texto.fontSize = 28;
        texto.alignment = TextAnchor.MiddleRight;
        texto.color = Color.white;
        texto.text = "Municion: 8 / 8";
        rt.gameObject.AddComponent<Outline>().effectColor = Color.black;
        return texto;
    }

    static Text CrearTextoEnemigos(Transform canvas)
    {
        RectTransform rt = CrearElementoUI("EnemigosTexto", canvas);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(20, -20);
        rt.sizeDelta = new Vector2(320, 40);

        Text texto = rt.gameObject.AddComponent<Text>();
        texto.font = ObtenerFuente();
        texto.fontSize = 28;
        texto.alignment = TextAnchor.MiddleLeft;
        texto.color = Color.white;
        texto.text = "Enemigos restantes: 0";
        rt.gameObject.AddComponent<Outline>().effectColor = Color.black;
        return texto;
    }

    static Text CrearTextoVida(Transform canvas)
    {
        RectTransform rt = CrearElementoUI("VidaTexto", canvas);
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-20, -20);
        rt.sizeDelta = new Vector2(320, 40);

        Text texto = rt.gameObject.AddComponent<Text>();
        texto.font = ObtenerFuente();
        texto.fontSize = 28;
        texto.alignment = TextAnchor.MiddleRight;
        texto.color = Color.white;
        texto.text = "Vida: 3 / 3";
        rt.gameObject.AddComponent<Outline>().effectColor = Color.black;
        return texto;
    }

    static DamageFlash CrearDamageFlash(Transform canvas)
    {
        RectTransform rt = CrearElementoUI("DamageFlashImagen", canvas);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(1f, 0f, 0f, 0f);
        img.raycastTarget = false;

        return rt.gameObject.AddComponent<DamageFlash>();
    }

    static GameObject CrearPanelFullscreen(string nombre, Transform canvas, Color color)
    {
        RectTransform rt = CrearElementoUI(nombre, canvas);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;

        return rt.gameObject;
    }

    static Text AgregarTituloPanel(Transform panel, string texto, Color color)
    {
        RectTransform rt = CrearElementoUI("Titulo", panel);
        rt.anchorMin = new Vector2(0.5f, 0.6f);
        rt.anchorMax = new Vector2(0.5f, 0.6f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(800, 100);

        Text t = rt.gameObject.AddComponent<Text>();
        t.font = ObtenerFuente();
        t.fontSize = 60;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = color;
        t.text = texto;
        return t;
    }

    static GameObject CrearPanelGameOver(Transform canvas, out Button boton)
    {
        GameObject panel = CrearPanelFullscreen("PanelGameOver", canvas, new Color(0, 0, 0, 0.75f));
        AgregarTituloPanel(panel.transform, "GAME OVER", Color.red);

        RectTransform rtBoton = CrearElementoUI("BotonReintentar", panel.transform);
        rtBoton.anchorMin = new Vector2(0.5f, 0.4f);
        rtBoton.anchorMax = new Vector2(0.5f, 0.4f);
        rtBoton.pivot = new Vector2(0.5f, 0.5f);
        rtBoton.sizeDelta = new Vector2(240, 60);

        Image imgBoton = rtBoton.gameObject.AddComponent<Image>();
        imgBoton.color = Color.white;
        boton = rtBoton.gameObject.AddComponent<Button>();

        RectTransform rtTextoBoton = CrearElementoUI("Texto", rtBoton);
        rtTextoBoton.anchorMin = Vector2.zero;
        rtTextoBoton.anchorMax = Vector2.one;
        rtTextoBoton.offsetMin = Vector2.zero;
        rtTextoBoton.offsetMax = Vector2.zero;
        Text textoBoton = rtTextoBoton.gameObject.AddComponent<Text>();
        textoBoton.font = ObtenerFuente();
        textoBoton.fontSize = 28;
        textoBoton.alignment = TextAnchor.MiddleCenter;
        textoBoton.color = Color.black;
        textoBoton.text = "Reintentar";

        panel.SetActive(false);
        return panel;
    }

    static GameObject CrearPanelVictoria(Transform canvas)
    {
        GameObject panel = CrearPanelFullscreen("PanelVictoria", canvas, new Color(0, 0.2f, 0, 0.75f));
        AgregarTituloPanel(panel.transform, "VICTORIA", Color.green);
        panel.SetActive(false);
        return panel;
    }
}
