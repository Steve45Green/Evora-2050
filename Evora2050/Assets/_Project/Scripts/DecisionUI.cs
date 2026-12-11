using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Mostra a pergunta e cria um botão por opção. Escolhe-se com o rato, com as teclas 1-3 ou com setas + Enter.
public class DecisionUI : MonoBehaviour
{
    [SerializeField] TMP_Text placeText;
    [SerializeField] TMP_Text questionText;
    [SerializeField] RectTransform buttonContainer;
    [SerializeField] Button buttonTemplate;
    [SerializeField] float inputDelay = 0.3f; // evita escolher duas vezes com um duplo clique

    readonly List<Button> buttons = new List<Button>();
    Action<int> onChoose;
    float acceptInputAt;

    public int ButtonCount => buttons.Count;

    public void Show(DecisionData decision, Action<int> onChoose)
    {
        this.onChoose = onChoose;
        gameObject.SetActive(true);
        placeText.text = decision.place.ToUpperInvariant();
        questionText.text = decision.question;

        ClearButtons();
        for (int i = 0; i < decision.options.Length; i++)
        {
            int index = i;
            Button button = Instantiate(buttonTemplate, buttonContainer);
            button.name = "Choice " + (i + 1);
            button.gameObject.SetActive(true);
            button.GetComponentInChildren<TMP_Text>().text = (i + 1) + ". " + decision.options[i].text;
            button.onClick.AddListener(() => Choose(index));

            // O rato seleciona o botão por baixo dele, para nunca haver dois botões realçados ao mesmo tempo.
            var hover = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            hover.callback.AddListener(_ => Select(button.gameObject));
            button.gameObject.AddComponent<EventTrigger>().triggers.Add(hover);
            buttons.Add(button);
        }

        acceptInputAt = Time.unscaledTime + inputDelay;
        if (buttons.Count > 0) Select(buttons[0].gameObject); // para o teclado (setas + Enter)
    }

    static void Select(GameObject target)
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
    }

    public void Hide()
    {
        ClearButtons();
        gameObject.SetActive(false);
    }

    void Update()
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            if (NumberKeyPressed(i + 1))
            {
                Choose(i);
                return;
            }
        }
    }

    void Choose(int index)
    {
        if (Time.unscaledTime < acceptInputAt) return;
        onChoose?.Invoke(index);
    }

    void ClearButtons()
    {
        foreach (Button button in buttons)
        {
            button.gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(button.gameObject);
            else DestroyImmediate(button.gameObject);
        }
        buttons.Clear();
    }

    static bool NumberKeyPressed(int number)
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return false;
        switch (number)
        {
            case 1: return keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame;
            case 2: return keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame;
            case 3: return keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame;
            default: return false;
        }
#else
        return Input.GetKeyDown(KeyCode.Alpha0 + number) || Input.GetKeyDown(KeyCode.Keypad0 + number);
#endif
    }
}
