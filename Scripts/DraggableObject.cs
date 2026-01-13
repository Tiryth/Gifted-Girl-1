using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Permite arrastar objetos 3D com o mouse usando Raycast
/// O objeto deve ter um Collider para ser detectado
/// </summary>
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class DraggableObject : MonoBehaviour
{
    [Header("Configurações de Arrasto")]
    [Tooltip("Suavidade do movimento (quanto maior, mais suave)")]
    [Range(1f, 30f)]
    public float smoothSpeed = 15f;

    [Tooltip("Se verdadeiro, o objeto volta para posição inicial ao soltar fora de uma drop zone")]
    public bool returnToStartIfNotDropped = true;

    [Tooltip("Plano de arrasto: XY (vertical), XZ (horizontal/chão)")]
    public DragPlane dragPlane = DragPlane.XY;

    [Header("Visual")]
    [Tooltip("Escala do objeto ao arrastar (1 = normal)")]
    public float dragScale = 1.1f;

    [Tooltip("Material ao arrastar (opcional)")]
    public Material dragMaterial;

    [Header("Efeito de Vibração (ao entrar na Drop Zone)")]
    [Tooltip("Ativa o efeito de vibração ao entrar em uma drop zone válida")]
    public bool enableShakeEffect = true;

    [Tooltip("Intensidade da rotação (graus)")]
    [Range(1f, 30f)]
    public float shakeRotationIntensity = 10f;

    [Tooltip("Intensidade do movimento (unidades)")]
    [Range(0f, 0.5f)]
    public float shakePositionIntensity = 0.05f;

    [Tooltip("Velocidade da vibração")]
    [Range(5f, 30f)]
    public float shakeSpeed = 15f;

    [Header("Informações")]
    [Tooltip("ID único deste objeto (usado pelas drop zones)")]
    public string objectID = "DraggableObject";

    public enum DragPlane { XY, XZ }

    // Variáveis privadas
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 originalScale;
    private bool isDragging = false;
    private Camera mainCamera;
    private Vector3 dragOffset;
    private float dragDepth;
    private Material originalMaterial;
    private Renderer objectRenderer;
    private DropZone currentDropZone;

    // Referência estática para o objeto sendo arrastado (evita arrastar múltiplos)
    private static DraggableObject currentlyDragging = null;

    // Variáveis do efeito de vibração
    private bool isOverValidDropZone = false;
    private float shakeTimer = 0f;
    private Quaternion dragRotation;

    private void Start()
    {
        // Busca câmera de várias formas
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }

        objectRenderer = GetComponent<Renderer>();

        // Configura Rigidbody para não afetar física (necessário para triggers)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        // Salva estado inicial
        startPosition = transform.position;
        startRotation = transform.rotation;
        originalScale = transform.localScale;

        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
        }

        if (mainCamera == null)
        {
            Debug.LogError($"DraggableObject ({gameObject.name}): Nenhuma câmera encontrada na cena!");
        }
    }

    private void Update()
    {
        if (mainCamera == null) return;

        // Verifica se o mouse existe
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        // Detecta clique do mouse (novo Input System)
        if (mouse.leftButton.wasPressedThisFrame)
        {
            TryStartDrag();
        }

        // Arrasta o objeto
        if (isDragging && mouse.leftButton.isPressed)
        {
            PerformDrag();

            // Aplica efeito de vibração se estiver sobre drop zone válida
            if (enableShakeEffect && isOverValidDropZone)
            {
                ApplyShakeEffect();
            }
        }

        // Solta o objeto
        if (isDragging && mouse.leftButton.wasReleasedThisFrame)
        {
            EndDrag();
        }
    }

    /// <summary>
    /// Aplica o efeito de vibração/rotação
    /// </summary>
    private void ApplyShakeEffect()
    {
        shakeTimer += Time.deltaTime * shakeSpeed;

        // Rotação oscilante (vai e volta)
        float rotationOffset = Mathf.Sin(shakeTimer) * shakeRotationIntensity;
        transform.rotation = dragRotation * Quaternion.Euler(0f, 0f, rotationOffset);

        // Vibração na posição (opcional, mais sutil)
        if (shakePositionIntensity > 0f)
        {
            float posOffsetX = Mathf.Sin(shakeTimer * 1.3f) * shakePositionIntensity;
            float posOffsetY = Mathf.Cos(shakeTimer * 1.7f) * shakePositionIntensity;
            transform.position += new Vector3(posOffsetX, posOffsetY, 0f) * Time.deltaTime;
        }
    }

    /// <summary>
    /// Tenta iniciar o arrasto se o mouse estiver sobre este objeto
    /// </summary>
    private void TryStartDrag()
    {
        // Se já tem algo sendo arrastado, ignora
        if (currentlyDragging != null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 1000f))
        {
            // Verifica se clicou neste objeto
            if (hit.collider.gameObject == gameObject)
            {
                StartDrag(hit.point);
            }
        }
    }

    /// <summary>
    /// Inicia o arrasto do objeto
    /// </summary>
    private void StartDrag(Vector3 hitPoint)
    {
        isDragging = true;
        currentlyDragging = this;
        isOverValidDropZone = false;
        shakeTimer = 0f;

        // Calcula a profundidade do objeto em relação à câmera
        dragDepth = mainCamera.WorldToScreenPoint(transform.position).z;

        // Calcula offset entre o ponto clicado e o centro do objeto
        Vector3 mouseWorldPos = GetMouseWorldPosition();
        dragOffset = transform.position - mouseWorldPos;

        // Salva a rotação para o efeito de shake
        dragRotation = transform.rotation;

        // Efeitos visuais
        if (dragScale != 1f)
        {
            transform.localScale = originalScale * dragScale;
        }

        if (dragMaterial != null && objectRenderer != null)
        {
            objectRenderer.material = dragMaterial;
        }

        Debug.Log($"Iniciou arrasto: {objectID}");
    }

    /// <summary>
    /// Executa o arrasto do objeto
    /// </summary>
    private void PerformDrag()
    {
        Vector3 targetPosition = GetMouseWorldPosition() + dragOffset;

        // Mantém a posição no plano correto
        if (dragPlane == DragPlane.XZ)
        {
            targetPosition.y = transform.position.y;
        }

        // Move suavemente
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Finaliza o arrasto do objeto
    /// </summary>
    private void EndDrag()
    {
        isDragging = false;
        currentlyDragging = null;
        isOverValidDropZone = false;

        // Restaura visual
        transform.localScale = originalScale;
        transform.rotation = dragRotation; // Restaura rotação original

        if (originalMaterial != null && objectRenderer != null)
        {
            objectRenderer.material = originalMaterial;
        }

        // Verifica drop zone
        if (currentDropZone != null)
        {
            currentDropZone.OnObjectDropped(this);
            Debug.Log($"Objeto {objectID} solto na drop zone: {currentDropZone.name}");
        }
        else if (returnToStartIfNotDropped)
        {
            ReturnToStart();
            Debug.Log($"Objeto {objectID} retornou à posição inicial");
        }
    }

    /// <summary>
    /// Obtém a posição do mouse no mundo 3D
    /// </summary>
    private Vector3 GetMouseWorldPosition()
    {
        Vector2 mousePos2D = Mouse.current.position.ReadValue();
        Vector3 mouseScreen = new Vector3(mousePos2D.x, mousePos2D.y, dragDepth);
        return mainCamera.ScreenToWorldPoint(mouseScreen);
    }

    /// <summary>
    /// Retorna o objeto para sua posição inicial
    /// </summary>
    public void ReturnToStart()
    {
        transform.position = startPosition;
        transform.rotation = startRotation;
        transform.localScale = originalScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDragging) return;

        DropZone dropZone = other.GetComponent<DropZone>();
        if (dropZone != null && dropZone.CanAcceptObject(this))
        {
            currentDropZone = dropZone;
            isOverValidDropZone = true;
            shakeTimer = 0f;
            dropZone.OnObjectEnter(this);
            Debug.Log($"Entrou na drop zone: {dropZone.name}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        DropZone dropZone = other.GetComponent<DropZone>();
        if (dropZone != null && dropZone == currentDropZone)
        {
            dropZone.OnObjectExit(this);
            currentDropZone = null;
            isOverValidDropZone = false;

            // Restaura rotação ao sair da drop zone
            transform.rotation = dragRotation;

            Debug.Log($"Saiu da drop zone: {dropZone.name}");
        }
    }

    /// <summary>
    /// Define a posição inicial do objeto
    /// </summary>
    public void SetStartPosition(Vector3 position)
    {
        startPosition = position;
        transform.position = position;
    }

    /// <summary>
    /// Retorna o ID deste objeto
    /// </summary>
    public string GetObjectID()
    {
        return objectID;
    }

    /// <summary>
    /// Retorna se está sendo arrastado
    /// </summary>
    public bool IsDragging()
    {
        return isDragging;
    }
}
