using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ExhibitionLayoutBuilder : MonoBehaviour
{
    private const string GeneratedRootName = "GeneratedLayout";

    [SerializeField] private float floorThickness = 0.12f;
    [SerializeField] private float wallHeight = 3.0f;
    [SerializeField] private float wallThickness = 0.18f;
    [SerializeField] private float cameraHeight = 26.0f;
    [SerializeField] private float orthographicSize = 13.5f;
    [SerializeField] private bool autoRebuildInEditor;

    private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    private bool isRebuilding;
#if UNITY_EDITOR
    private bool isRebuildQueued;
#endif

    private void OnEnable()
    {
        if (autoRebuildInEditor)
        {
            QueueRebuild();
        }
    }

    private void OnValidate()
    {
        if (autoRebuildInEditor)
        {
            QueueRebuild();
        }
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= ExecuteQueuedRebuild;
        isRebuildQueued = false;
#endif
    }

    [ContextMenu("Rebuild Exhibition Layout")]
    public void Rebuild()
    {
        if (isRebuilding)
        {
            return;
        }

        isRebuilding = true;

        try
        {
            Transform generatedRoot = GetOrCreateGeneratedRoot();
            ClearChildren(generatedRoot);
            BuildLayout(generatedRoot);
            ConfigureCamera();
            ConfigureLighting();
        }
        finally
        {
            isRebuilding = false;
        }
    }

    private void QueueRebuild()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            if (isRebuildQueued)
            {
                return;
            }

            isRebuildQueued = true;
            UnityEditor.EditorApplication.delayCall += ExecuteQueuedRebuild;
            return;
        }
#endif

        Rebuild();
    }

#if UNITY_EDITOR
    private void ExecuteQueuedRebuild()
    {
        UnityEditor.EditorApplication.delayCall -= ExecuteQueuedRebuild;
        isRebuildQueued = false;

        if (this == null || !isActiveAndEnabled)
        {
            return;
        }

        Rebuild();
    }
