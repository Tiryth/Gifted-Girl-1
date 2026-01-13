using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Gerencia a visibilidade e comportamento dos botões e slider de animação
/// Mostra/esconde a UI quando objetos são soltos em drop zones
/// </summary>
public class AnimationUIManager : MonoBehaviour
{
    [Header("Elementos UI")]
    [Tooltip("GameObject pai que contém todos os botões de animação")]
    public GameObject buttonsContainer;

    [Tooltip("GameObject que contém o slider de controle")]
    public GameObject sliderContainer;

    [Tooltip("Canvas ou painel principal (opcional)")]
    public GameObject mainPanel;

    [Header("Configurações")]
    [Tooltip("Se verdadeiro, a UI começa escondida")]
    public bool startHidden = true;

    [Tooltip("Se verdadeiro, usa animação de fade in/out")]
    public bool useFadeAnimation = true;

    [Tooltip("Velocidade do fade (quanto maior, mais rápido)")]
    [Range(0.5f, 10f)]
    public float fadeSpeed = 5f;

    [Header("Botões Individuais (Opcional)")]
    [Tooltip("Lista de botões de animação individuais para controle manual")]
    public List<GameObject> animationButtons = new List<GameObject>();

    // Variáveis privadas
    private bool isVisible = false;
    private CanvasGroup canvasGroup;
    private float targetAlpha = 0f;

    private void Start()
    {
        // Configura o CanvasGroup para fade se necessário
        if (useFadeAnimation)
        {
            canvasGroup = GetOrAddCanvasGroup();
        }

        // Define estado inicial
        if (startHidden)
        {
            HideUI(true); // true = instantâneo
        }
        else
        {
            ShowUI(true);
        }
    }

    private void Update()
    {
        // Anima o fade
        if (useFadeAnimation && canvasGroup != null)
        {
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Mostra toda a UI
    /// </summary>
    /// <param name="instant">Se verdadeiro, mostra instantaneamente sem animação</param>
    public void ShowUI(bool instant = false)
    {
        isVisible = true;
        targetAlpha = 1f;

        if (instant && canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }

        // Ativa os GameObjects
        SetActiveState(true);

        Debug.Log("UI de animação mostrada");
    }

    /// <summary>
    /// Esconde toda a UI
    /// </summary>
    /// <param name="instant">Se verdadeiro, esconde instantaneamente sem animação</param>
    public void HideUI(bool instant = false)
    {
        isVisible = false;
        targetAlpha = 0f;

        if (instant && canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        // Desativa os GameObjects se não estiver usando fade
        if (!useFadeAnimation || instant)
        {
            SetActiveState(false);
        }
    }

    /// <summary>
    /// Alterna entre mostrar e esconder a UI
    /// </summary>
    public void ToggleUI()
    {
        if (isVisible)
        {
            HideUI();
        }
        else
        {
            ShowUI();
        }
    }

    /// <summary>
    /// Mostra apenas os botões (mantém slider visível)
    /// </summary>
    public void ShowButtons()
    {
        if (buttonsContainer != null)
        {
            buttonsContainer.SetActive(true);
        }

        foreach (var button in animationButtons)
        {
            if (button != null)
            {
                button.SetActive(true);
            }
        }

        Debug.Log("Botões de animação mostrados");
    }

    /// <summary>
    /// Esconde apenas os botões (mantém slider visível)
    /// </summary>
    public void HideButtons()
    {
        if (buttonsContainer != null)
        {
            buttonsContainer.SetActive(false);
        }

        foreach (var button in animationButtons)
        {
            if (button != null)
            {
                button.SetActive(false);
            }
        }

        Debug.Log("Botões de animação escondidos");
    }

    /// <summary>
    /// Mostra apenas o slider (mantém botões visíveis)
    /// </summary>
    public void ShowSlider()
    {
        if (sliderContainer != null)
        {
            sliderContainer.SetActive(true);
        }
    }

    /// <summary>
    /// Esconde apenas o slider (mantém botões visíveis)
    /// </summary>
    public void HideSlider()
    {
        if (sliderContainer != null)
        {
            sliderContainer.SetActive(false);
        }
    }

    /// <summary>
    /// Define o estado ativo de todos os elementos UI
    /// </summary>
    private void SetActiveState(bool active)
    {
        if (mainPanel != null)
        {
            mainPanel.SetActive(active);
        }

        if (buttonsContainer != null)
        {
            buttonsContainer.SetActive(active);
        }

        if (sliderContainer != null)
        {
            sliderContainer.SetActive(active);
        }

        foreach (var button in animationButtons)
        {
            if (button != null)
            {
                button.SetActive(active);
            }
        }
    }

    /// <summary>
    /// Obtém ou adiciona um CanvasGroup ao objeto
    /// </summary>
    private CanvasGroup GetOrAddCanvasGroup()
    {
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = gameObject.AddComponent<CanvasGroup>();
        }
        return cg;
    }

    /// <summary>
    /// Verifica se a UI está visível
    /// </summary>
    public bool IsVisible()
    {
        return isVisible;
    }

    /// <summary>
    /// Adiciona um botão à lista de botões gerenciados
    /// </summary>
    public void AddButton(GameObject button)
    {
        if (button != null && !animationButtons.Contains(button))
        {
            animationButtons.Add(button);
        }
    }

    /// <summary>
    /// Remove um botão da lista de botões gerenciados
    /// </summary>
    public void RemoveButton(GameObject button)
    {
        if (button != null)
        {
            animationButtons.Remove(button);
        }
    }
}
