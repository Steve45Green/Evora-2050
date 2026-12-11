using TMPro;
using UnityEngine;

// Barras e valores dos três medidores (índice 0 = Clima, 1 = Cidade, 2 = Mobilidade).
public class StatsUI : MonoBehaviour
{
    [SerializeField] RectTransform[] fills = new RectTransform[3];
    [SerializeField] TMP_Text[] values = new TMP_Text[3];
    [SerializeField] TMP_Text[] changeTexts = new TMP_Text[3];
    [SerializeField] float fillSpeed = 60f;
    [SerializeField] float changeSeconds = 2f;
    [SerializeField] int dangerBelow = 30;
    [SerializeField] Color normalColor = new Color(0.14f, 0.19f, 0.23f);
    [SerializeField] Color upColor = new Color(0.16f, 0.55f, 0.27f);
    [SerializeField] Color downColor = new Color(0.80f, 0.23f, 0.18f);

    readonly float[] shown = new float[3];
    readonly int[] target = new int[3];
    float changeTimer;

    public void Show(int clima, int cidade, int mobilidade, int dClima, int dCidade, int dMobilidade, bool instant)
    {
        Set(0, clima, dClima);
        Set(1, cidade, dCidade);
        Set(2, mobilidade, dMobilidade);
        changeTimer = instant ? 0f : changeSeconds;

        bool snap = instant || !Application.isPlaying;
        for (int i = 0; i < 3; i++)
        {
            if (snap) shown[i] = target[i];
            ApplyFill(i);
            changeTexts[i].alpha = instant ? 0f : 1f;
        }
    }

    void Set(int i, int value, int change)
    {
        target[i] = value;
        values[i].text = value.ToString();
        values[i].color = value < dangerBelow ? downColor : normalColor;
        changeTexts[i].text = change > 0 ? "+" + change : change < 0 ? change.ToString() : "";
        changeTexts[i].color = change > 0 ? upColor : downColor;
    }

    void Update()
    {
        for (int i = 0; i < 3; i++)
        {
            shown[i] = Mathf.MoveTowards(shown[i], target[i], fillSpeed * Time.deltaTime);
            ApplyFill(i);
        }

        if (changeTimer > 0f)
        {
            changeTimer -= Time.deltaTime;
            float alpha = Mathf.Clamp01(changeTimer / 0.5f); // desvanece no último meio segundo
            foreach (TMP_Text text in changeTexts) text.alpha = alpha;
        }
    }

    void ApplyFill(int i) => fills[i].anchorMax = new Vector2(shown[i] / 100f, 1f);
}
