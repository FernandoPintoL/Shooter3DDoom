using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public static class ParcialSetup
{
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
