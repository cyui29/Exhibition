using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the artwork appreciation UI state, optional artwork actions, bookmarking, and player movement lock.
/// </summary>
public class UE_ArtworkExperienceController : MonoBehaviour
{
    /// <summary>
    /// Bundles the artwork presentation data that later interaction tasks can hand to the appreciation UI in one payload.
    /// </summary>
    [Serializable]
    public class ArtworkData
    {
        public string ArtworkId = string.Empty;
        public string Title = string.Empty;
        [TextArea] public string Description = string.Empty;
        [TextArea] public string Hint = string.Empty;
        public bool SupportsZoom = true;
        public bool SupportsCompare = false;
        public bool SupportsRotation = false;
        public Transform RotatableObject = null;
    }

    [Header("Shared Artwork UI References")]
    [SerializeField] private GameObject _artworkPanel;
    [SerializeField] private Text _titleText;
    [SerializeField] private Text _descriptionText;
    [SerializeField] private Text _hintText;
    [SerializeField] private GameObject _zoomPanel;
    [SerializeField] private GameObject _comparePanel;
    [SerializeField] private GameObject _bookmarkIndicator;

    [Header("Optional Artwork Actions")]
    [SerializeField] private UE_PlayerController _playerController;
    [SerializeField] private GameObject _zoomButton;
    [SerializeField] private GameObject _compareButton;
    [SerializeField] private GameObject _rotationHintObject;
    [SerializeField] private float _rotationSpeed = 120f;

    private readonly HashSet<string> _bookmarkedArtworkIds = new HashSet<string>();
    private ArtworkData _currentArtwork;
    private string _currentArtworkId = string.Empty;
    private bool _isArtworkOpen;
    private bool _isZoomVisible;
    private bool _isCompareVisible;

    /// <summary>
    /// Starts the prototype with every artwork overlay hidden until an interaction controller supplies data.
    /// </summary>
    private void Awake()
    {
        CloseArtwork();
    }

    /// <summary>
    /// Keeps optional object rotation responsive while artwork appreciation is active.
    /// </summary>
    private void Update()
    {
        HandleObjectRotation();
    }

    /// <summary>
    /// Opens the artwork UI from a structured data object so later interaction tasks can pass one payload.
    /// </summary>
    public void ShowArtwork(ArtworkData artworkData)
    {
        if (artworkData == null)
        {
            Debug.LogWarning("Artwork data is missing.", this);
            return;
        }

        _currentArtwork = artworkData;
        _currentArtworkId = string.IsNullOrWhiteSpace(artworkData.ArtworkId) ? artworkData.Title : artworkData.ArtworkId;
        _isArtworkOpen = true;
        _isZoomVisible = false;
        _isCompareVisible = false;

        SetText(_titleText, artworkData.Title);
        SetText(_descriptionText, artworkData.Description);
        SetText(_hintText, artworkData.Hint);

        SetActive(_artworkPanel, true);
        SetActive(_zoomPanel, false);
        SetActive(_comparePanel, false);
        SetActive(_zoomButton, artworkData.SupportsZoom);
        SetActive(_compareButton, artworkData.SupportsCompare);
        SetActive(_rotationHintObject, artworkData.SupportsRotation && artworkData.RotatableObject != null);
        UpdateBookmarkIndicator();
        SetPlayerMovement(false);
    }

    /// <summary>
    /// Opens the artwork UI from simple values for quick scene tests and future controller integration.
    /// </summary>
    public void ShowArtwork(string artworkId, string title, string description, string hint, bool supportsZoom = true, bool supportsCompare = false, bool supportsRotation = false, Transform rotatableObject = null)
    {
        ArtworkData artworkData = new ArtworkData
        {
            ArtworkId = artworkId,
            Title = title,
            Description = description,
            Hint = hint,
            SupportsZoom = supportsZoom,
            SupportsCompare = supportsCompare,
            SupportsRotation = supportsRotation,
            RotatableObject = rotatableObject
        };

        ShowArtwork(artworkData);
    }

