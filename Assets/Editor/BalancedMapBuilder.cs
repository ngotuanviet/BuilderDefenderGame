using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BalancedMapBuilder
{
    private const string ArtworkFolder = "Assets/Textures/Map";
    private static readonly Vector2[] WoodSites = { new Vector2(-14, 14), new Vector2(14, -14), new Vector2(-42, 30), new Vector2(42, -30) };
    private static readonly Vector2[] StoneSites = { new Vector2(14, 14), new Vector2(-14, -14), new Vector2(42, 30), new Vector2(-42, -30) };
    private static readonly Vector2[] GoldSites = { new Vector2(-36, 16), new Vector2(36, -16), new Vector2(36, 16), new Vector2(-36, -16) };

    [MenuItem("Tools/Builder Defender/Arrange Balanced Map")]
    public static void Build()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.path != "Assets/Scenes/GameScene.unity")
            throw new InvalidOperationException("Open GameScene outside Play Mode before arranging its map.");

        Transform level = scene.GetRootGameObjects().First(root => root.name == "Level").transform;
        EnemyWaveManager waveManager = UnityEngine.Object.FindFirstObjectByType<EnemyWaveManager>();
        Building hq = UnityEngine.Object.FindObjectsByType<Building>(FindObjectsSortMode.None).First(building => building.GetComponent<BuildingTypeHolder>().buildingType.nameString == "HQ");

        // Preserve both the saved scene and any work currently held in the Editor.
        string backupDirectory = Path.Combine(Path.GetTempPath(), "opencode/builderdefender-map-backups", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backupDirectory);
        File.Copy(scene.path, Path.Combine(backupDirectory, "GameScene-saved.unity"));
        if (!EditorSceneManager.SaveScene(scene, Path.Combine(backupDirectory, "GameScene-editor.unity"), true))
            throw new IOException("Could not back up the current Editor scene.");

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Arrange Balanced Map");

        List<ResourceNode> nodes = level.GetComponentsInChildren<ResourceNode>(true).OrderBy(node => node.name).ToList();
        List<Transform> bushes = level.GetComponentsInChildren<Transform>(true).Where(item => item.name.StartsWith("pfBush_") && PrefabUtility.IsAnyPrefabInstanceRoot(item.gameObject)).ToList();
        Transform layout = Group(level, "BalancedLayout");
        Transform deposits = Group(layout, "ResourceDeposits");
        Transform ground = Group(layout, "GroundAndBuildSites");
        Transform border = Group(layout, "BorderVegetation");

        SetPosition(hq.transform, Vector3.zero);
        ArrangeWood(nodes.Where(node => node.resourceType.nameString == "Wood").ToList(), deposits);
        ArrangeMines(nodes.Where(node => node.resourceType.nameString == "Stone").ToList(), StoneSites, deposits, "Stone");
        ArrangeMines(nodes.Where(node => node.resourceType.nameString == "Gold").ToList(), GoldSites, deposits, "Gold");

        for (int i = 0; i < bushes.Count; i++)
        {
            int edge = i % 4;
            float offset = 12f + (i / 4) * 5.6f;
            float sign = (i / 4) % 2 == 0 ? 1f : -1f;
            Vector2 position = edge < 2 ? new Vector2(sign * offset, edge == 0 ? 46f : -46f) : new Vector2(edge == 2 ? -68f : 68f, sign * (10f + (i / 4) * 3.3f));
            MoveToGroup(bushes[i], border, position);
        }

        Sprite road = MakeSprite("DirtRoad", 256, 64, (x, y) =>
        {
            float edge = Mathf.Abs(y * 2f - 1f);
            float noise = Mathf.PerlinNoise(x * 24f, y * 8f);
            float alpha = 1f - Smooth(0.64f + noise * 0.1f, 1f, edge);
            return new Color(0.43f + noise * 0.14f, 0.32f + noise * 0.12f, 0.19f + noise * 0.09f, alpha * 0.83f);
        });
        Sprite clearing = MakeSprite("DirtClearing", 256, 256, (x, y) =>
        {
            float distance = new Vector2(x * 2f - 1f, y * 2f - 1f).magnitude;
            float noise = Mathf.PerlinNoise(x * 28f, y * 28f);
            return new Color(0.5f + noise * 0.1f, 0.39f + noise * 0.1f, 0.24f + noise * 0.1f, (1f - Smooth(0.65f, 1f, distance)) * 0.65f);
        });
        Sprite ring = MakeSprite("BuildSiteRing", 128, 128, (x, y) =>
        {
            float distance = new Vector2(x * 2f - 1f, y * 2f - 1f).magnitude;
            float alpha = Smooth(0.77f, 0.82f, distance) * (1f - Smooth(0.85f, 0.91f, distance));
            return new Color(0.8f, 0.72f, 0.43f, alpha * 0.65f);
        });

        Draw(ground, "EastWestRoad", road, Vector2.zero, new Vector2(144, 5), 1, true);
        SpriteRenderer verticalRoad = Draw(ground, "NorthSouthRoad", road, Vector2.zero, new Vector2(98, 5), 1, true);
        verticalRoad.transform.rotation = Quaternion.Euler(0, 0, 90);
        Draw(ground, "HQClearing", clearing, Vector2.zero, new Vector2(20, 17), 2);

        foreach (Vector2 site in WoodSites.Concat(StoneSites).Concat(GoldSites))
            Draw(ground, "ResourceClearing_" + site.x + "_" + site.y, clearing, site, new Vector2(14, 11), 2);
        Vector2[] directions = { Vector2.right, Vector2.left, Vector2.up, Vector2.down };
        foreach (Vector2 direction in directions)
        {
            Draw(ground, "TowerSiteInner_" + direction, ring, direction * 12f, new Vector2(6, 6), 3);
            Draw(ground, "TowerSiteOuter_" + direction, ring, direction * 24f, new Vector2(6, 6), 3);
        }

        SerializedObject waves = new SerializedObject(waveManager);
        Undo.RecordObject(waveManager, "Balance enemy waves");
        waves.FindProperty("firstWaveEnemyAmount").intValue = 5;
        waves.FindProperty("enemiesAddedPerWave").intValue = 5;
        waves.FindProperty("firstWavePreparationTime").floatValue = 90f;
        waves.FindProperty("preparationTimeBetweenWaves").floatValue = 40f;
        waves.FindProperty("spawnSpreadRadius").floatValue = 3f;
        SerializedProperty spawnPoints = waves.FindProperty("spawnPositionTransformList");
        for (int i = 0; i < spawnPoints.arraySize; i++)
        {
            Transform point = (Transform)spawnPoints.GetArrayElementAtIndex(i).objectReferenceValue;
            int edge = i % 4;
            float offset = ((i / 4) % 5 - 2) * 2f;
            Vector2 position = edge < 2 ? new Vector2(edge == 0 ? -67f : 67f, offset) : new Vector2(offset, edge == 2 ? 45f : -45f);
            SetPosition(point, position);
        }
        waves.ApplyModifiedProperties();

        CameraHandler handler = UnityEngine.Object.FindFirstObjectByType<CameraHandler>();
        SetPosition(handler.transform, Vector3.zero);
        CinemachineCamera camera = UnityEngine.Object.FindFirstObjectByType<CinemachineCamera>();
        SetPosition(camera.transform, new Vector3(0, 0, -10));
        Undo.RecordObject(camera, "Show the starting base and deposits");
        camera.Lens.OrthographicSize = 24f;

        Physics2D.SyncTransforms();
        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new IOException("Could not save the arranged game scene.");
        SceneView.RepaintAll();
        Debug.Log("Balanced map saved. Preserved " + nodes.Count + " resource nodes and " + bushes.Count + " bushes. Previous scene: " + backupDirectory);
    }

    private static void ArrangeWood(List<ResourceNode> nodes, Transform parent)
    {
        Vector2[] starterTrees = { new Vector2(-5.5f, 3.8f), new Vector2(5.5f, 3.8f), new Vector2(-5.5f, -3.8f), new Vector2(5.5f, -3.8f) };
        Transform starter = Group(parent, "HQWoodSupply");
        int starterCount = Mathf.Min(starterTrees.Length, nodes.Count);
        for (int i = 0; i < starterCount; i++)
            MoveToGroup(nodes[i].transform, starter, starterTrees[i]);
        int remaining = nodes.Count - starterCount;
        for (int i = 0; i < remaining; i++)
        {
            int cluster = i % WoodSites.Length;
            int index = i / WoodSites.Length;
            int count = (remaining + WoodSites.Length - 1 - cluster) / WoodSites.Length;
            float angle = index * Mathf.PI * 2f / count;
            Vector2 position = WoodSites[cluster] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 6.3f;
            MoveToGroup(nodes[i + starterCount].transform, Group(parent, "Wood_" + (cluster + 1)), position);
        }
    }

    private static void ArrangeMines(List<ResourceNode> nodes, Vector2[] sites, Transform parent, string kind)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            int cluster = i % sites.Length;
            int index = i / sites.Length;
            Vector2 offset;
            if (index < 8)
                offset = new Vector2(-3.9f + (index % 4) * 2.6f, index < 4 ? 4.2f : -4.2f);
            else
                offset = new Vector2((index % 2 == 0 ? -1f : 1f) * 7.2f, (index - 8) * 2f);
            MoveToGroup(nodes[i].transform, Group(parent, kind + "_" + (cluster + 1)), sites[cluster] + offset);
        }
    }

    private static Transform Group(Transform parent, string name)
    {
        Transform group = parent.Find(name);
        if (group != null)
            return group;
        GameObject created = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(created, "Create map group");
        Undo.SetTransformParent(created.transform, parent, "Group map objects");
        created.transform.localPosition = Vector3.zero;
        return created.transform;
    }

    private static void MoveToGroup(Transform item, Transform parent, Vector2 position)
    {
        if (item.parent != parent)
            Undo.SetTransformParent(item, parent, "Group map objects");
        SetPosition(item, position);
    }

    private static void SetPosition(Transform item, Vector3 position)
    {
        Undo.RecordObject(item, "Position map object");
        item.position = position;
        if (PrefabUtility.IsPartOfPrefabInstance(item))
            PrefabUtility.RecordPrefabInstancePropertyModifications(item);
    }

    private static SpriteRenderer Draw(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size, int order, bool tile = false)
    {
        Transform item = Group(parent, name);
        Undo.RecordObject(item, "Position map ground");
        item.position = position;
        item.rotation = Quaternion.identity;
        SpriteRenderer renderer = item.GetComponent<SpriteRenderer>();
        if (renderer == null)
            renderer = Undo.AddComponent<SpriteRenderer>(item.gameObject);
        Undo.RecordObject(renderer, "Style map ground");
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Background";
        renderer.sortingOrder = order;
        renderer.drawMode = tile ? SpriteDrawMode.Tiled : SpriteDrawMode.Simple;
        item.localScale = tile ? Vector3.one : new Vector3(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y, 1);
        if (tile)
            renderer.size = size;
        return renderer;
    }

    private static Sprite MakeSprite(string name, int width, int height, Func<float, float, Color> pixel)
    {
        Directory.CreateDirectory(ArtworkFolder);
        string path = ArtworkFolder + "/" + name + ".png";
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color[] colors = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                colors[y * width + x] = pixel((float)x / (width - 1), (float)y / (height - 1));
        texture.SetPixels(colors);
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = name == "DirtRoad" ? height / 5f : 32f;
        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static float Smooth(float from, float to, float value)
    {
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));
    }
}
