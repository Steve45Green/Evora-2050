using TMPro;
using UnityEngine;

public enum Ending { Viva, Possivel, Desigual, Perdida }

// Estado do jogo: medidores, ano, decisão atual e fim.
public class GameManager : MonoBehaviour
{
    public const int StartValue = 50;
    public const int MinValue = 0;
    public const int MaxValue = 100;
    public const int FinalYear = 2050;

    [SerializeField] DecisionData[] decisions = DecisionData.CreateDefaults();
    [Tooltip("Évora possível: todos os medidores com este valor ou mais.")]
    [SerializeField] int goodThreshold = 30;
    [Tooltip("Évora viva: todos os medidores com este valor ou mais.")]
    [SerializeField] int excellentThreshold = 60;

    [Header("Referências (ligadas pelo SceneBuilder)")]
    [SerializeField] TMP_Text yearText;
    [SerializeField] StatsUI statsUI;
    [SerializeField] DecisionUI decisionUI;
    [SerializeField] EndingUI endingUI;
    [SerializeField] CityView cityView;

    public int Clima { get; private set; }
    public int Cidade { get; private set; }
    public int Mobilidade { get; private set; }
    public int Year { get; private set; }
    public int DecisionIndex { get; private set; }
    public CityChange Changes { get; private set; }
    public bool IsOver { get; private set; }
    public Ending Result { get; private set; }
    public DecisionData[] Decisions => decisions;

    void Start() => StartGame();

    public void StartGame()
    {
        Clima = Cidade = Mobilidade = StartValue;
        DecisionIndex = 0;
        Changes = CityChange.None;
        IsOver = false;
        Year = decisions[0].year;

        endingUI.Hide();
        statsUI.Show(Clima, Cidade, Mobilidade, 0, 0, 0, instant: true);
        cityView.Show(Clima, Changes);
        ShowCurrentDecision();
    }

    public void Choose(int optionIndex)
    {
        if (IsOver) return;

        DecisionOption option = decisions[DecisionIndex].options[optionIndex];
        int oldClima = Clima, oldCidade = Cidade, oldMobilidade = Mobilidade;
        Clima = Clamp(Clima + option.clima);
        Cidade = Clamp(Cidade + option.cidade);
        Mobilidade = Clamp(Mobilidade + option.mobilidade);
        Changes |= option.cityChange;

        DecisionIndex++;
        Year = DecisionIndex < decisions.Length ? decisions[DecisionIndex].year : FinalYear;

        statsUI.Show(Clima, Cidade, Mobilidade, Clima - oldClima, Cidade - oldCidade, Mobilidade - oldMobilidade, instant: false);
        cityView.Show(Clima, Changes);

        if (Clima <= MinValue || Cidade <= MinValue || Mobilidade <= MinValue)
            Finish(Ending.Perdida);
        else if (DecisionIndex >= decisions.Length)
            Finish(EvaluateEnding());
        else
            ShowCurrentDecision();
    }

    Ending EvaluateEnding()
    {
        if (AllAtLeast(excellentThreshold)) return Ending.Viva;
        if (AllAtLeast(goodThreshold)) return Ending.Possivel;
        return Ending.Desigual;
    }

    bool AllAtLeast(int value) => Clima >= value && Cidade >= value && Mobilidade >= value;

    void ShowCurrentDecision()
    {
        yearText.text = Year.ToString();
        decisionUI.Show(decisions[DecisionIndex], Choose);
    }

    void Finish(Ending ending)
    {
        IsOver = true;
        Result = ending;
        yearText.text = Year.ToString();
        decisionUI.Hide();
        endingUI.Show(ending);
    }

    static int Clamp(int value) => Mathf.Clamp(value, MinValue, MaxValue);

    [ContextMenu("Repor decisões originais")]
    void ResetDecisions() => decisions = DecisionData.CreateDefaults();
}