    /// <summary>
    /// Closes the artwork UI and restores player movement for normal exhibition navigation.
    /// </summary>
    public void CloseArtwork()
    {
        _isArtworkOpen = false;
        _isZoomVisible = false;
        _isCompareVisible = false;
        _currentArtwork = null;
        _currentArtworkId = string.Empty;

        SetActive(_artworkPanel, false);
        SetActive(_zoomPanel, false);
        SetActive(_comparePanel, false);
        SetActive(_bookmarkIndicator, false);
        SetPlayerMovement(true);
    }

    /// <summary>
    /// Toggles the zoom panel only when the current artwork declares zoom support.
    /// </summary>
    public void ToggleZoom()
    {
        if (!_isArtworkOpen || _currentArtwork == null || !_currentArtwork.SupportsZoom)
        {
            SetActive(_zoomPanel, false);
            return;
        }

        _isZoomVisible = !_isZoomVisible;
        SetActive(_zoomPanel, _isZoomVisible);
    }

    /// <summary>
    /// Toggles the comparison panel only when the current artwork declares comparison support.
    /// </summary>
    public void ToggleCompare()
    {
        if (!_isArtworkOpen || _currentArtwork == null || !_currentArtwork.SupportsCompare)
        {
            SetActive(_comparePanel, false);
            return;
        }

        _isCompareVisible = !_isCompareVisible;
        SetActive(_comparePanel, _isCompareVisible);
    }

    /// <summary>
    /// Rotates the active artwork object while the left mouse button is dragged using Unity's Old Input API.
    /// </summary>
    public void HandleObjectRotation()
    {
        if (!_isArtworkOpen || _currentArtwork == null || !_currentArtwork.SupportsRotation || _currentArtwork.RotatableObject == null)
        {
            return;
        }

        if (!Input.GetMouseButton(0))
        {
            return;
        }

        float rotationAmount = -Input.GetAxis("Mouse X") * _rotationSpeed * Time.deltaTime;
        _currentArtwork.RotatableObject.Rotate(Vector3.up, rotationAmount, Space.World);
    }

    /// <summary>
    /// Adds or removes the current artwork bookmark while preventing duplicate stored bookmark ids.
    /// </summary>
    public void ToggleBookmark()
    {
        if (!_isArtworkOpen || string.IsNullOrWhiteSpace(_currentArtworkId))
        {
            return;
        }

        if (_bookmarkedArtworkIds.Contains(_currentArtworkId))
        {
            _bookmarkedArtworkIds.Remove(_currentArtworkId);
        }
        else
        {
            _bookmarkedArtworkIds.Add(_currentArtworkId);
        }

        UpdateBookmarkIndicator();
    }

    /// <summary>
    /// Returns whether the supplied artwork id is bookmarked without exposing the mutable bookmark collection.
    /// </summary>
    public bool IsBookmarked(string artworkId)
    {
        return !string.IsNullOrWhiteSpace(artworkId) && _bookmarkedArtworkIds.Contains(artworkId);
    }

    /// <summary>
    /// Mirrors bookmark state to the assigned indicator object.
    /// </summary>
    private void UpdateBookmarkIndicator()
    {
        SetActive(_bookmarkIndicator, IsBookmarked(_currentArtworkId));
    }

    /// <summary>
    /// Updates a UI text reference only when it is connected in the inspector.
    /// </summary>
    private void SetText(Text targetText, string value)
    {
        if (targetText != null)
        {
            targetText.text = value;
        }
    }

    /// <summary>
    /// Safely applies active state to optional UI references.
    /// </summary>
    private void SetActive(GameObject targetObject, bool isActive)
    {
        if (targetObject != null)
        {
            targetObject.SetActive(isActive);
        }
    }

    /// <summary>
    /// Requests movement lock changes from the existing player controller when the reference is assigned.
    /// </summary>
    private void SetPlayerMovement(bool isEnabled)
    {
        if (_playerController != null)
        {
            _playerController.SetMovementEnabled(isEnabled);
        }
    }
}
