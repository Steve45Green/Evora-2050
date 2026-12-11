using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
using Object = UnityEngine.Object;

// Constrói a cena Main do zero e liga todas as referências.
// Menu: Évora 2050 > Build Scene. Atenção: alterações feitas à mão na cena perdem-se ao reconstruir.
public static class SceneBuilder
{
    public const string SceneFolder = "Assets/_Project/Scenes";
    public const string ScenePath = SceneFolder + "/Main.unity";
    const int UILayer = 5;
    const float GroundY = 380f; // linha do chão dentro da ilustração

    // Paleta: cal branca, barras amarelas, telhados de barro e granito.
    static readonly Color BackgroundColor = Hex("F4EDE1");
    static readonly Color Ink = Hex("23303B");
    static readonly Color Cream = Hex("F4EDE1");
    static readonly Color Ochre = Hex("E0A526");
    static readonly Color OchreLight = Hex("F2C35B");
    static readonly Color OchreDark = Hex("B07A12");
    static readonly Color Wall = Hex("FBF8F2");
    static readonly Color Roof = Hex("C2603A");
    static readonly Color Granite = Hex("B5AA96");
    static readonly Color GraniteDark = Hex("968B78");
    static readonly Color Marble = Hex("EEE7D8");
    static readonly Color Ground = Hex("CDB892");
    static readonly Color Hill = Hex("A9B46C");
    static readonly Color Leaf = Hex("4E9A51");
    static readonly Color Trunk = Hex("7A5235");
    static readonly Color SolarBlue = Hex("24476B");
    static readonly Color Dark = Hex("3A4651");
    static readonly Color Glass = Hex("BFE3F2");
    static readonly Color AwningRed = Hex("D1495B");
    static readonly Color BusColor = Hex("E76F51");
    static readonly Color BarBack = Hex("DDD4C4");
    static readonly Color WindowEmpty = Hex("737F94");
    static readonly string[] MeterNames = { "Clima", "Cidade", "Mobilidade" };
    static readonly Color[] MeterColors = { Hex("2A9D8F"), Hex("E0A526"), Hex("457B9D") };
    static readonly Color[] CarColors = { Hex("D1495B"), Hex("457B9D"), Hex("2A9D8F"), Hex("EDAE49"), Hex("6C757D") };

    static Sprite rounded;
    static Sprite circle;

