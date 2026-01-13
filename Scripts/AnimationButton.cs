using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Script auxiliar para botões que trocam animações no AnimationSliderController
/// Anexe este script a um botão UI para facilitar a configuração
/// </summary>
[RequireComponent(typeof(Button))]
public class AnimationButton : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("O AnimationSliderController que este botão vai controlar")]
    public AnimationSliderController animationController;

    [Header("Configuração")]
    [Tooltip("Índice da animação que será ativada ao clicar (começa em 0)")]
    public int animationIndex = 0;

    [Header("Visual (Opcional)")]
    [Tooltip("Texto do botão (será atualizado automaticamente se configurado)")]
    public Text buttonText;

    [Tooltip("Usar o displayName da animação como texto do botão")]
    public bool useAnimationNameAsText = true;

    private Button button;

    private void Start()
    {
        // Obtém o componente Button
        button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError("AnimationButton requer um componente Button!");
            return;
        }

        if (animationController == null)
        {
            Debug.LogError("AnimationButton: AnimationSliderController não está configurado!");
            return;
        }

        // Adiciona o listener ao botão
        button.onClick.AddListener(OnButtonClick);

        // Atualiza o texto do botão se configurado
        if (useAnimationNameAsText && buttonText != null)
        {
            UpdateButtonText();
        }
    }

    /// <summary>
    /// Atualiza o texto do botão com o nome da animação
    /// </summary>
    private void UpdateButtonText()
    {
        if (animationController != null &&
            animationIndex >= 0 &&
            animationIndex < animationController.animations.Count)
        {
            var animInfo = animationController.animations[animationIndex];
            string displayName = string.IsNullOrEmpty(animInfo.displayName)
                ? animInfo.animationName
                : animInfo.displayName;

            buttonText.text = displayName;
        }
    }

    /// <summary>
    /// Chamado quando o botão é clicado
    /// </summary>
    private void OnButtonClick()
    {
        if (animationController != null)
        {
            animationController.ChangeAnimation(animationIndex);
        }
    }

    private void OnDestroy()
    {
        // Remove o listener quando destruído
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClick);
        }
    }
}
