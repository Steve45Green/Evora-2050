using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Painel final: título, frase curta e botão "Jogar outra vez".
public class EndingUI : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] Button replayButton;

    [Header("Textos dos finais")]
    [SerializeField] string vivaTitle = "Évora viva";
    [SerializeField, TextArea] string vivaText = "Évora chegou a 2050 com sombra nas ruas, casas habitadas e uma cidade mais fresca.";
    [SerializeField] string possivelTitle = "Évora possível";
    [SerializeField, TextArea] string possivelText = "A cidade mudou, mas ainda há bairros à espera de ajuda.";
    [SerializeField] string desigualTitle = "Évora desigual";
    [SerializeField, TextArea] string desigualText = "Évora é mais eficiente, mas o progresso não chegou a todos.";
    [SerializeField] string perdidaTitle = "Évora perdida";
    [SerializeField, TextArea] string perdidaText = "A cidade chegou ao fim do percurso, mas perdeu uma parte essencial de si.";

    [Header("Cor do título")]
    [SerializeField] Color vivaColor = new Color(0.56f, 0.86f, 0.56f);
    [SerializeField] Color possivelColor = new Color(0.95f, 0.78f, 0.36f);
    [SerializeField] Color desigualColor = new Color(0.98f, 0.60f, 0.36f);
    [SerializeField] Color perdidaColor = new Color(0.95f, 0.43f, 0.39f);

    void Awake() => replayButton.onClick.AddListener(game.StartGame);

    public void Show(Ending ending)
    {
        (string title, string text, Color color) = ending switch
        {
            Ending.Viva => (vivaTitle, vivaText, vivaColor),
            Ending.Possivel => (possivelTitle, possivelText, possivelColor),
            Ending.Desigual => (desigualTitle, desigualText, desigualColor),
            _ => (perdidaTitle, perdidaText, perdidaColor),
        };
        titleText.text = title;
        titleText.color = color;
        bodyText.text = text;
        gameObject.SetActive(true);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(replayButton.gameObject);
    }

    public void Hide() => gameObject.SetActive(false);
}
