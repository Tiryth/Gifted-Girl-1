using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Controla animações através de um slider UI, permitindo avançar e retroceder manualmente
/// Suporta múltiplas animações que podem ser trocadas via botões
/// </summary>
public class AnimationSliderController : MonoBehaviour
{
    [System.Serializable]
    public class AnimationInfo
    {
        [Tooltip("Nome da animação conforme aparece no Animator")]
        public string animationName;

        [Tooltip("Nome para exibir no botão (opcional)")]
        public string displayName;
    }

    [Header("Referências")]
    [Tooltip("Animator que contém as animações a serem controladas")]
    public Animator animator;

    [Tooltip("Slider UI que controlará a animação")]
    public Slider animationSlider;

    [Header("Animações Disponíveis")]
    [Tooltip("Lista de animações que podem ser controladas")]
    public List<AnimationInfo> animations = new List<AnimationInfo>();

    [Header("Configurações")]
    [Tooltip("Layer do Animator onde estão as animações (geralmente 0)")]
    public int animatorLayer = 0;

    [Tooltip("Se verdadeiro, a animação será pausada automaticamente ao iniciar")]
    public bool pauseOnStart = true;

    [Tooltip("Índice da animação inicial (começa em 0)")]
    public int startAnimationIndex = 0;

    [Header("Oscilação Automática")]
    [Tooltip("Ativa a oscilação automática (animação vai e volta)")]
    public bool enableOscillation = true;

    [Tooltip("Amplitude da oscilação (0.1 = 10% da animação)")]
    [Range(0.01f, 0.5f)]
    public float oscillationAmplitude = 0.1f;

    [Tooltip("Velocidade da oscilação")]
    [Range(0.1f, 5f)]
    public float oscillationSpeed = 1f;

    [Tooltip("Tempo que a oscilação pausa após mover o slider (segundos)")]
    [Range(0.5f, 10f)]
    public float pauseAfterSlider = 2f;

    // Variáveis privadas
    private string currentAnimationName;
    private int currentAnimationIndex;

    // Variáveis da oscilação
    private float oscillationTimer = 0f;
    private float baseSliderValue = 0f;
    private float pauseTimer = 0f;
    private bool isOscillationPaused = false;

    private void Start()
    {
        // Verifica se as referências estão configuradas
        if (animator == null)
        {
            Debug.LogError("Animator não está configurado no AnimationSliderController!");
            return;
        }

        if (animationSlider == null)
        {
            Debug.LogError("Slider não está configurado no AnimationSliderController!");
            return;
        }

        if (animations.Count == 0)
        {
            Debug.LogWarning("Nenhuma animação foi adicionada à lista de AnimationSliderController!");
            return;
        }

        // Configura o slider para valores de 0 a 1 (normalizado)
        animationSlider.minValue = 0f;
        animationSlider.maxValue = 1f;
        animationSlider.value = 0f;

        // Adiciona listener para quando o valor do slider mudar
        animationSlider.onValueChanged.AddListener(OnSliderValueChanged);

        // Pausa a animação se configurado
        if (pauseOnStart)
        {
            animator.speed = 0f;
        }

        // Define a animação inicial
        if (startAnimationIndex >= 0 && startAnimationIndex < animations.Count)
        {
            ChangeAnimation(startAnimationIndex);
        }
        else
        {
            ChangeAnimation(0);
        }
    }

    private void Update()
    {
        if (!enableOscillation || string.IsNullOrEmpty(currentAnimationName)) return;

        // Verifica se a oscilação está pausada
        if (isOscillationPaused)
        {
            pauseTimer -= Time.deltaTime;
            if (pauseTimer <= 0f)
            {
                isOscillationPaused = false;
                baseSliderValue = animationSlider.value;
                oscillationTimer = 0f;
            }
            return;
        }

        // Calcula a oscilação
        oscillationTimer += Time.deltaTime * oscillationSpeed;
        float oscillationOffset = Mathf.Sin(oscillationTimer) * oscillationAmplitude;

        // Calcula o valor final da animação (base + oscilação)
        float animationValue = baseSliderValue + oscillationOffset;

        // Limita entre 0 e 1
        animationValue = Mathf.Clamp01(animationValue);

        // Aplica na animação (sem mover o slider visual)
        animator.Play(currentAnimationName, animatorLayer, animationValue);
        animator.speed = 0f;
    }

    /// <summary>
    /// Chamado quando o valor do slider muda
    /// </summary>
    /// <param name="value">Valor normalizado do slider (0 a 1)</param>
    private void OnSliderValueChanged(float value)
    {
        if (string.IsNullOrEmpty(currentAnimationName)) return;

        // Pausa a oscilação temporariamente
        if (enableOscillation)
        {
            isOscillationPaused = true;
            pauseTimer = pauseAfterSlider;
            baseSliderValue = value;
        }

        // Para a animação para permitir controle manual
        animator.speed = 0f;

        // Define o tempo normalizado da animação
        // 0 = início da animação, 1 = final da animação
        animator.Play(currentAnimationName, animatorLayer, value);
    }

    /// <summary>
    /// Troca para uma animação específica pelo índice na lista
    /// </summary>
    /// <param name="index">Índice da animação na lista (começa em 0)</param>
    public void ChangeAnimation(int index)
    {
        if (index < 0 || index >= animations.Count)
        {
            Debug.LogError($"Índice de animação inválido: {index}. Existem apenas {animations.Count} animações.");
            return;
        }

        currentAnimationIndex = index;
        currentAnimationName = animations[index].animationName;

        // Reseta o slider para o início
        animationSlider.value = 0f;

        // Reseta a oscilação
        baseSliderValue = 0f;
        oscillationTimer = 0f;
        isOscillationPaused = false;

        // Inicia a nova animação
        animator.Play(currentAnimationName, animatorLayer, 0f);

        // Pausa se configurado
        if (pauseOnStart)
        {
            animator.speed = 0f;
        }

        Debug.Log($"Animação mudada para: {currentAnimationName}");
    }

    /// <summary>
    /// Troca para uma animação específica pelo nome
    /// </summary>
    /// <param name="animationName">Nome da animação</param>
    public void ChangeAnimationByName(string animationName)
    {
        for (int i = 0; i < animations.Count; i++)
        {
            if (animations[i].animationName == animationName)
            {
                ChangeAnimation(i);
                return;
            }
        }

        Debug.LogError($"Animação '{animationName}' não encontrada na lista!");
    }

    /// <summary>
    /// Retorna o nome da animação atual
    /// </summary>
    public string GetCurrentAnimationName()
    {
        return currentAnimationName;
    }

    /// <summary>
    /// Retorna o índice da animação atual
    /// </summary>
    public int GetCurrentAnimationIndex()
    {
        return currentAnimationIndex;
    }

    /// <summary>
    /// Método público para tocar a animação normalmente (útil para botões)
    /// </summary>
    public void PlayAnimation()
    {
        animator.speed = 1f;
    }

    /// <summary>
    /// Método público para pausar a animação (útil para botões)
    /// </summary>
    public void PauseAnimation()
    {
        animator.speed = 0f;
    }

    /// <summary>
    /// Método público para resetar a animação atual para o início
    /// </summary>
    public void ResetAnimation()
    {
        if (string.IsNullOrEmpty(currentAnimationName)) return;

        animationSlider.value = 0f;
        animator.Play(currentAnimationName, animatorLayer, 0f);
        animator.speed = 0f;
    }

    private void OnDestroy()
    {
        // Remove o listener quando o objeto for destruído
        if (animationSlider != null)
        {
            animationSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}
