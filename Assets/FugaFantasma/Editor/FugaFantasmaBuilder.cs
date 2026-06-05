using System.IO;
using FugaFantasma;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class FugaFantasmaBuilder
{
    private const string Root = "Assets/FugaFantasma";
    private const string Generated = Root + "/Generated";
    private const string Prefabs = Root + "/Prefabs";
    private const string Scenes = "Assets/Scenes";
    private const string AboutText =
        "Fuga Fantasma e um jogo de reflexo em que um fantasminha precisa atravessar o cemiterio, coletar orbes e desviar dos obstaculos.\n\n" +
        "Alunos:\n" +
        "Paulo Vespero: 23.00607-2\n" +
        "Fernanda Beatriz: 22.00368-0\n" +
        "Rodrigo Toffoli: 23.00068-6";

    private static Font defaultFont;
    private static Sprite ghostSprite;
    private static Sprite tombstoneSprite;
    private static Sprite branchSprite;
    private static Sprite moonSprite;
    private static Sprite orbSprite;
    private static Sprite groundSprite;

    [MenuItem("Fuga Fantasma/Construir jogo completo")]
    public static void BuildGame()
    {
        Directory.CreateDirectory(Generated);
        Directory.CreateDirectory(Prefabs);
        Directory.CreateDirectory(Scenes);

        LoadFont();
        CreateSprites();
        GameObject obstaclePrefab = CreateObstaclePrefab();

        CreateMenuScene();
        CreateGameScene("Demo", true, obstaclePrefab, 2.2f, 2.7f, 2.1f);
        CreateGameScene("Fase1", false, obstaclePrefab, 1.65f, 3.65f, 1.65f);
        ConfigureBuildSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Fuga Fantasma", "Jogo montado! Abra a cena Menu e aperte Play.", "OK");
    }

    private static void LoadFont()
    {
        defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (defaultFont == null)
        {
            defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
    }

    private static void CreateSprites()
    {
        ghostSprite = CreateSprite("ghost_player", 96, 96, DrawGhost);
        tombstoneSprite = CreateSprite("tombstone_obstacle", 96, 128, DrawTombstone);
        branchSprite = CreateSprite("branch_obstacle", 80, 160, DrawBranch);
        moonSprite = CreateSprite("moon", 96, 96, (x, y, w, h) => Circle(x, y, w, h, new Color32(241, 226, 164, 255)));
        orbSprite = CreateSprite("soul_orb", 48, 48, (x, y, w, h) => Circle(x, y, w, h, new Color32(116, 255, 210, 255)));
        groundSprite = CreateSprite("cemetery_ground", 64, 64, (x, y, w, h) =>
        {
            Color32 baseColor = new Color32(39, 42, 55, 255);
            Color32 line = new Color32(70, 76, 92, 255);
            return y > h - 10 || (x + y) % 23 < 2 ? line : baseColor;
        });
    }

    private static GameObject CreateObstaclePrefab()
    {
        string path = Prefabs + "/ObstaclePair.prefab";
        GameObject root = new GameObject("ObstaclePair");
        Rigidbody2D obstacleBody = root.AddComponent<Rigidbody2D>();
        obstacleBody.bodyType = RigidbodyType2D.Kinematic;
        obstacleBody.gravityScale = 0f;
        root.AddComponent<ObstacleMover>();

        GameObject top = CreateSpriteObject("Galho", branchSprite, new Vector3(0f, 3.25f, 0f), new Vector3(1.2f, 2.35f, 1f));
        top.transform.SetParent(root.transform);
        BoxCollider2D topCollider = top.AddComponent<BoxCollider2D>();
        topCollider.size = new Vector2(0.95f, 1.08f);

        GameObject bottom = CreateSpriteObject("Lapide", tombstoneSprite, new Vector3(0f, -3.25f, 0f), new Vector3(1.25f, 2.35f, 1f));
        bottom.transform.SetParent(root.transform);
        BoxCollider2D bottomCollider = bottom.AddComponent<BoxCollider2D>();
        bottomCollider.size = new Vector2(0.95f, 1.08f);

        GameObject orb = CreateSpriteObject("LuzPontuacao", orbSprite, new Vector3(0f, 0f, 0f), new Vector3(0.45f, 0.45f, 1f));
        orb.transform.SetParent(root.transform);
        CircleCollider2D orbCollider = orb.AddComponent<CircleCollider2D>();
        orbCollider.isTrigger = true;
        orbCollider.radius = 0.55f;
        orb.AddComponent<SoulOrb>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void CreateMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "Menu";

        CreateCamera(new Color32(16, 18, 38, 255));
        CreateNightBackground();

        GameObject menu = new GameObject("MainMenu");
        MainMenu mainMenu = menu.AddComponent<MainMenu>();

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "FUGA FANTASMA", new Vector2(0f, 165f), 56, TextAnchor.MiddleCenter, new Color32(229, 245, 255, 255));
        CreateText(canvas.transform, "Um fantasminha perdido no cemiterio", new Vector2(0f, 105f), 24, TextAnchor.MiddleCenter, new Color32(160, 213, 232, 255));

        Button demoButton = CreateButton(canvas.transform, "Jogar Demo", new Vector2(0f, 30f));
        UnityEventTools.AddPersistentListener(demoButton.onClick, mainMenu.PlayDemo);

        Button faseButton = CreateButton(canvas.transform, "Jogar Fase", new Vector2(0f, -35f));
        UnityEventTools.AddPersistentListener(faseButton.onClick, mainMenu.PlayFase1);

        Button aboutButton = CreateButton(canvas.transform, "Sobre", new Vector2(0f, -100f));
        UnityEventTools.AddPersistentListener(aboutButton.onClick, mainMenu.OpenAbout);

        Button exitButton = CreateButton(canvas.transform, "Sair", new Vector2(0f, -165f));
        UnityEventTools.AddPersistentListener(exitButton.onClick, mainMenu.Quit);

        GameObject aboutPanel = CreateAboutPanel(canvas.transform);
        Button closeAbout = aboutPanel.transform.Find("FecharSobreButton").GetComponent<Button>();
        UnityEventTools.AddPersistentListener(closeAbout.onClick, mainMenu.CloseAbout);
        aboutPanel.SetActive(false);

        EditorSceneManager.SaveScene(scene, Scenes + "/Menu.unity");
    }

    private static void CreateGameScene(string sceneName, bool demoMode, GameObject obstaclePrefab, float interval, float speed, float verticalRange)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = sceneName;

        CreateCamera(demoMode ? new Color32(19, 24, 51, 255) : new Color32(10, 11, 28, 255));
        CreateNightBackground();
        CreateBoundsAndGround();

        GameObject playerObject = CreateSpriteObject("Fantasminha", ghostSprite, new Vector3(-3.35f, 0f, 0f), new Vector3(0.82f, 0.82f, 1f));
        Rigidbody2D body = playerObject.AddComponent<Rigidbody2D>();
        body.gravityScale = 2.15f;
        body.simulated = false;
        CircleCollider2D playerCollider = playerObject.AddComponent<CircleCollider2D>();
        playerCollider.radius = 0.39f;
        GhostPlayer player = playerObject.AddComponent<GhostPlayer>();

        GameObject spawnerObject = new GameObject("ObstacleSpawner");
        spawnerObject.transform.position = new Vector3(9.7f, 0f, 0f);
        ObstacleSpawner spawner = spawnerObject.AddComponent<ObstacleSpawner>();
        SetPrivateField(spawner, "obstaclePairPrefab", obstaclePrefab);
        SetPrivateField(spawner, "spawnInterval", interval);
        SetPrivateField(spawner, "obstacleSpeed", speed);
        SetPrivateField(spawner, "verticalRange", verticalRange);

        GameObject managerObject = new GameObject("GameManager");
        GameManager manager = managerObject.AddComponent<GameManager>();

        Canvas canvas = CreateCanvas();
        Text score = CreateText(canvas.transform, "0", new Vector2(0f, 205f), 64, TextAnchor.MiddleCenter, Color.white);
        Text status = CreateText(canvas.transform, "", new Vector2(0f, -208f), 22, TextAnchor.MiddleCenter, new Color32(180, 229, 245, 255));

        GameObject gameOverPanel = CreatePanel(canvas.transform, "GameOverPanel", "Fim de jogo", "Tentar novamente", "Menu");
        Button retry = gameOverPanel.transform.Find("PrimaryButton").GetComponent<Button>();
        Button menu = gameOverPanel.transform.Find("SecondaryButton").GetComponent<Button>();
        UnityEventTools.AddPersistentListener(retry.onClick, manager.RestartScene);
        UnityEventTools.AddPersistentListener(menu.onClick, manager.LoadMenu);

        GameObject completePanel = CreatePanel(canvas.transform, "DemoCompletePanel", "Demo concluida", "Jogar fase", "Menu");
        Button playFase = completePanel.transform.Find("PrimaryButton").GetComponent<Button>();
        Button menu2 = completePanel.transform.Find("SecondaryButton").GetComponent<Button>();
        UnityEventTools.AddPersistentListener(playFase.onClick, manager.LoadFase1);
        UnityEventTools.AddPersistentListener(menu2.onClick, manager.LoadMenu);

        SetPrivateField(manager, "demoMode", demoMode);
        SetPrivateField(manager, "player", player);
        SetPrivateField(manager, "spawner", spawner);
        SetPrivateField(manager, "scoreText", score);
        SetPrivateField(manager, "statusText", status);
        SetPrivateField(manager, "gameOverPanel", gameOverPanel);
        SetPrivateField(manager, "demoCompletePanel", completePanel);

        EditorSceneManager.SaveScene(scene, Scenes + "/" + sceneName + ".unity");
    }

    private static void ConfigureBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(Scenes + "/Menu.unity", true),
            new EditorBuildSettingsScene(Scenes + "/Demo.unity", true),
            new EditorBuildSettingsScene(Scenes + "/Fase1.unity", true)
        };
    }

    private static Camera CreateCamera(Color backgroundColor)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = backgroundColor;
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();
        return camera;
    }

    private static void CreateNightBackground()
    {
        GameObject moon = CreateSpriteObject("Lua", moonSprite, new Vector3(4.7f, 3.35f, 2f), new Vector3(1.35f, 1.35f, 1f));
        moon.GetComponent<SpriteRenderer>().sortingOrder = -4;

        for (int i = 0; i < 12; i++)
        {
            GameObject star = CreateSpriteObject("Estrela", orbSprite, new Vector3(-8f + i * 1.35f, Random.Range(1.5f, 4.4f), 3f), Vector3.one * Random.Range(0.08f, 0.18f));
            star.GetComponent<SpriteRenderer>().color = new Color32(181, 241, 255, 180);
            star.GetComponent<SpriteRenderer>().sortingOrder = -5;
        }
    }

    private static void CreateBoundsAndGround()
    {
        GameObject ground = CreateSpriteObject("ChaoCemiterio", groundSprite, new Vector3(0f, -4.75f, 0f), new Vector3(20f, 1f, 1f));
        ground.GetComponent<SpriteRenderer>().sortingOrder = -2;
        BoxCollider2D groundCollider = ground.AddComponent<BoxCollider2D>();
        groundCollider.size = new Vector2(1f, 1f);

        GameObject ceiling = new GameObject("LimiteSuperior");
        ceiling.transform.position = new Vector3(0f, 5.35f, 0f);
        BoxCollider2D ceilingCollider = ceiling.AddComponent<BoxCollider2D>();
        ceilingCollider.size = new Vector2(22f, 1f);
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(960f, 540f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
        eventSystem.AddComponent<InputSystemUIInputModule>();
#else
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif

        return canvas;
    }

    private static Text CreateText(Transform parent, string text, Vector2 anchoredPosition, int size, TextAnchor alignment, Color color)
    {
        GameObject textObject = new GameObject(text.Replace(" ", "") + "Text");
        textObject.transform.SetParent(parent, false);
        Text uiText = textObject.AddComponent<Text>();
        uiText.font = defaultFont;
        uiText.text = text;
        uiText.fontSize = size;
        uiText.alignment = alignment;
        uiText.color = color;
        uiText.resizeTextForBestFit = true;
        uiText.resizeTextMinSize = 14;
        uiText.resizeTextMaxSize = size;
        RectTransform rect = uiText.rectTransform;
        rect.sizeDelta = new Vector2(780f, 70f);
        rect.anchoredPosition = anchoredPosition;
        return uiText;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 anchoredPosition)
    {
        GameObject buttonObject = new GameObject(label.Replace(" ", "") + "Button");
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color32(56, 79, 110, 245);
        Button button = buttonObject.AddComponent<Button>();

        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(56, 79, 110, 245);
        colors.highlightedColor = new Color32(87, 123, 166, 255);
        colors.pressedColor = new Color32(39, 58, 86, 255);
        button.colors = colors;

        RectTransform rect = button.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(260f, 48f);
        rect.anchoredPosition = anchoredPosition;

        Text text = CreateText(buttonObject.transform, label, Vector2.zero, 22, TextAnchor.MiddleCenter, Color.white);
        text.rectTransform.sizeDelta = rect.sizeDelta;
        return button;
    }

    private static GameObject CreatePanel(Transform parent, string name, string title, string primaryLabel, string secondaryLabel)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        Image image = panel.AddComponent<Image>();
        image.color = new Color32(9, 12, 24, 220);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(430f, 245f);
        rect.anchoredPosition = Vector2.zero;

        CreateText(panel.transform, title, new Vector2(0f, 72f), 34, TextAnchor.MiddleCenter, Color.white);
        Button primary = CreateButton(panel.transform, primaryLabel, new Vector2(0f, 0f));
        primary.name = "PrimaryButton";
        Button secondary = CreateButton(panel.transform, secondaryLabel, new Vector2(0f, -62f));
        secondary.name = "SecondaryButton";
        return panel;
    }

    private static GameObject CreateAboutPanel(Transform parent)
    {
        GameObject panel = new GameObject("SobrePanel");
        panel.transform.SetParent(parent, false);
        Image image = panel.AddComponent<Image>();
        image.color = new Color32(9, 12, 24, 235);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(620f, 310f);
        rect.anchoredPosition = Vector2.zero;

        Text title = CreateText(panel.transform, "Sobre", new Vector2(0f, 112f), 28, TextAnchor.MiddleCenter, Color.white);
        title.name = "SobreTitleText";
        title.rectTransform.sizeDelta = new Vector2(560f, 42f);

        Text about = CreateText(panel.transform, AboutText, new Vector2(0f, 18f), 18, TextAnchor.UpperCenter, new Color32(190, 232, 245, 255));
        about.name = "SobreJogoText";
        about.rectTransform.sizeDelta = new Vector2(540f, 155f);
        about.resizeTextMinSize = 10;

        Button close = CreateButton(panel.transform, "Fechar", new Vector2(0f, -112f));
        close.name = "FecharSobreButton";
        return panel;
    }

    private static GameObject CreateSpriteObject(string name, Sprite sprite, Vector3 position, Vector3 scale)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = 0;
        return obj;
    }

    private static Sprite CreateSprite(string name, int width, int height, System.Func<int, int, int, int, Color32> painter)
    {
        string path = Generated + "/" + name + ".png";
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, painter(x, y, width, height));
            }
        }

        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 64f;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();

        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();

        if (sprite == null)
        {
            throw new System.InvalidOperationException("Nao consegui criar o sprite: " + path);
        }

        return sprite;
    }

    private static Color32 DrawGhost(int x, int y, int w, int h)
    {
        bool head = InEllipse(x, y, w * 0.5f, h * 0.55f, w * 0.35f, h * 0.34f);
        bool body = x > w * 0.18f && x < w * 0.82f && y > h * 0.18f && y < h * 0.58f;
        bool waves = y < h * 0.24f && y > h * 0.12f && Mathf.Sin(x * 0.18f) > -0.1f && x > w * 0.18f && x < w * 0.82f;
        bool eye = InEllipse(x, y, w * 0.38f, h * 0.62f, 6f, 8f) || InEllipse(x, y, w * 0.62f, h * 0.62f, 6f, 8f);
        bool blush = InEllipse(x, y, w * 0.31f, h * 0.5f, 5f, 3f) || InEllipse(x, y, w * 0.69f, h * 0.5f, 5f, 3f);
        bool highlight = InEllipse(x, y, w * 0.38f, h * 0.75f, 9f, 5f);

        if (eye)
        {
            return new Color32(18, 24, 36, 255);
        }

        if (blush)
        {
            return new Color32(158, 222, 247, 255);
        }

        if (highlight)
        {
            return new Color32(255, 255, 255, 255);
        }

        if (head || body || waves)
        {
            return new Color32(222, 249, 255, 255);
        }

        return new Color32(0, 0, 0, 0);
    }

    private static Color32 DrawTombstone(int x, int y, int w, int h)
    {
        bool top = InEllipse(x, y, w * 0.5f, h * 0.68f, w * 0.36f, h * 0.25f);
        bool body = x > w * 0.15f && x < w * 0.85f && y > h * 0.05f && y < h * 0.7f;
        bool engraving = x > w * 0.36f && x < w * 0.64f && y > h * 0.37f && y < h * 0.43f;
        bool edge = (x > w * 0.15f && x < w * 0.22f && y > h * 0.06f && y < h * 0.62f) || (x > w * 0.78f && x < w * 0.85f && y > h * 0.06f && y < h * 0.62f);
        bool crack = Mathf.Abs((y - h * 0.48f) - (x - w * 0.5f) * 1.2f) < 2f && x > w * 0.48f && x < w * 0.68f;

        if (engraving)
        {
            return new Color32(62, 66, 78, 255);
        }

        if (edge || crack)
        {
            return new Color32(88, 94, 109, 255);
        }

        if (top || body)
        {
            return new Color32(126, 133, 148, 255);
        }

        return new Color32(0, 0, 0, 0);
    }

    private static Color32 DrawBranch(int x, int y, int w, int h)
    {
        bool trunk = x > w * 0.34f && x < w * 0.66f;
        bool twigA = Mathf.Abs((y - h * 0.58f) - (x - w * 0.4f) * 1.05f) < 8f && x < w * 0.48f;
        bool twigB = Mathf.Abs((y - h * 0.35f) + (x - w * 0.6f) * 0.85f) < 8f && x > w * 0.52f;
        bool thorn = (Mathf.Abs((y - h * 0.74f) + (x - w * 0.55f) * 1.4f) < 5f && x > w * 0.55f) ||
                     (Mathf.Abs((y - h * 0.22f) - (x - w * 0.45f) * 1.4f) < 5f && x < w * 0.45f);

        if (trunk || twigA || twigB || thorn)
        {
            return new Color32(78, 47, 38, 255);
        }

        return new Color32(0, 0, 0, 0);
    }

    private static Color32 Circle(int x, int y, int w, int h, Color32 color)
    {
        return InEllipse(x, y, w * 0.5f, h * 0.5f, w * 0.42f, h * 0.42f) ? color : new Color32(0, 0, 0, 0);
    }

    private static bool InEllipse(int x, int y, float cx, float cy, float rx, float ry)
    {
        float dx = (x - cx) / rx;
        float dy = (y - cy) / ry;
        return dx * dx + dy * dy <= 1f;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        field.SetValue(target, value);
    }
}