    [MenuItem("Évora 2050/Build Scene")]
    static void BuildSceneMenu()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Évora 2050: sai do modo Play antes de construir a cena.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (Build()) Debug.Log("Évora 2050: cena construída em " + ScenePath + ". Carrega em Play.");
    }

    // Batchmode: Unity.exe -batchmode -projectPath <pasta> -executeMethod SceneBuilder.BuildFromCommandLine [-screenshots <pasta>]
    public static void BuildFromCommandLine()
    {
        bool ok = false;
        try
        {
            PlayerSettings.productName = "Évora 2050";
            ok = Build() && GameChecks.Run();
            string screenshots = GetArgument("-screenshots");
            if (ok && screenshots != null) GameChecks.CaptureScreenshots(screenshots);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            ok = false;
        }
        EditorApplication.Exit(ok ? 0 : 1);
    }

    public static bool Build()
    {
        if (Resources.Load<TMP_Settings>("TMP Settings") == null)
        {
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            Debug.LogWarning("Évora 2050: a importar o TextMesh Pro Essential Resources. Quando acabar, corre outra vez Évora 2050 > Build Scene.");
            return false;
        }

        rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera();
        CreateEventSystem();
        RectTransform content = CreateCanvas();

        Label("Title", content, "Évora 2050", 56, Ink, TextAlignmentOptions.Left, 180, 30, 800, 90, true);
        TextMeshProUGUI year = Label("Year", content, "2025", 84, OchreDark, TextAlignmentOptions.Right, 1340, 20, 400, 110, true);

        CityView city = BuildCity(content);
        StatsUI stats = BuildStats(content);
        DecisionUI decision = BuildDecision(content);
        EndingUI ending = BuildEnding(content);

        GameManager game = new GameObject("Game").AddComponent<GameManager>();
        Wire(game, "yearText", year);
        Wire(game, "statsUI", stats);
        Wire(game, "decisionUI", decision);
        Wire(game, "endingUI", ending);
        Wire(game, "cityView", city);
        Wire(ending, "game", game);
        ending.gameObject.SetActive(false);

        if (!AssetDatabase.IsValidFolder(SceneFolder)) AssetDatabase.CreateFolder("Assets/_Project", "Scenes");
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError("Évora 2050: não consegui guardar " + ScenePath);
            return false;
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        return true;
    }

    static void CreateCamera()
    {
        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BackgroundColor;
        camera.transform.position = new Vector3(0f, 0f, -10f);
    }

    static void CreateEventSystem()
    {
        var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        eventSystem.AddComponent<InputSystemUIInputModule>();
#else
        eventSystem.AddComponent<StandaloneInputModule>();
#endif
    }

    // Canvas em Scale With Screen Size (1920x1080, modo Expand): o conteúdo fica numa moldura
    // de 1920x1080 centrada, que nunca é cortada em ecrãs com outras proporções.
    static RectTransform CreateCanvas()
    {
        var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = UILayer;
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var canvas = (RectTransform)go.transform;
        Stretch(Box("Background", canvas, BackgroundColor, 0, 0, 0, 0).rectTransform);

        RectTransform content = NewRect("Content", canvas);
        content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 0.5f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(1920f, 1080f);
        return content;
    }

    static CityView BuildCity(RectTransform content)
    {
        RectTransform area = Place(NewRect("City", content), 180, 140, 1560, 440);
        area.gameObject.AddComponent<RectMask2D>();
        var view = area.gameObject.AddComponent<CityView>();

        Image sky = Box("Sky", area, Hex("F4A964"), 0, 0, 0, 0);
        Stretch(sky.rectTransform);
        Image sun = Box("Sun", area, Hex("FFE9A0"), 690, 34, 104, 104, circle);
        // Colina fora da cidade, onde pode aparecer o parque solar (os painéis seguem a encosta).
        const float hillPeakX = 1450f, hillPeakY = 185f, hillHalfWidth = 560f;
        HillShape(area, hillPeakX, hillPeakY, hillHalfWidth);
        var solarPark = new List<Object>();
        for (int i = 0; i < 5; i++)
        {
            float centerX = hillPeakX + (i - 2) * 44f;
            float surfaceY = hillPeakY + Mathf.Abs(centerX - hillPeakX) * (GroundY - hillPeakY) / hillHalfWidth;
            solarPark.Add(Box("Solar Park Panel " + (i + 1), area, SolarBlue, centerX - 17, surfaceY - 12, 34, 14).gameObject);
        }

        var windows = new List<Object>();
        var roofPanels = new List<Object>();
        var publicPanels = new List<Object>();
        var awnings = new List<Object>();

        // Torre da Sé
        Diamond("Tower Spire", area, GraniteDark, 115, 72, 76);
        Box("Tower", area, Granite, 60, 72, 110, 308);
        ArchWindow("Tower Window 1", area, Dark, 103, 110, 24, 48);
        ArchWindow("Tower Window 2", area, Dark, 103, 210, 24, 48);

        House(area, "House A", 190, 210, 210, windows, roofPanels);

        // Edifício com arcadas, como na Praça do Giraldo. É o "edifício público".
        Box("Arcade Roof", area, Roof, 414, 166, 392, 14);
        Box("Arcade", area, Wall, 420, 180, 380, 200);
        Box("Arcade Cornice", area, Ochre, 420, 180, 380, 12);
        for (int i = 0; i < 4; i++)
            windows.Add(Box("Arcade Window " + (i + 1), area, WindowEmpty, 420 + 76 * (i + 1) - 15, 216, 30, 40));
        for (int i = 0; i < 5; i++)
        {
            float left = 445 + i * 71;
            ArchWindow("Arch " + (i + 1), area, Dark, left, 295, 46, 85);
            awnings.Add(Box("Awning " + (i + 1), area, AwningRed, left - 8, 284, 62, 14).gameObject);
        }
        for (int i = 0; i < 4; i++)
            publicPanels.Add(Box("Public Panel " + (i + 1), area, SolarBlue, 432 + i * 91, 154, 83, 12).gameObject);

        // Templo Romano
        Box("Temple Podium", area, GraniteDark, 840, 318, 290, 62);
        for (int i = 0; i < 6; i++)
        {
            float x = 852 + i * 50;
            Box("Temple Column " + (i + 1), area, Granite, x, 190, 24, 128);
            Box("Temple Capital " + (i + 1), area, Marble, x - 4, 182, 32, 10);
        }
        Box("Temple Architrave", area, GraniteDark, 846, 168, 236, 16);

        House(area, "House B", 1160, 240, 170, windows, roofPanels);
        House(area, "House C", 1350, 255, 190, windows, roofPanels);

        Box("Ground", area, Ground, 0, GroundY, 1560, 60);

        var trees = new List<Object>();
        float[] treeX = { 180, 410, 820, 1145, 1342 };
        for (int i = 0; i < treeX.Length; i++)
            trees.Add(Tree(area, "Tree " + (i + 1), treeX[i]));

        // Autocarros e carros em sítios diferentes, para nunca se sobreporem.
        var buses = new List<Object> { Bus(area, "Tour Bus 1", 480), Bus(area, "Tour Bus 2", 870) };

        var cars = new List<Object>();
        float[] carX = { 60, 250, 730, 1180, 1400 };
        for (int i = 0; i < carX.Length; i++)
            cars.Add(Car(area, "Car " + (i + 1), carX[i], CarColors[i]));

        Wire(view, "sky", sky);
        Wire(view, "sun", sun);
        WireArray(view, "trees", trees);
        WireArray(view, "awnings", awnings);
        WireArray(view, "cars", cars);
        WireArray(view, "tourBuses", buses);
        WireArray(view, "roofPanels", roofPanels);
        WireArray(view, "solarPark", solarPark);
        WireArray(view, "publicPanels", publicPanels);
        WireArray(view, "windows", windows);
        return view;
    }

    // Casa alentejana: parede branca, barra amarela e telhado de barro.
    static void House(RectTransform area, string name, float x, float top, float width, List<Object> windows, List<Object> roofPanels)
    {
        Box(name + " Roof", area, Roof, x - 6, top - 14, width + 12, 14);
        Box(name, area, Wall, x, top, width, GroundY - top);
        Box(name + " Stripe", area, Ochre, x, GroundY - 22, width, 22);
        Box(name + " Door", area, Dark, x + width / 2f - 18, GroundY - 64, 36, 64);
        for (int i = 1; i <= 2; i++)
            windows.Add(Box(name + " Window " + i, area, WindowEmpty, x + width * i / 3f - 15, top + 24, 30, 36));

        float panelWidth = (width - 40f) / 3f;
        for (int i = 0; i < 3; i++)
            roofPanels.Add(Box(name + " Roof Panel " + (i + 1), area, SolarBlue, x + 12 + i * (panelWidth + 8), top - 26, panelWidth, 12).gameObject);
    }

    // Colina de arestas nítidas: um quadrado rodado 45° dentro de um pai achatado na vertical.
    static void HillShape(RectTransform area, float peakX, float peakY, float halfWidth)
    {
        RectTransform hill = NewRect("Hill", area);
        hill.anchorMin = hill.anchorMax = new Vector2(0f, 1f);
        hill.pivot = new Vector2(0.5f, 0.5f);
        hill.anchoredPosition = new Vector2(peakX, -GroundY);
        hill.sizeDelta = Vector2.zero;
        hill.localScale = new Vector3(1f, (GroundY - peakY) / halfWidth, 1f);
        Diamond("Hill Shape", hill, Hill, 0f, 0f, halfWidth * Mathf.Sqrt(2f));
    }

    static GameObject Tree(RectTransform area, string name, float centerX)
    {
        RectTransform tree = Place(NewRect(name, area), centerX - 45, 255, 90, 145);
        Box("Trunk", tree, Trunk, 38, 45, 14, 100);
        Box("Crown", tree, Leaf, 0, 0, 90, 90, circle);
        return tree.gameObject;
    }

    static GameObject Car(RectTransform area, string name, float x, Color color)
    {
        RectTransform car = Place(NewRect(name, area), x, 368, 96, 72);
        Box("Cabin", car, color, 22, 0, 52, 28, rounded);
        Box("Glass", car, Glass, 30, 6, 36, 14, rounded);
        Box("Body", car, color, 0, 22, 96, 32, rounded);
        Box("Wheel L", car, Dark, 12, 44, 24, 24, circle);
        Box("Wheel R", car, Dark, 60, 44, 24, 24, circle);
        return car.gameObject;
    }

    static GameObject Bus(RectTransform area, string name, float x)
    {
        RectTransform bus = Place(NewRect(name, area), x, 352, 210, 86);
        Box("Body", bus, BusColor, 0, 6, 210, 58, rounded);
        for (int i = 0; i < 5; i++)
            Box("Window " + (i + 1), bus, Glass, 14 + i * 38, 16, 28, 20, rounded);
        Box("Stripe", bus, Cream, 0, 44, 210, 8);
        Box("Wheel L", bus, Dark, 24, 56, 28, 28, circle);
        Box("Wheel R", bus, Dark, 158, 56, 28, 28, circle);
        return bus.gameObject;
    }

    static StatsUI BuildStats(RectTransform content)
    {
        RectTransform row = Place(NewRect("Stats", content), 180, 600, 1560, 90);
        var stats = row.gameObject.AddComponent<StatsUI>();
        var fills = new List<Object>();
        var values = new List<Object>();
        var changes = new List<Object>();
        for (int i = 0; i < 3; i++)
        {
            float x = i * 535f;
            string meter = MeterNames[i];
            Label(meter + " Name", row, meter, 32, Ink, TextAlignmentOptions.Left, x, 0, 250, 44, true);
            changes.Add(Label(meter + " Change", row, "", 30, Ink, TextAlignmentOptions.Right, x + 250, 0, 120, 44, true));
            values.Add(Label(meter + " Value", row, "50", 32, Ink, TextAlignmentOptions.Right, x + 370, 0, 120, 44, true));

            Image bar = Box(meter + " Bar", row, BarBack, x, 52, 490, 28, rounded);
            RectTransform fill = Box(meter + " Fill", bar.rectTransform, MeterColors[i], 0, 0, 0, 0, rounded).rectTransform;
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(0.5f, 1f);
            fill.pivot = new Vector2(0f, 0.5f);
            fill.offsetMin = fill.offsetMax = Vector2.zero;
            fills.Add(fill);
        }
        WireArray(stats, "fills", fills);
        WireArray(stats, "values", values);
        WireArray(stats, "changeTexts", changes);
        return stats;
    }

    static DecisionUI BuildDecision(RectTransform content)
    {
        RectTransform root = Place(NewRect("Decision", content), 180, 715, 1560, 330);
        var ui = root.gameObject.AddComponent<DecisionUI>();

        TextMeshProUGUI place = Label("Place", root, "PRAÇA DO GIRALDO", 28, OchreDark, TextAlignmentOptions.Center, 0, 0, 1560, 40, true);
        place.characterSpacing = 8f;
        TextMeshProUGUI question = Label("Question", root, "", 44, Ink, TextAlignmentOptions.Center, 0, 44, 1560, 110, true);

        RectTransform choices = Place(NewRect("Choices", root), 0, 180, 1560, 130);
        var layout = choices.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 30f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;

        Button template = CreateButton("Choice Template", root, "Opção", 30, 0, 0, 500, 130);
        template.gameObject.AddComponent<LayoutElement>().preferredWidth = 500f;
        template.gameObject.SetActive(false);

        Wire(ui, "placeText", place);
        Wire(ui, "questionText", question);
        Wire(ui, "buttonContainer", choices);
        Wire(ui, "buttonTemplate", template);
        return ui;
    }

    static EndingUI BuildEnding(RectTransform content)
    {
        Image panel = Box("Ending", content, Ink, 180, 715, 1560, 330, rounded);
        panel.raycastTarget = true;
        var ui = panel.gameObject.AddComponent<EndingUI>();

        TextMeshProUGUI title = Label("Ending Title", panel.rectTransform, "Évora viva", 64, Cream, TextAlignmentOptions.Center, 0, 26, 1560, 80, true);
        TextMeshProUGUI body = Label("Ending Text", panel.rectTransform, "", 36, Cream, TextAlignmentOptions.Center, 140, 108, 1280, 100);
        Button replay = CreateButton("Replay Button", panel.rectTransform, "Jogar outra vez", 34, 570, 226, 420, 80);

        Wire(ui, "titleText", title);
        Wire(ui, "bodyText", body);
        Wire(ui, "replayButton", replay);
        return ui;
    }

    static Button CreateButton(string name, Transform parent, string text, float fontSize, float x, float y, float width, float height)
    {
        Image image = Box(name, parent, Color.white, x, y, width, height, rounded);
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = Ochre;
        colors.highlightedColor = OchreLight;
        colors.selectedColor = OchreLight;
        colors.pressedColor = OchreDark;
        colors.disabledColor = BarBack;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        TextMeshProUGUI label = Label("Text", image.rectTransform, text, fontSize, Ink, TextAlignmentOptions.Center, 0, 0, 0, 0, true);
        Stretch(label.rectTransform, 24f, 10f);
        label.enableAutoSizing = true;
        label.fontSizeMin = 20f;
        label.fontSizeMax = fontSize;
        return button;
    }

    // ---------- Ajudas ----------

    static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = UILayer;
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    // Coordenadas em píxeis a partir do canto superior esquerdo do pai (y cresce para baixo).
    static RectTransform Place(RectTransform rt, float x, float y, float width, float height)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(width, height);
        return rt;
    }

    static RectTransform Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
        return rt;
    }

    static Image Box(string name, Transform parent, Color color, float x, float y, float width, float height, Sprite sprite = null)
    {
        RectTransform rt = Place(NewRect(name, parent), x, y, width, height);
        var image = rt.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        if (sprite != null)
        {
            image.sprite = sprite;
            image.type = sprite == rounded ? Image.Type.Sliced : Image.Type.Simple;
        }
        return image;
    }

    static Image Diamond(string name, Transform parent, Color color, float centerX, float centerY, float size)
    {
        Image image = Box(name, parent, color, 0, 0, size, size);
        RectTransform rt = image.rectTransform;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(centerX, -centerY);
        rt.localRotation = Quaternion.Euler(0f, 0f, 45f);
        return image;
    }

    // Janela ou arco: um círculo por cima de um retângulo.
    static void ArchWindow(string name, Transform parent, Color color, float x, float y, float width, float height)
    {
        Box(name + " Top", parent, color, x, y, width, width, circle);
        Box(name, parent, color, x, y + width / 2f, width, height - width / 2f);
    }

    static TextMeshProUGUI Label(string name, Transform parent, string text, float size, Color color,
                                 TextAlignmentOptions alignment, float x, float y, float width, float height, bool bold = false)
    {
        RectTransform rt = Place(NewRect(name, parent), x, y, width, height);
        var label = rt.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        label.raycastTarget = false;
        return label;
    }

    static void Wire(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        Property(so, field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void WireArray(Object target, string field, List<Object> values)
    {
        var so = new SerializedObject(target);
        SerializedProperty array = Property(so, field);
        array.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static SerializedProperty Property(SerializedObject so, string field) =>
        so.FindProperty(field) ?? throw new Exception($"SceneBuilder: o campo '{field}' não existe em {so.targetObject.GetType().Name}.");

    static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out Color color) ? color : Color.magenta;

    static string GetArgument(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
