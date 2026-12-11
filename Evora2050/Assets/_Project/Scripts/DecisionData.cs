using System;
using UnityEngine;

// O que cada escolha muda na ilustração da cidade.
[Flags]
public enum CityChange
{
    None = 0,
    Trees = 1 << 0,
    Awnings = 1 << 1,
    FewerCars = 1 << 2,
    RoofPanels = 1 << 3,
    SolarPark = 1 << 4,
    PublicPanels = 1 << 5,
    TourBuses = 1 << 6,
    LitWindows = 1 << 7,
}

[Serializable]
public class DecisionOption
{
    public string text;
    public int clima;
    public int cidade;
    public int mobilidade;
    public CityChange cityChange;

    public DecisionOption() { }

    public DecisionOption(string text, int clima, int cidade, int mobilidade, CityChange cityChange)
    {
        this.text = text;
        this.clima = clima;
        this.cidade = cidade;
        this.mobilidade = mobilidade;
        this.cityChange = cityChange;
    }
}

[Serializable]
public class DecisionData
{
    public int year;
    public string place;
    [TextArea(2, 4)] public string question;
    public DecisionOption[] options;

    public DecisionData() { }

    public DecisionData(int year, string place, string question, params DecisionOption[] options)
    {
        this.year = year;
        this.place = place;
        this.question = question;
        this.options = options;
    }

    // As três decisões do pitch. Efeitos por ordem: Clima, Cidade, Mobilidade.
    public static DecisionData[] CreateDefaults() => new[]
    {
        new DecisionData(2025, "Praça do Giraldo",
            "A praça está cheia de carros e pouca sombra. O que fazes?",
            new DecisionOption("Retirar carros e plantar árvores", 15, 10, -10, CityChange.Trees | CityChange.FewerCars),
            new DecisionOption("Manter carros e instalar toldos", 5, -5, 10, CityChange.Awnings)),

        new DecisionData(2035, "Templo Romano",
            "A cidade precisa de mais energia. Onde colocas os painéis solares?",
            new DecisionOption("Nos telhados do centro histórico", 15, -10, 0, CityChange.RoofPanels),
            new DecisionOption("Num parque solar fora da cidade", 10, 5, -5, CityChange.SolarPark),
            new DecisionOption("Apenas em edifícios públicos", 5, 5, 5, CityChange.PublicPanels)),

        new DecisionData(2045, "Capela dos Ossos",
            "O centro histórico tem mais turistas do que moradores. O que priorizas?",
            new DecisionOption("Limitar alojamento turístico e apoiar habitação", 0, 15, -5, CityChange.LitWindows),
            new DecisionOption("Promover mais turismo", 0, -10, 10, CityChange.TourBuses),
            new DecisionOption("Converter edifícios vazios em casas", 5, 10, 0, CityChange.LitWindows)),
    };
}