#endif

    private void BuildLayout(Transform parent)
    {
        Color baseFloor = ColorFromHex("14181D");
        Color wallColor = ColorFromHex("8B847D");
        Color corridorColor = ColorFromHex("3D444E");
        Color accentColor = ColorFromHex("7AD7E8");

        CreateBox("Base Floor", parent, new Vector3(2f, -0.08f, 0f), new Vector3(29f, 0.08f, 18f), baseFloor);

        RectLayout entrance = new RectLayout(-10.75f, 0.5f, 6.0f, 5.0f);
        RectLayout room1 = new RectLayout(-4.0f, 4.7f, 6.0f, 6.2f);
        RectLayout room2 = new RectLayout(4.2f, 4.7f, 6.8f, 6.2f);
        RectLayout room3 = new RectLayout(11.5f, 4.3f, 5.8f, 7.0f);
        RectLayout room4 = new RectLayout(11.0f, -4.0f, 8.3f, 6.0f);
        RectLayout room5 = new RectLayout(-5.8f, -4.0f, 7.8f, 6.0f);

        BuildRoom(parent, "Entrance Lobby", entrance, ColorFromHex("282624"), wallColor, new WallOpening(WallSide.East, 0f, 2.2f));
        BuildRoom(parent, "Room 1 Light Atelier", room1, ColorFromHex("CBB9A0"), wallColor, new WallOpening(WallSide.South, 1.5f, 2.5f));
        BuildRoom(parent, "Room 2 Fragmented Structure", room2, ColorFromHex("2A3138"), wallColor, new WallOpening(WallSide.South, 0.8f, 2.6f));
        BuildRoom(parent, "Room 3 City and Machine", room3, ColorFromHex("33261E"), wallColor, new WallOpening(WallSide.South, -1.2f, 2.5f));
        BuildRoom(parent, "Room 4 Inner Abstract", room4, ColorFromHex("241D2B"), wallColor, new WallOpening(WallSide.West, 0f, 2.8f));
        BuildRoom(parent, "Room 5 Interactive Media Lab", room5, ColorFromHex("232425"), wallColor, new WallOpening(WallSide.East, 0.2f, 2.8f), new WallOpening(WallSide.West, -0.8f, 2.2f));

        CreateBox("Entrance To Room 1", parent, new Vector3(-8.2f, 0.01f, 1.0f), new Vector3(2.6f, floorThickness, 1.5f), corridorColor);
        CreateBox("Main Upper Corridor", parent, new Vector3(2.4f, 0.01f, 1.9f), new Vector3(16.0f, floorThickness, 1.5f), corridorColor);
        CreateBox("Room 3 To Room 4", parent, new Vector3(13.4f, 0.01f, -0.2f), new Vector3(1.5f, floorThickness, 4.5f), corridorColor);
        CreateBox("Room 4 To Hub", parent, new Vector3(7.5f, 0.01f, -3.4f), new Vector3(5.0f, floorThickness, 1.5f), corridorColor);
        CreateBox("Hub To Room 5", parent, new Vector3(-0.7f, 0.01f, -3.6f), new Vector3(4.0f, floorThickness, 1.5f), accentColor);
        CreateBox("Room 5 Epilogue Path", parent, new Vector3(-11.2f, 0.01f, -4.4f), new Vector3(3.5f, floorThickness, 1.3f), corridorColor);

        BuildCentralHub(parent, new Vector3(3.0f, 0f, -3.1f), accentColor, wallColor);
        BuildServiceCores(parent, wallColor);
        BuildMarkers(parent, wallColor);
        BuildOuterFrame(parent, wallColor);
    }

    private void BuildRoom(Transform parent, string roomName, RectLayout rect, Color floorColor, Color wallColor, params WallOpening[] openings)
    {
        Transform roomRoot = CreateGroup(roomName, parent);
        CreateBox("Floor", roomRoot, rect.Center + Vector3.down * 0.01f, new Vector3(rect.Width, floorThickness, rect.Depth), floorColor);
        BuildRectWalls(roomRoot, rect, wallColor, openings);
    }

    private void BuildCentralHub(Transform parent, Vector3 center, Color floorColor, Color wallColor)
    {
        Transform hubRoot = CreateGroup("Central Hub Interactive Core", parent);

        CreateCylinder("Core Disc", hubRoot, center + new Vector3(0f, 0.03f, 0f), new Vector3(5.0f, floorThickness * 1.5f, 5.0f), floorColor);
        CreateCylinder("Raised Ring", hubRoot, center + new Vector3(0f, 0.25f, 0f), new Vector3(2.8f, 0.22f, 2.8f), ColorFromHex("B9D7EA"));
        CreateCylinder("Inner Focus", hubRoot, center + new Vector3(0f, 0.45f, 0f), new Vector3(1.2f, 0.18f, 1.2f), ColorFromHex("E4F7FF"));

        for (int i = 0; i < 6; i++)
        {
            float angle = i * Mathf.PI / 3f;
            Vector3 kioskPosition = center + new Vector3(Mathf.Cos(angle) * 3.4f, 0.4f, Mathf.Sin(angle) * 3.4f);
            CreateBox("Interactive Kiosk " + (i + 1), hubRoot, kioskPosition, new Vector3(1.4f, 0.8f, 0.7f), ColorFromHex("C9D4DD"));
        }

        CreateBox("North Hub Bridge", hubRoot, center + new Vector3(0f, 0.45f, 2.2f), new Vector3(2.0f, 0.9f, 0.35f), wallColor);
        CreateBox("South Hub Bridge", hubRoot, center + new Vector3(0f, 0.45f, -2.2f), new Vector3(2.0f, 0.9f, 0.35f), wallColor);
    }

    private void BuildServiceCores(Transform parent, Color wallColor)
    {
        Transform coreRoot = CreateGroup("Support Blocks", parent);

        CreateBox("Top Left Service Core", coreRoot, new Vector3(-10.9f, 0.9f, 5.3f), new Vector3(2.0f, 1.8f, 3.0f), ColorFromHex("1D1F22"));
        CreateBox("Stair Tower", coreRoot, new Vector3(-9.2f, 0.9f, 5.0f), new Vector3(1.0f, 1.8f, 3.8f), ColorFromHex("23262A"));
        CreateBox("South Restroom Core", coreRoot, new Vector3(0.0f, 0.9f, -8.1f), new Vector3(2.2f, 1.8f, 1.8f), ColorFromHex("1F2225"));
        CreateBox("South East Stair", coreRoot, new Vector3(8.5f, 0.9f, -8.1f), new Vector3(1.8f, 1.8f, 1.8f), ColorFromHex("1F2225"));
        CreateBox("South West Stair", coreRoot, new Vector3(-8.8f, 0.9f, -8.0f), new Vector3(1.8f, 1.8f, 1.8f), ColorFromHex("1F2225"));
        CreateBox("Entrance Arrow Plinth", coreRoot, new Vector3(-13.3f, 0.25f, 1.1f), new Vector3(1.2f, 0.4f, 0.7f), wallColor);
    }

    private void BuildMarkers(Transform parent, Color wallColor)
    {
        Transform markerRoot = CreateGroup("Zone Markers", parent);

        CreateBox("Light Atelier Display", markerRoot, new Vector3(-4.1f, 0.45f, 4.7f), new Vector3(0.8f, 0.7f, 1.6f), wallColor);
        CreateBox("Fragment Pedestal", markerRoot, new Vector3(4.2f, 0.4f, 3.8f), new Vector3(0.9f, 0.6f, 0.9f), wallColor);
        CreateBox("City Tower", markerRoot, new Vector3(11.5f, 1.6f, 4.7f), new Vector3(1.2f, 3.2f, 1.2f), ColorFromHex("625043"));
        CreateBox("Inner Abstract Anchor", markerRoot, new Vector3(11.1f, 0.4f, -4.0f), new Vector3(0.7f, 0.5f, 0.7f), ColorFromHex("6C5878"));
        CreateBox("Media Lab Console", markerRoot, new Vector3(-5.7f, 0.4f, -3.6f), new Vector3(1.1f, 0.6f, 0.7f), ColorFromHex("4C5B62"));
    }

    private void BuildOuterFrame(Transform parent, Color wallColor)
    {
        Transform frameRoot = CreateGroup("Outer Frame", parent);

        CreateBox("North Wall", frameRoot, new Vector3(2f, wallHeight * 0.5f, 8.9f), new Vector3(28.8f, wallHeight, wallThickness), wallColor);
        CreateBox("South Wall", frameRoot, new Vector3(2f, wallHeight * 0.5f, -8.9f), new Vector3(28.8f, wallHeight, wallThickness), wallColor);
        CreateBox("West Wall", frameRoot, new Vector3(-12.5f, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, 16.4f), wallColor);
        CreateBox("East Wall", frameRoot, new Vector3(16.4f, wallHeight * 0.5f, 0f), new Vector3(wallThickness, wallHeight, 16.4f), wallColor);
    }

    private void BuildRectWalls(Transform parent, RectLayout rect, Color color, WallOpening[] openings)
    {
        BuildHorizontalWall(parent, "North Wall", rect.Center.x, rect.MaxZ, rect.Width, color, FilterOpenings(openings, WallSide.North));
        BuildHorizontalWall(parent, "South Wall", rect.Center.x, rect.MinZ, rect.Width, color, FilterOpenings(openings, WallSide.South));
        BuildVerticalWall(parent, "West Wall", rect.MinX, rect.Center.z, rect.Depth, color, FilterOpenings(openings, WallSide.West));
        BuildVerticalWall(parent, "East Wall", rect.MaxX, rect.Center.z, rect.Depth, color, FilterOpenings(openings, WallSide.East));
    }

    private WallOpening[] FilterOpenings(WallOpening[] openings, WallSide side)
    {
        List<WallOpening> filtered = new List<WallOpening>();

        if (openings != null)
        {
            for (int i = 0; i < openings.Length; i++)
            {
                if (openings[i].Side == side)
                {
                    filtered.Add(openings[i]);
                }
            }
        }

        return filtered.ToArray();
    }

    private void BuildHorizontalWall(Transform parent, string wallName, float centerX, float zPosition, float fullWidth, Color color, WallOpening[] openings)
    {
        if (openings.Length == 0)
        {
            CreateBox(wallName, parent, new Vector3(centerX, wallHeight * 0.5f, zPosition), new Vector3(fullWidth, wallHeight, wallThickness), color);
            return;
        }

        float current = centerX - fullWidth * 0.5f;

        for (int i = 0; i < openings.Length; i++)
        {
            WallOpening opening = openings[i];
            float openingStart = centerX + opening.Offset - opening.Width * 0.5f;
            float openingEnd = centerX + opening.Offset + opening.Width * 0.5f;
            float leftSegment = openingStart - current;

            if (leftSegment > 0.05f)
            {
                CreateBox(wallName + " Segment " + (i + 1), parent, new Vector3(current + leftSegment * 0.5f, wallHeight * 0.5f, zPosition), new Vector3(leftSegment, wallHeight, wallThickness), color);
            }

            current = openingEnd;
        }

        float rightEdge = centerX + fullWidth * 0.5f;
        float finalSegment = rightEdge - current;
        if (finalSegment > 0.05f)
        {
            CreateBox(wallName + " Segment End", parent, new Vector3(current + finalSegment * 0.5f, wallHeight * 0.5f, zPosition), new Vector3(finalSegment, wallHeight, wallThickness), color);
        }
    }

    private void BuildVerticalWall(Transform parent, string wallName, float xPosition, float centerZ, float fullDepth, Color color, WallOpening[] openings)
    {
        if (openings.Length == 0)
        {
            CreateBox(wallName, parent, new Vector3(xPosition, wallHeight * 0.5f, centerZ), new Vector3(wallThickness, wallHeight, fullDepth), color);
            return;
        }

        float current = centerZ - fullDepth * 0.5f;

        for (int i = 0; i < openings.Length; i++)
        {
            WallOpening opening = openings[i];
            float openingStart = centerZ + opening.Offset - opening.Width * 0.5f;
            float openingEnd = centerZ + opening.Offset + opening.Width * 0.5f;
            float lowerSegment = openingStart - current;

            if (lowerSegment > 0.05f)
            {
                CreateBox(wallName + " Segment " + (i + 1), parent, new Vector3(xPosition, wallHeight * 0.5f, current + lowerSegment * 0.5f), new Vector3(wallThickness, wallHeight, lowerSegment), color);
            }

            current = openingEnd;
        }

        float upperEdge = centerZ + fullDepth * 0.5f;
        float finalSegment = upperEdge - current;
        if (finalSegment > 0.05f)
        {
            CreateBox(wallName + " Segment End", parent, new Vector3(xPosition, wallHeight * 0.5f, current + finalSegment * 0.5f), new Vector3(wallThickness, wallHeight, finalSegment), color);
        }
    }

    private Transform CreateGroup(string groupName, Transform parent)
    {
        GameObject group = new GameObject(groupName);
        RegisterCreatedObject(group);
        group.transform.SetParent(parent, false);
        group.transform.localPosition = Vector3.zero;
        group.transform.localRotation = Quaternion.identity;
        group.transform.localScale = Vector3.one;
        return group.transform;
    }

    private void CreateBox(string objectName, Transform parent, Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        RegisterCreatedObject(box);
        box.name = objectName;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPosition;
        box.transform.localRotation = Quaternion.identity;
        box.transform.localScale = scale;

        Renderer renderer = box.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = GetMaterial(color);
        }
    }

    private void CreateCylinder(string objectName, Transform parent, Vector3 localPosition, Vector3 scale, Color color)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        RegisterCreatedObject(cylinder);
        cylinder.name = objectName;
        cylinder.transform.SetParent(parent, false);
        cylinder.transform.localPosition = localPosition;
        cylinder.transform.localRotation = Quaternion.identity;
        cylinder.transform.localScale = scale;

        Renderer renderer = cylinder.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = GetMaterial(color);
        }
    }

    private Material GetMaterial(Color color)
    {
        string key = ColorUtility.ToHtmlStringRGB(color);
        if (materials.TryGetValue(key, out Material cached) && cached != null && cached.shader != null)
        {
            return cached;
        }

        Shader shader = FindLayoutShader();

        Material material = new Material(shader);
        material.name = "LayoutMat_" + key;
        ApplyMaterialColor(material, color);
        materials[key] = material;
        return material;
    }

    private Shader FindLayoutShader()
    {
        string[] shaderNames =
        {
            "Universal Render Pipeline/Lit",
            "Universal Render Pipeline/Simple Lit",
            "Universal Render Pipeline/Unlit",
            "Standard"
        };

        for (int i = 0; i < shaderNames.Length; i++)
        {
            Shader shader = Shader.Find(shaderNames[i]);
            if (shader != null)
            {
                return shader;
            }
        }

        return Shader.Find("Hidden/InternalErrorShader");
    }

    private void ApplyMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }
        else if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        material.color = color;
    }

    private Transform GetOrCreateGeneratedRoot()
    {
        Transform existing = transform.Find(GeneratedRootName);
        if (existing != null)
        {
            return existing;
        }

        GameObject root = new GameObject(GeneratedRootName);
        RegisterCreatedObject(root);
        root.transform.SetParent(transform, false);
        root.transform.localPosition = Vector3.zero;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;
        return root.transform;
    }

    private void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            GameObject child = parent.GetChild(i).gameObject;
            if (Application.isPlaying)
            {
                Destroy(child);
            }
            else
            {
#if UNITY_EDITOR
                UnityEditor.Undo.DestroyObjectImmediate(child);
#else
                DestroyImmediate(child);
#endif
            }
        }
    }

    private void RegisterCreatedObject(GameObject gameObject)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.Undo.RegisterCreatedObjectUndo(gameObject, "Rebuild Exhibition Layout");
        }
