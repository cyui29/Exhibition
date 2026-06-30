using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Detects interactable artwork targets from the player's view ray, shows focus guidance UI, and forwards artwork data to the appreciation controller.
/// </summary>
public class UE_InteractionController : MonoBehaviour
{
    /// <summary>
    /// Stores one scene interaction target and the artwork payload that should open when the player clicks it.
    /// </summary>
    [Serializable]
    private class InteractionTargetDefinition
    {
        public string TargetId = string.Empty;
        public Collider TargetCollider = null;
        public string PromptMessage = "Click to inspect";
        public UE_ArtworkExperienceController.ArtworkData ArtworkData = new UE_ArtworkExperienceController.ArtworkData();
    }

    [Header("Raycast Detection")]
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _interactionDistance = 4f;
    [SerializeField] private LayerMask _interactionLayerMask = Physics.DefaultRaycastLayers;

    [Header("Prompt UI")]
    [SerializeField] private GameObject _focusPromptRoot;
    [SerializeField] private Text _focusPromptText;
    [SerializeField] private string _defaultPromptMessage = "Click to inspect";

    [Header("Controller References")]
    [SerializeField] private UE_ArtworkExperienceController _artworkExperienceController;
    [SerializeField] private UE_PlayerController _playerController;
    [SerializeField] private UE_ExhibitionFlowController _exhibitionFlowController;

    [Header("Interaction Targets")]
    [SerializeField] private InteractionTargetDefinition[] _interactionTargets = Array.Empty<InteractionTargetDefinition>();

    [Header("Optional Input")]
    [SerializeField] private bool _closeArtworkOnEscape = true;

    private InteractionTargetDefinition _detectedTarget;
    private InteractionTargetDefinition _focusedTarget;

    /// <summary>
    /// Hides the focus prompt before the first detection pass so the prototype starts in a neutral state.
    /// </summary>
    private void Awake()
    {
        SetPromptVisible(false);
    }

    /// <summary>
    /// Resolves the player camera automatically when the inspector reference is left empty.
    /// </summary>
    private void Start()
    {
        if (_cameraTransform == null && Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        }
    }

    /// <summary>
    /// Polls view-based interaction every frame with Unity's Old Input API and forwards valid click requests to the artwork controller.
    /// </summary>
    private void Update()
    {
        if (DetectTarget())
        {
            FocusTarget();
            HandleInteractionInput();
            return;
        }

        ClearFocus();
        HandleCloseArtworkInput();
    }

    /// <summary>
    /// Casts a ray from the center of the assigned camera and caches the matching interaction target for later focus and click handling.
    /// </summary>
    public bool DetectTarget()
    {
        _detectedTarget = null;

        if (_cameraTransform == null)
        {
            return false;
        }

        Ray interactionRay = new Ray(_cameraTransform.position, _cameraTransform.forward);
        if (!Physics.Raycast(interactionRay, out RaycastHit hitInfo, _interactionDistance, _interactionLayerMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        _detectedTarget = FindTargetDefinition(hitInfo.collider);
        if (_detectedTarget == null)
        {
            return false;
        }

        if (!HasValidArtworkData(_detectedTarget.ArtworkData))
        {
            _detectedTarget = null;
            return false;
        }

        return true;
    }

    /// <summary>
    /// Applies prompt UI state for the last detected target so the player can see that the object is interactable.
    /// </summary>
    public void FocusTarget()
    {
        if (_detectedTarget == null)
        {
            ClearFocus();
            return;
        }

        _focusedTarget = _detectedTarget;
        string promptMessage = string.IsNullOrWhiteSpace(_focusedTarget.PromptMessage) ? _defaultPromptMessage : _focusedTarget.PromptMessage;
        SetPromptMessage(promptMessage);
        SetPromptVisible(true);
    }

    /// <summary>
    /// Clears the active focus state and hides the prompt UI when no valid target is under the player's view.
    /// </summary>
    public void ClearFocus()
    {
        _detectedTarget = null;
        _focusedTarget = null;
        SetPromptVisible(false);
    }

    /// <summary>
    /// Opens the focused artwork payload on left mouse click while also requesting player movement lock for a stable appreciation state.
    /// </summary>
    private void HandleInteractionInput()
    {
        HandleCloseArtworkInput();

        if (_focusedTarget == null || !Input.GetMouseButtonDown(0))
        {
            return;
        }

        if (_artworkExperienceController == null)
        {
            Debug.LogWarning("Artwork experience controller is missing.", this);
            return;
        }

        if (!HasValidArtworkData(_focusedTarget.ArtworkData))
        {
            return;
        }

        SetPlayerMovement(false);
        _artworkExperienceController.ShowArtwork(_focusedTarget.ArtworkData);
    }

    /// <summary>
    /// Lets the player close the artwork overlay from this controller so movement unlock can stay connected even before dedicated UI buttons are wired.
    /// </summary>
    private void HandleCloseArtworkInput()
    {
        if (!_closeArtworkOnEscape || !Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        if (_artworkExperienceController != null)
        {
            _artworkExperienceController.CloseArtwork();
        }

        SetPlayerMovement(true);
    }

    /// <summary>
    /// Matches a hit collider to the configured target list while allowing child colliders under the registered root collider transform.
    /// </summary>
    private InteractionTargetDefinition FindTargetDefinition(Collider hitCollider)
    {
        if (hitCollider == null || _interactionTargets == null)
        {
            return null;
        }

        for (int i = 0; i < _interactionTargets.Length; i++)
        {
            InteractionTargetDefinition targetDefinition = _interactionTargets[i];
            if (targetDefinition == null || targetDefinition.TargetCollider == null)
            {
                continue;
            }

            Transform targetTransform = targetDefinition.TargetCollider.transform;
            Transform hitTransform = hitCollider.transform;
            if (hitCollider == targetDefinition.TargetCollider || hitTransform == targetTransform || hitTransform.IsChildOf(targetTransform))
            {
                return targetDefinition;
            }
        }

        return null;
    }

    /// <summary>
    /// Verifies that the artwork payload contains at least one meaningful text identifier before any appreciation UI is opened.
    /// </summary>
    private bool HasValidArtworkData(UE_ArtworkExperienceController.ArtworkData artworkData)
    {
        if (artworkData == null)
        {
            return false;
        }

        return !string.IsNullOrWhiteSpace(artworkData.ArtworkId)
            || !string.IsNullOrWhiteSpace(artworkData.Title)
            || !string.IsNullOrWhiteSpace(artworkData.Description)
            || !string.IsNullOrWhiteSpace(artworkData.Hint);
    }

    /// <summary>
    /// Updates the optional prompt text reference when one is assigned in the inspector.
    /// </summary>
    private void SetPromptMessage(string promptMessage)
    {
        if (_focusPromptText != null)
        {
            _focusPromptText.text = promptMessage;
        }
    }

    /// <summary>
    /// Shows or hides the prompt root safely so incomplete inspector wiring does not throw runtime errors.
    /// </summary>
    private void SetPromptVisible(bool isVisible)
    {
        if (_focusPromptRoot != null)
        {
            _focusPromptRoot.SetActive(isVisible);
        }
    }

    /// <summary>
    /// Requests movement lock changes from the shared player controller when the reference is available.
    /// </summary>
    private void SetPlayerMovement(bool isEnabled)
    {
        if (_playerController != null)
        {
            _playerController.SetMovementEnabled(isEnabled);
        }
    }
}
