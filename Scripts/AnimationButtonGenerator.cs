using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Gera automaticamente botões para cada animação configurada no AnimationSliderController
/// Use este script para criar botões rapidamente sem fazer manualmente
/// </summary>
public class AnimationButtonGenerator : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("AnimationSliderController que contém as animações")]
    public AnimationSliderController animationController;

    [Tooltip("Container onde os botões serão criados (ex: um Panel vertical)")]
    public Transform buttonsParent;

    [Header("Prefab do Botão")]
    [Tooltip("Prefab de botão UI a ser usado (deixe vazio para criar padrão)")]
    public GameObject buttonPrefab;

    [Header("Configurações de Layout")]
    [Tooltip("Espaçamento entre botões")]
    public float buttonSpacing = 10f;

    [Tooltip("Altura de cada botão")]
    public float buttonHeight = 40f;

    [Tooltip("Largura de cada botão (0 = preenche o container)")]
    public float buttonWidth = 0f;

    [Header("Visual")]
    [Tooltip("Tamanho da fonte do texto")]
    public int fontSize = 16;

    [Tooltip("Cor do texto")]
    public Color textColor = Color.white;

    [Tooltip("Gerar botões automaticamente ao iniciar")]
    public bool generateOnStart = false;

    // Lista de botões criados
    private List<GameObject> createdButtons = new List<GameObject>();

    private void Start()
    {
        if (generateOnStart)
        {
            GenerateButtons();
        }
    }

    /// <summary>
    /// Gera botões para todas as animações
    /// </summary>
    public void GenerateButtons()
    {
        if (animationController == null)
        {
            Debug.LogError("AnimationButtonGenerator: AnimationSliderController não configurado!");
            return;
        }

        if (buttonsParent == null)
        {
            Debug.LogError("AnimationButtonGenerator: Buttons Parent não configurado!");
            return;
        }

        // Remove botões antigos se existirem
        ClearButtons();

        // Cria um botão para cada animação
        for (int i = 0; i < animationController.animations.Count; i++)
        {
            CreateButton(i);
        }

        Debug.Log($"Gerados {animationController.animations.Count} botões de animação");
    }

    /// <summary>
    /// Cria um botão individual para uma animação
    /// </summary>
    private void CreateButton(int animationIndex)
    {
        GameObject buttonObj;

        if (buttonPrefab != null)
        {
            // Usa o prefab fornecido
            buttonObj = Instantiate(buttonPrefab, buttonsParent);
        }
        else
        {
            // Cria botão padrão
            buttonObj = CreateDefaultButton();
        }

        // Configura o nome
        var animInfo = animationController.animations[animationIndex];
        string displayName = string.IsNullOrEmpty(animInfo.displayName)
            ? animInfo.animationName
            : animInfo.displayName;

        buttonObj.name = $"Btn_{animInfo.animationName}";

        // Configura o texto
        Text buttonText = buttonObj.GetComponentInChildren<Text>();
        if (buttonText != null)
        {
            buttonText.text = displayName;
            buttonText.fontSize = fontSize;
            buttonText.color = textColor;
        }

        // Adiciona o script AnimationButton
        AnimationButton animButton = buttonObj.GetComponent<AnimationButton>();
        if (animButton == null)
        {
            animButton = buttonObj.AddComponent<AnimationButton>();
        }

        // Configura o AnimationButton
        animButton.animationController = animationController;
        animButton.animationIndex = animationIndex;
        animButton.buttonText = buttonText;
        animButton.useAnimationNameAsText = false; // Já configuramos o texto

        createdButtons.Add(buttonObj);
    }

    /// <summary>
    /// Cria um botão UI padrão
    /// </summary>
    private GameObject CreateDefaultButton()
    {
        // Cria o GameObject do botão
        GameObject buttonObj = new GameObject("Button", typeof(RectTransform));
        buttonObj.transform.SetParent(buttonsParent, false);

        // Adiciona componente Image
        Image image = buttonObj.AddComponent<Image>();
        image.color = new Color(0.2f, 0.2f, 0.2f, 1f);

        // Adiciona componente Button
        Button button = buttonObj.AddComponent<Button>();

        // Configura o RectTransform
        RectTransform rectTransform = buttonObj.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(buttonWidth > 0 ? buttonWidth : 200f, buttonHeight);

        // Cria o GameObject do texto
        GameObject textObj = new GameObject("Text", typeof(RectTransform));
        textObj.transform.SetParent(buttonObj.transform, false);

        // Adiciona componente Text
        Text text = textObj.AddComponent<Text>();
        text.text = "Button";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = textColor;
        text.alignment = TextAnchor.MiddleCenter;

        // Configura o RectTransform do texto para preencher o botão
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return buttonObj;
    }

    /// <summary>
    /// Remove todos os botões criados
    /// </summary>
    public void ClearButtons()
    {
        foreach (var button in createdButtons)
        {
            if (button != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(button);
                }
                else
                {
                    DestroyImmediate(button);
                }
            }
        }

        createdButtons.Clear();
        Debug.Log("Botões removidos");
    }

    /// <summary>
    /// Regenera todos os botões
    /// </summary>
    public void RegenerateButtons()
    {
        ClearButtons();
        GenerateButtons();
    }

    /// <summary>
    /// Retorna a lista de botões criados
    /// </summary>
    public List<GameObject> GetCreatedButtons()
    {
        return new List<GameObject>(createdButtons);
    }
}
