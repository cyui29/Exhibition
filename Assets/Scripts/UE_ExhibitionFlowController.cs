using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages the prototype exhibition flow state and switches zone-specific presentation references.
/// </summary>
public class UE_ExhibitionFlowController : MonoBehaviour
{
    /// <summary>
    /// Defines the room mode that later controllers can use to branch interaction and narration behavior.
    /// </summary>
    public enum RoomMode
    {
        Lobby,
        GalleryOne,
        GalleryTwo,
        GalleryThree,
        GalleryFour,
        GalleryFive
    }

    [Serializable]
    private class ZoneDefinition
    {
        public string ZoneId = string.Empty;
        public RoomMode RoomMode = RoomMode.Lobby;
        public Collider ZoneTrigger = null;
        public GameObject[] HighlightTargets = Array.Empty<GameObject>();
        public Light[] ZoneLights = Array.Empty<Light>();
        public AudioSource[] ZoneAudioSources = Array.Empty<AudioSource>();
    }

    [SerializeField] private string _startZoneId = "Lobby";
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private CharacterController _playerCharacterController;
    [SerializeField] private bool _logZoneChanges = true;
    [SerializeField] private ZoneDefinition[] _zoneDefinitions = Array.Empty<ZoneDefinition>();

    private readonly Dictionary<string, ZoneDefinition> _zoneLookup = new Dictionary<string, ZoneDefinition>();
    private ZoneDefinition _currentZoneDefinition;
    private string _currentZoneId = string.Empty;
    private RoomMode _currentRoomMode = RoomMode.Lobby;

    /// <summary>
    /// Exposes the current zone id so later controllers can read exhibition flow state without owning it.
    /// </summary>
    public string CurrentZoneId => _currentZoneId;

    /// <summary>
    /// Exposes the current room mode so interaction, artwork, and guide controllers can branch by room.
    /// </summary>
    public RoomMode CurrentRoomMode => _currentRoomMode;

    /// <summary>
    /// Builds zone lookup data and applies the configured start zone presentation.
    /// </summary>
    private void Start()
    {
        if (_playerCharacterController == null && _playerTransform != null)
        {
            _playerCharacterController = _playerTransform.GetComponent<CharacterController>();
        }

        InitializeFlow();
    }

    /// <summary>
    /// Polls the registered trigger bounds so the prototype can change zones without adding extra trigger scripts.
    /// </summary>
    private void Update()
    {
        if (_playerTransform == null)
        {
            return;
        }

        for (int i = 0; i < _zoneDefinitions.Length; i++)
        {
            ZoneDefinition zoneDefinition = _zoneDefinitions[i];
            if (zoneDefinition == null || zoneDefinition.ZoneTrigger == null)
            {
                continue;
            }

            if (IsPlayerInsideZone(zoneDefinition.ZoneTrigger))
            {
                EnterZone(zoneDefinition.ZoneId);
                return;
            }
        }
    }

    /// <summary>
    /// Rebuilds zone registration and enters the configured start zone if it exists.
    /// </summary>
    public void InitializeFlow()
    {
        _zoneLookup.Clear();

        for (int i = 0; i < _zoneDefinitions.Length; i++)
        {
            ZoneDefinition zoneDefinition = _zoneDefinitions[i];
            if (zoneDefinition == null || string.IsNullOrWhiteSpace(zoneDefinition.ZoneId))
            {
                continue;
            }

            if (_zoneLookup.ContainsKey(zoneDefinition.ZoneId))
            {
                Debug.LogWarning($"Duplicate exhibition zone id ignored: {zoneDefinition.ZoneId}", this);
                continue;
            }

            _zoneLookup.Add(zoneDefinition.ZoneId, zoneDefinition);
        }

        EnterZone(_startZoneId);
    }

    /// <summary>
    /// Changes the current exhibition zone when the requested id is registered, otherwise keeps the previous state.
    /// </summary>
    public void EnterZone(string zoneId)
    {
        if (string.IsNullOrWhiteSpace(zoneId) || !_zoneLookup.TryGetValue(zoneId, out ZoneDefinition zoneDefinition))
        {
            Debug.LogWarning($"Exhibition zone is not registered: {zoneId}", this);
            return;
        }

        if (_currentZoneDefinition == zoneDefinition)
        {
            return;
        }

        _currentZoneDefinition = zoneDefinition;
        _currentZoneId = zoneDefinition.ZoneId;
        _currentRoomMode = zoneDefinition.RoomMode;
        ApplyZonePresentation();

        if (_logZoneChanges)
        {
            Debug.Log($"Entered exhibition zone: {_currentZoneId}", this);
        }
    }

    /// <summary>
    /// Applies highlight, light, and sound references for the current zone while disabling inactive zone references.
    /// </summary>
    public void ApplyZonePresentation()
    {
        for (int i = 0; i < _zoneDefinitions.Length; i++)
        {
            ZoneDefinition zoneDefinition = _zoneDefinitions[i];
            if (zoneDefinition == null)
            {
                continue;
            }

            bool isCurrentZone = zoneDefinition == _currentZoneDefinition;
            SetHighlightTargets(zoneDefinition.HighlightTargets, isCurrentZone);
            SetZoneLights(zoneDefinition.ZoneLights, isCurrentZone);
            SetZoneAudioSources(zoneDefinition.ZoneAudioSources, isCurrentZone);
        }
    }

    /// <summary>
    /// Returns the current room mode for later controllers that should not depend on serialized fields directly.
    /// </summary>
    public RoomMode GetCurrentRoomMode()
    {
        return _currentRoomMode;
    }

    /// <summary>
    /// Activates or deactivates every highlight target assigned to a zone.
    /// </summary>
    private void SetHighlightTargets(GameObject[] highlightTargets, bool isActive)
    {
        if (highlightTargets == null)
        {
            return;
        }

        for (int i = 0; i < highlightTargets.Length; i++)
        {
            if (highlightTargets[i] != null)
            {
                highlightTargets[i].SetActive(isActive);
            }
        }
    }

    /// <summary>
    /// Enables or disables every light assigned to a zone.
    /// </summary>
    private void SetZoneLights(Light[] zoneLights, bool isActive)
    {
        if (zoneLights == null)
        {
            return;
        }

        for (int i = 0; i < zoneLights.Length; i++)
        {
            if (zoneLights[i] != null)
            {
                zoneLights[i].enabled = isActive;
            }
        }
    }

    /// <summary>
    /// Checks zone entry from both the player root point and CharacterController body bounds.
    /// </summary>
    private bool IsPlayerInsideZone(Collider zoneTrigger)
    {
        if (zoneTrigger == null || _playerTransform == null)
        {
            return false;
        }

        Bounds zoneBounds = zoneTrigger.bounds;
        if (zoneBounds.Contains(_playerTransform.position))
        {
            return true;
        }

        return _playerCharacterController != null && zoneBounds.Intersects(_playerCharacterController.bounds);
    }

    /// <summary>
    /// Starts current-zone audio and stops inactive-zone audio without destroying clip assignments.
    /// </summary>
    private void SetZoneAudioSources(AudioSource[] zoneAudioSources, bool isActive)
    {
        if (zoneAudioSources == null)
        {
            return;
        }

        for (int i = 0; i < zoneAudioSources.Length; i++)
        {
            AudioSource audioSource = zoneAudioSources[i];
            if (audioSource == null)
            {
                continue;
            }

            if (isActive && audioSource.clip != null && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (!isActive && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
}
