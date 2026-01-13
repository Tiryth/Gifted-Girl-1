using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

/// <summary>
/// Define uma área onde objetos DraggableObject podem ser soltos
/// Ao soltar um objeto, pode ativar animações e mostrar UI
/// </summary>
[RequireComponent(typeof(Collider))]
public class DropZone : MonoBehaviour
{
    [System.Serializable]
    public class ObjectAnimationMapping
    {
        [Tooltip("ID do objeto que ativa esta animação")]
        public string objectID;

        [Tooltip("Índice da animação a ser ativada (no AnimationSliderController)")]
        public int animationIndex = 0;

        [Tooltip("Se verdadeiro, mostra os botões de controle ao soltar este objeto")]
        public bool showUIButtons = true;
    }

    [Header("Configurações da Drop Zone")]
    [Tooltip("Se verdadeiro, aceita qualquer objeto. Se falso, só aceita IDs específicos")]
    public bool acceptAllObjects = false;

    [Tooltip("Lista de objetos aceitos e suas animações correspondentes")]
    public List<ObjectAnimationMapping> acceptedObjects = new List<ObjectAnimationMapping>();

    [Header("Referências")]
    [Tooltip("AnimationSliderController que será controlado")]
    public AnimationSliderController animationController;

    [Tooltip("AnimationUIManager que controla a exibição dos botões")]
    public AnimationUIManager uiManager;

    [Header("Visual")]
    [Tooltip("Material quando um objeto válido está sobre a zona")]
    public Material highlightMaterial;

    [Tooltip("Mostrar indicador visual quando objeto entra na zona")]
    public bool showVisualFeedback = true;

    [Header("Eventos")]
    [Tooltip("Evento chamado quando um objeto é solto com sucesso")]
    public UnityEvent<string> onObjectDropped;

    // Variáveis privadas
    private Material originalMaterial;
    private Renderer zoneRenderer;
    private bool hasObjectInside = false;

    private void Start()
    {
        // Configura o collider como trigger
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // Obtém o renderer para feedback visual
        zoneRenderer = GetComponent<Renderer>();
        if (zoneRenderer != null)
        {
            originalMaterial = zoneRenderer.material;
        }

        // Valida referências
        if (animationController == null)
        {
            Debug.LogWarning($"DropZone '{name}': AnimationSliderController não configurado!");
        }
    }

    /// <summary>
    /// Verifica se pode aceitar um objeto específico
    /// </summary>
    public bool CanAcceptObject(DraggableObject obj)
    {
        if (acceptAllObjects) return true;

        string objID = obj.GetObjectID();
        foreach (var mapping in acceptedObjects)
        {
            if (mapping.objectID == objID)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Chamado quando um objeto draggable entra na zona
    /// </summary>
    public void OnObjectEnter(DraggableObject obj)
    {
        hasObjectInside = true;

        if (showVisualFeedback && highlightMaterial != null && zoneRenderer != null)
        {
            zoneRenderer.material = highlightMaterial;
        }
    }

    /// <summary>
    /// Chamado quando um objeto draggable sai da zona
    /// </summary>
    public void OnObjectExit(DraggableObject obj)
    {
        hasObjectInside = false;

        if (showVisualFeedback && originalMaterial != null && zoneRenderer != null)
        {
            zoneRenderer.material = originalMaterial;
        }
    }

    /// <summary>
    /// Chamado quando um objeto é solto na zona
    /// </summary>
    public void OnObjectDropped(DraggableObject obj)
    {
        string objID = obj.GetObjectID();

        // Restaura visual
        if (originalMaterial != null && zoneRenderer != null)
        {
            zoneRenderer.material = originalMaterial;
        }

        // Encontra o mapeamento para este objeto
        ObjectAnimationMapping mapping = FindMappingForObject(objID);

        if (mapping != null)
        {
            // Ativa a animação correspondente
            if (animationController != null)
            {
                animationController.ChangeAnimation(mapping.animationIndex);
                Debug.Log($"Ativando animação {mapping.animationIndex} para objeto {objID}");
            }

            // Mostra/esconde UI conforme configurado
            if (uiManager != null)
            {
                if (mapping.showUIButtons)
                {
                    uiManager.ShowUI();
                }
                else
                {
                    uiManager.HideUI();
                }
            }

            // Chama evento
            onObjectDropped?.Invoke(objID);
        }
        else
        {
            Debug.LogWarning($"Nenhum mapeamento encontrado para objeto: {objID}");
        }

        hasObjectInside = false;
    }

    /// <summary>
    /// Encontra o mapeamento de animação para um objeto específico
    /// </summary>
    private ObjectAnimationMapping FindMappingForObject(string objectID)
    {
        foreach (var mapping in acceptedObjects)
        {
            if (mapping.objectID == objectID)
            {
                return mapping;
            }
        }
        return null;
    }

    /// <summary>
    /// Adiciona um novo mapeamento de objeto/animação programaticamente
    /// </summary>
    public void AddObjectMapping(string objectID, int animationIndex, bool showUI = true)
    {
        ObjectAnimationMapping newMapping = new ObjectAnimationMapping
        {
            objectID = objectID,
            animationIndex = animationIndex,
            showUIButtons = showUI
        };
        acceptedObjects.Add(newMapping);
    }

    /// <summary>
    /// Remove um mapeamento de objeto
    /// </summary>
    public void RemoveObjectMapping(string objectID)
    {
        acceptedObjects.RemoveAll(m => m.objectID == objectID);
    }

    // Desenha a área da drop zone no editor
    private void OnDrawGizmos()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            Gizmos.matrix = transform.localToWorldMatrix;

            if (col is BoxCollider boxCol)
            {
                Gizmos.DrawCube(boxCol.center, boxCol.size);
            }
            else if (col is SphereCollider sphereCol)
            {
                Gizmos.DrawSphere(sphereCol.center, sphereCol.radius);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Gizmos.color = Color.green;
            Gizmos.matrix = transform.localToWorldMatrix;

            if (col is BoxCollider boxCol)
            {
                Gizmos.DrawWireCube(boxCol.center, boxCol.size);
            }
            else if (col is SphereCollider sphereCol)
            {
                Gizmos.DrawWireSphere(sphereCol.center, sphereCol.radius);
            }
        }
    }
}
