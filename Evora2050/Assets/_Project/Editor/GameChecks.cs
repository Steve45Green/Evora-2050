using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Verificações automáticas da lógica do jogo. Menu: Évora 2050 > Verificar lógica.
public static class GameChecks
{
    // Efeitos esperados (Clima, Cidade, Mobilidade), copiados do pitch.
    static readonly int[][][] Expected =
    {
        new[] { new[] { 15, 10, -10 }, new[] { 5, -5, 10 } },
        new[] { new[] { 15, -10, 0 }, new[] { 10, 5, -5 }, new[] { 5, 5, 5 } },
        new[] { new[] { 0, 15, -5 }, new[] { 0, -10, 10 }, new[] { 5, 10, 0 } },
    };
    static readonly int[] Years = { 2025, 2035, 2045, 2050 };

    static int failures;

    [MenuItem("Évora 2050/Verificar lógica")]
    static void RunMenu()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Évora 2050: sai do modo Play antes de verificar.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        bool ok = Run();
        EditorUtility.DisplayDialog("Évora 2050", ok ? "Tudo certo: a lógica do jogo está correta." : "Há problemas: vê os erros na Consola.", "OK");
    }

    public static bool Run()
    {
        failures = 0;
        GameManager game = OpenMain();
        if (game == null) return false;
        var decision = Object.FindFirstObjectByType<DecisionUI>(FindObjectsInactive.Include);
        var ending = Object.FindFirstObjectByType<EndingUI>(FindObjectsInactive.Include);

        CheckData(game);

        game.StartGame();
        Check(game.Clima == 50 && game.Cidade == 50 && game.Mobilidade == 50, "os três medidores começam em 50");
        Check(game.Year == 2025 && game.DecisionIndex == 0 && !game.IsOver, "o jogo começa em 2025, na primeira decisão");
        Check(decision.gameObject.activeSelf && decision.ButtonCount == 2, "a primeira pergunta tem 2 botões");
        Check(!ending.gameObject.activeSelf, "o painel final começa escondido");

        CheckAllPaths(game, decision, ending);

        var endingFields = new SerializedObject(ending);
        Check(endingFields.FindProperty("game").objectReferenceValue == game
              && endingFields.FindProperty("replayButton").objectReferenceValue != null,
              "o botão \"Jogar outra vez\" está ligado ao GameManager");
        game.StartGame();
        Check(game.Clima == 50 && game.Cidade == 50 && game.Mobilidade == 50 && game.Year == 2025
              && game.DecisionIndex == 0 && !game.IsOver && !ending.gameObject.activeSelf && decision.ButtonCount == 2,
              "reiniciar repõe os medidores a 50 e volta a 2025");

        CheckZeroEndsGame(game);

        EditorSceneManager.OpenScene(SceneBuilder.ScenePath, OpenSceneMode.Single); // descarta o que os testes mudaram
        Debug.Log(failures == 0 ? "[Évora 2050] Todas as verificações passaram." : $"[Évora 2050] {failures} verificação(ões) falharam.");
        return failures == 0;
    }

    static void CheckData(GameManager game)
    {
        DecisionData[] decisions = game.Decisions;
        Check(decisions.Length == 3, "há 3 decisões");
        for (int d = 0; d < Math.Min(3, decisions.Length); d++)
        {
            Check(decisions[d].year == Years[d], $"a decisão {d + 1} é em {Years[d]}");
            Check(decisions[d].options.Length == Expected[d].Length, $"a decisão {d + 1} tem {Expected[d].Length} opções");
            for (int o = 0; o < Math.Min(Expected[d].Length, decisions[d].options.Length); o++)
            {
                DecisionOption option = decisions[d].options[o];
                int[] e = Expected[d][o];
                Check(option.clima == e[0] && option.cidade == e[1] && option.mobilidade == e[2],
                      $"\"{option.text}\": Clima {e[0]:+0;-0;0}, Cidade {e[1]:+0;-0;0}, Mobilidade {e[2]:+0;-0;0}");
            }
        }
    }

    // Joga os 18 percursos possíveis e compara com contas feitas à parte.
    static void CheckAllPaths(GameManager game, DecisionUI decision, EndingUI ending)
    {
        var results = new Dictionary<Ending, List<string>>();
        foreach (Ending e in Enum.GetValues(typeof(Ending))) results[e] = new List<string>();
        int failuresBefore = failures;

        for (int a = 0; a < 2; a++)
        for (int b = 0; b < 3; b++)
        for (int c = 0; c < 3; c++)
        {
            int[] path = { a, b, c };
            string name = string.Concat(path.Select(i => "ABC"[i]));
            int clima = 50, cidade = 50, mobilidade = 50;
            game.StartGame();

            for (int step = 0; step < 3; step++)
            {
                int[] e = Expected[step][path[step]];
                clima = Mathf.Clamp(clima + e[0], 0, 100);
                cidade = Mathf.Clamp(cidade + e[1], 0, 100);
                mobilidade = Mathf.Clamp(mobilidade + e[2], 0, 100);
                game.Choose(path[step]);

                bool last = step == 2;
                Check(game.Clima == clima && game.Cidade == cidade && game.Mobilidade == mobilidade,
                      $"{name}, passo {step + 1}: medidores {game.Clima}/{game.Cidade}/{game.Mobilidade}, esperado {clima}/{cidade}/{mobilidade}", false);
                Check(game.Year == Years[step + 1], $"{name}, passo {step + 1}: ano {game.Year}, esperado {Years[step + 1]}", false);
                Check(game.IsOver == last, $"{name}, passo {step + 1}: o jogo {(last ? "devia" : "não devia")} ter acabado", false);
                if (!last)
                    Check(decision.ButtonCount == Expected[step + 1].Length,
                          $"{name}, passo {step + 1}: {decision.ButtonCount} botões, esperado {Expected[step + 1].Length}", false);
            }

            Ending expected = ExpectedEnding(clima, cidade, mobilidade);
            Check(game.Result == expected, $"{name}: final {game.Result}, esperado {expected}", false);
            Check(ending.gameObject.activeSelf && !decision.gameObject.activeSelf, $"{name}: o painel final aparece em 2050", false);
            results[game.Result].Add($"{name} ({clima}/{cidade}/{mobilidade})");
        }

        Check(failures == failuresBefore, "os 18 percursos dão os medidores, os anos e os finais esperados");
        foreach (KeyValuePair<Ending, List<string>> pair in results)
            Debug.Log($"[Évora 2050] Final {pair.Key}: {pair.Value.Count} percurso(s) {string.Join(", ", pair.Value)}");
    }

    static Ending ExpectedEnding(int clima, int cidade, int mobilidade)
    {
        if (clima <= 0 || cidade <= 0 || mobilidade <= 0) return Ending.Perdida;
        if (clima >= 60 && cidade >= 60 && mobilidade >= 60) return Ending.Viva;
        if (clima >= 30 && cidade >= 30 && mobilidade >= 30) return Ending.Possivel;
        return Ending.Desigual;
    }

    // Com os números do pitch nenhum medidor chega a 0, por isso a regra é testada com dados alterados só em memória.
    static void CheckZeroEndsGame(GameManager game)
    {
        var so = new SerializedObject(game);
        so.FindProperty("decisions.Array.data[0].options.Array.data[0].cidade").intValue = -60;
        so.ApplyModifiedPropertiesWithoutUndo();

        game.StartGame();
        game.Choose(0);
        Check(game.IsOver && game.Result == Ending.Perdida && game.Cidade == 0 && game.DecisionIndex == 1,
              "um medidor a 0 acaba logo o jogo com \"Évora perdida\"");
    }

    static GameManager OpenMain()
    {
        if (!File.Exists(SceneBuilder.ScenePath))
        {
            Check(false, "a cena Main existe (corre primeiro Évora 2050 > Build Scene)");
            return null;
        }
        EditorSceneManager.OpenScene(SceneBuilder.ScenePath, OpenSceneMode.Single);
        var game = Object.FindFirstObjectByType<GameManager>();
        Check(game != null, "a cena Main tem um GameManager", false);
        return game;
    }

    static void Check(bool condition, string message, bool logSuccess = true)
    {
        if (!condition)
        {
            failures++;
            Debug.LogError("[Évora 2050] FALHOU: " + message);
        }
        else if (logSuccess)
        {
            Debug.Log("[Évora 2050] OK: " + message);
        }
    }

    // ---------- Teste em modo Play (só batchmode): carrega nos botões a sério ----------
    // Unity.exe -batchmode -projectPath <pasta> -executeMethod GameChecks.PlayTestFromCommandLine
    const string PlayTestKey = "Evora2050.PlayTest";
    static int playStep;
    static int playErrors;
    static int editorErrors;
    static double nextPlayStepAt;
    static double playTestDeadline;

    public static void PlayTestFromCommandLine()
    {
        EditorSceneManager.OpenScene(SceneBuilder.ScenePath, OpenSceneMode.Single);
        SessionState.SetBool(PlayTestKey, true);
        StartPlayTestLoop();
        EditorApplication.EnterPlaymode();
    }

    // Ao entrar em Play o Unity recarrega os scripts; isto retoma o teste depois disso.
    [InitializeOnLoadMethod]
    static void ResumePlayTest()
    {
        if (SessionState.GetBool(PlayTestKey, false)) StartPlayTestLoop();
    }

    static void StartPlayTestLoop()
    {
        failures = playErrors = editorErrors = playStep = 0;
        nextPlayStepAt = 0;
        playTestDeadline = EditorApplication.timeSinceStartup + 120;
        EditorApplication.update -= PlayTestStep;
        EditorApplication.update += PlayTestStep;
        Application.logMessageReceived -= CountErrors;
        Application.logMessageReceived += CountErrors;
    }

    static void PlayTestStep()
    {
        if (EditorApplication.timeSinceStartup > playTestDeadline)
        {
            Check(false, "Play: o teste acabou dentro do tempo");
            FinishPlayTest();
            return;
        }
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < nextPlayStepAt) return;
        nextPlayStepAt = EditorApplication.timeSinceStartup + 0.6; // mais do que o inputDelay dos botões
        var game = Object.FindFirstObjectByType<GameManager>();
        if (game == null) return;

        switch (playStep++)
        {
            case 0:
                Check(game.Clima == 50 && game.Cidade == 50 && game.Mobilidade == 50 && game.Year == 2025 && TextOf("Year") == "2025",
                      "Play: o jogo arranca em 2025 com os medidores a 50");
                Click("Choice 1");
                Click("Choice 1"); // duplo clique: o segundo tem de ser ignorado
                break;
            case 1:
                Check(game.Year == 2035 && game.Clima == 65 && game.Cidade == 60 && game.Mobilidade == 40,
                      "Play: carregar em A leva a 2035 (65/60/40) e o duplo clique só conta uma vez");
                Check(GameObject.Find("Choice 3") != null, "Play: a pergunta de 2035 mostra 3 botões");
                Click("Choice 1");
                break;
            case 2:
                Check(game.Year == 2045 && TextOf("Year") == "2045", "Play: a segunda escolha leva a 2045");
                Click("Choice 2");
                break;
            case 3:
                Check(game.IsOver && game.Year == 2050 && game.Result == Ending.Possivel && TextOf("Year") == "2050"
                      && GameObject.Find("Ending") != null && GameObject.Find("Decision") == null,
                      "Play: em 2050 aparece o painel final (A, A, B: Évora possível)");
                Click("Replay Button");
                break;
            default:
                Check(game.Clima == 50 && game.Cidade == 50 && game.Mobilidade == 50 && game.Year == 2025 && !game.IsOver
                      && GameObject.Find("Ending") == null && GameObject.Find("Choice 2") != null && GameObject.Find("Choice 3") == null,
                      "Play: o botão \"Jogar outra vez\" repõe os medidores a 50 e volta a 2025");
                Check(TextOf("Year") == "2025" && TextOf("Clima Value") == "50" && TextOf("Cidade Value") == "50" && TextOf("Mobilidade Value") == "50",
                      "Play: o ano e os valores no ecrã voltam ao início");
                Check(playErrors == 0, $"Play: o jogo não deu erros nem exceções ({playErrors}; erros internos do editor ignorados: {editorErrors})");
                FinishPlayTest();
                break;
        }
    }

    static void Click(string name)
    {
        GameObject go = GameObject.Find(name);
        if (go != null) go.GetComponent<Button>().onClick.Invoke();
        else Check(false, "Play: o botão " + name + " existe");
    }

    static string TextOf(string name)
    {
        GameObject go = GameObject.Find(name);
        return go != null ? go.GetComponent<TMPro.TMP_Text>().text : null;
    }

    // Conta só erros que passam pelo nosso código; os internos do editor (ex.: o indexador de pesquisa) ficam à parte.
    static void CountErrors(string message, string stack, LogType type)
    {
        bool isError = type == LogType.Error || type == LogType.Exception || type == LogType.Assert;
        if (!isError || message.StartsWith("[Évora 2050]")) return;
        if (stack.Contains("UnityEditor.") && !stack.Contains("_Project")) editorErrors++;
        else playErrors++;
    }

    static void FinishPlayTest()
    {
        EditorApplication.update -= PlayTestStep;
        Application.logMessageReceived -= CountErrors;
        SessionState.EraseBool(PlayTestKey);
        Debug.Log(failures == 0 ? "[Évora 2050] Teste em modo Play: tudo certo." : $"[Évora 2050] Teste em modo Play: {failures} falha(s).");
        EditorApplication.Exit(failures == 0 ? 0 : 1);
    }

    // Só para batchmode: grava imagens da cena para rever o aspeto sem abrir o editor.
    public static void CaptureScreenshots(string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            GameManager game = OpenMain();
            game.StartGame();
            Capture(Path.Combine(folder, "1-inicio-2025.png"));
            game.Choose(0);
            Capture(Path.Combine(folder, "2-escolha-A-2035.png"));
            game.StartGame();
            game.Choose(1); game.Choose(2); game.Choose(0); // B, C, A: Évora viva
            Capture(Path.Combine(folder, "3-final-BCA.png"));
            game.StartGame();
            game.Choose(0); game.Choose(0); game.Choose(1); // A, A, B
            Capture(Path.Combine(folder, "4-final-AAB.png"));
            game.StartGame();
            game.Choose(1); game.Choose(1); game.Choose(1); // B, B, B: parque solar, autocarros e todos os carros
            Capture(Path.Combine(folder, "5-final-BBB.png"));
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Évora 2050] Não consegui gravar as imagens: " + e);
        }
        EditorSceneManager.OpenScene(SceneBuilder.ScenePath, OpenSceneMode.Single);
    }

    static void Capture(string file)
    {
        const int width = 1920, height = 1080;
        Camera camera = Camera.main;
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        var scaler = canvas.GetComponent<CanvasScaler>();
        var texture = new RenderTexture(width, height, 24);
        bool asyncShaders = UnityEditor.ShaderUtil.allowAsyncCompilation;
        UnityEditor.ShaderUtil.allowAsyncCompilation = false;
        try
        {
            camera.targetTexture = texture;
            scaler.enabled = false;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            canvas.scaleFactor = 1f;
            Canvas.ForceUpdateCanvases();

            var request = new RenderPipeline.StandardRequest { destination = texture };
            if (RenderPipeline.SupportsRenderRequest(camera, request))
                RenderPipeline.SubmitRenderRequest(camera, request);
            else
                camera.Render();

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = texture;
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            File.WriteAllBytes(file, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            Debug.Log("[Évora 2050] Imagem gravada: " + file);
        }
        finally
        {
            camera.targetTexture = null;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            scaler.enabled = true;
            texture.Release();
            Object.DestroyImmediate(texture);
            UnityEditor.ShaderUtil.allowAsyncCompilation = asyncShaders;
        }
    }
}