#endif
    }

    private void ConfigureCamera()
    {
        Camera targetCamera = Camera.main;
        if (targetCamera == null)
        {
            Camera[] cameras = FindObjectsByType<Camera>(FindObjectsInactive.Include);
            if (cameras.Length > 0)
            {
                targetCamera = cameras[0];
            }
        }

        if (targetCamera == null)
        {
            return;
        }

        targetCamera.orthographic = true;
        targetCamera.orthographicSize = orthographicSize;
        targetCamera.nearClipPlane = 0.1f;
        targetCamera.farClipPlane = 100f;
        targetCamera.backgroundColor = ColorFromHex("0B1116");
        targetCamera.transform.position = new Vector3(2.0f, cameraHeight, -0.6f);
        targetCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private void ConfigureLighting()
    {
        Light[] lights = FindObjectsByType<Light>(FindObjectsInactive.Include);
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i].type != LightType.Directional)
            {
                continue;
            }

            lights[i].intensity = 1.45f;
            lights[i].color = ColorFromHex("F7E3C3");
            lights[i].transform.rotation = Quaternion.Euler(60f, -32f, 0f);
            break;
        }
    }

    private static Color ColorFromHex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }

    private enum WallSide
    {
        North,
        South,
        East,
        West
    }

    private struct WallOpening
    {
        public WallSide Side;
        public float Offset;
        public float Width;

        public WallOpening(WallSide side, float offset, float width)
        {
            Side = side;
            Offset = offset;
            Width = width;
        }
    }

    private struct RectLayout
    {
        public Vector3 Center;
        public float Width;
        public float Depth;

        public float MinX => Center.x - Width * 0.5f;
        public float MaxX => Center.x + Width * 0.5f;
        public float MinZ => Center.z - Depth * 0.5f;
        public float MaxZ => Center.z + Depth * 0.5f;

        public RectLayout(float centerX, float centerZ, float width, float depth)
        {
            Center = new Vector3(centerX, 0f, centerZ);
            Width = width;
            Depth = depth;
        }
    }
}
