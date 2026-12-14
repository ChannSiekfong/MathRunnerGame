using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MathRush.Editor
{
    public static class RunningEnvironmentBuilder
    {
        const string ScenePath = "Assets/MathRush/Scenes/Gameplay.unity";
        const string PrefabRoot = "Assets/Skyden_Games/Low Poly Environment/Prefabs/";
        const string EnvironmentName = "Environment Dressing - M1";
        const string CliffSceneryName = "Cliff Scenery - M1";
        const float CourseStart = -5f;
        const float CourseLength = 140f;
        const float RoadSurfaceY = 0.015f;

        [MenuItem("Math Rush/Build 3D Running Environment")]
        public static void Build()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            GameObject level = GameObject.Find("Level - Leader");
            if (level == null) level = GameObject.Find("Level");
            if (level == null) throw new System.InvalidOperationException("Level - Leader was not found in Gameplay.");

            Transform existing = level.transform.Find(EnvironmentName);
            if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);

            Transform previousDressing = level.transform.Find("W");
            if (previousDressing == null) previousDressing = level.transform.Find("w");
            if (previousDressing != null && previousDressing.Find("Road 1 ") != null)
                Undo.DestroyObjectImmediate(previousDressing.gameObject);

            Transform laneDivider = level.transform.Find("Lane Divider");
            if (laneDivider != null)
            {
                Vector3 dividerPosition = laneDivider.localPosition;
                dividerPosition.y = RoadSurfaceY + 0.055f;
                laneDivider.localPosition = dividerPosition;
            }

            var dressing = new GameObject(EnvironmentName);
            Undo.RegisterCreatedObjectUndo(dressing, "Build 3D Running Environment");
            dressing.transform.SetParent(level.transform, false);

            UpgradeEnvironmentMaterials();
            RemoveGeneratedVergeMaterials();
            AddTerrainSurface(dressing.transform, scene);
            AddRoadSurface(dressing.transform, scene);
            AddTrees(dressing.transform, scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Built the running environment from the supplied low-poly prefabs.");
        }

        [MenuItem("Math Rush/Add Waterfall and Cliff Scenery")]
        public static void BuildCliffScenery()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }

            GameObject level = GameObject.Find("Level - Leader");
            if (level == null) level = GameObject.Find("Level");
            if (level == null) throw new System.InvalidOperationException("The level object was not found in Gameplay.");

            Transform cliff = level.transform.Find(EnvironmentName + "/Cliff 1");
            if (cliff == null) throw new System.InvalidOperationException("The supplied Cliff 1 terrain was not found.");

            Transform previous = level.transform.Find(CliffSceneryName);
            if (previous != null) Undo.DestroyObjectImmediate(previous.gameObject);

            Bounds cliffBounds = RenderBounds(cliff.gameObject);
            float grassTop = cliffBounds.max.y;
            float cliffBase = cliffBounds.min.y;
            float waterfallZ = CourseStart + CourseLength * 0.25f;
            float waterfallX = cliffBounds.min.x + 4.8f;
            float poolX = cliffBounds.min.x + 2.5f;
            float poolSurfaceY = cliffBase + 0.15f;

            var scenery = new GameObject(CliffSceneryName);
            Undo.RegisterCreatedObjectUndo(scenery, "Add Waterfall and Cliff Scenery");
            scenery.transform.SetParent(level.transform, false);

            UpgradeEnvironmentMaterials();

            PlaceCenteredAtY(Load("Water Fall"), scenery.transform, scene,
                new Vector3(waterfallX, 0f, waterfallZ), grassTop, Vector3.one * 0.55f, 90f, true).name = "Water Fall - Cliff Edge";
            PlaceCenteredAtY(Load("Lake"), scenery.transform, scene,
                new Vector3(poolX, 0f, waterfallZ), poolSurfaceY, Vector3.one * 0.35f, 0f, true).name = "Lake - Waterfall Pool";

            float houseScale = 0.65f;
            PlaceCenteredAtY(Load("House 1 "), scenery.transform, scene,
                new Vector3(cliffBounds.min.x + 13f, 0f, CourseStart + CourseLength * 0.38f),
                grassTop, Vector3.one * houseScale, 12f, false).name = "House 1 - Cliff";
            PlaceCenteredAtY(Load("House 3 "), scenery.transform, scene,
                new Vector3(cliffBounds.max.x - 16f, 0f, CourseStart + CourseLength * 0.58f),
                grassTop, Vector3.one * houseScale, -18f, false).name = "House 3 - Cliff";
            PlaceCenteredAtY(Load("Water Well"), scenery.transform, scene,
                new Vector3(8f, 0f, CourseStart + CourseLength * 0.38f),
                grassTop, Vector3.one * 0.75f, 0f, false).name = "Water Well - Cliff";

            GameObject rock = Load("Rock 1 ");
            PlaceCenteredAtY(rock, scenery.transform, scene,
                new Vector3(cliffBounds.min.x - 5.5f, 0f, waterfallZ - 10f),
                poolSurfaceY - 0.35f, Vector3.one * 0.55f, -12f, false).name = "Rock 1 - Pool Left";
            PlaceCenteredAtY(Load("Rock 3 "), scenery.transform, scene,
                new Vector3(cliffBounds.min.x - 5.5f, 0f, waterfallZ + 10f),
                poolSurfaceY - 0.35f, Vector3.one * 0.5f, 16f, false).name = "Rock 3 - Pool Right";

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Added the supplied waterfall, lake, houses, well, and rocks to the cliff.");
        }

        static void UpgradeEnvironmentMaterials()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null) throw new System.InvalidOperationException("The URP/Lit shader is unavailable.");

            foreach (string path in new[]
                     {
                         "Assets/Skyden_Games/Low Poly Environment/Textures/Colors_Mat.mat",
                         "Assets/Skyden_Games/Low Poly Environment/Textures/Colors Water_Mat.mat"
                     })
            {
                Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null) throw new System.InvalidOperationException("Missing supplied material: " + path);
                if (material.shader == lit) continue;

                Texture baseMap = material.GetTexture("_BaseMap");
                if (baseMap == null) baseMap = material.GetTexture("_MainTex");
                Color baseColor = material.HasProperty("_BaseColor")
                    ? material.GetColor("_BaseColor")
                    : material.GetColor("_Color");
                float smoothness = material.HasProperty("_Smoothness")
                    ? material.GetFloat("_Smoothness")
                    : material.GetFloat("_Glossiness");
                float metallic = material.GetFloat("_Metallic");

                material.shader = lit;
                material.SetTexture("_BaseMap", baseMap);
                material.SetColor("_BaseColor", baseColor);
                material.SetFloat("_Smoothness", smoothness);
                material.SetFloat("_Metallic", metallic);
                EditorUtility.SetDirty(material);
            }
            AssetDatabase.SaveAssets();
        }

        static GameObject Load(string fileName)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabRoot + fileName + ".prefab");
            if (prefab == null) throw new System.InvalidOperationException("Missing supplied prefab: " + fileName);
            return prefab;
        }

        static Bounds Measure(GameObject prefab)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(prefab));
            try
            {
                Renderer[] renderers = contents.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) return new Bounds(Vector3.zero, Vector3.one);
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
                return bounds;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }

        static GameObject Place(GameObject prefab, Transform parent, Scene scene, Vector3 position, Vector3 scale, float yaw)
        {
            GameObject instance = PrefabUtility.InstantiatePrefab(prefab, scene) as GameObject;
            if (instance == null) throw new System.InvalidOperationException("Could not instantiate prefab: " + prefab.name);
            instance.transform.SetParent(parent, false);
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            instance.transform.localScale = scale;
            return instance;
        }

        static GameObject Place(GameObject prefab, Transform parent, Scene scene, Vector3 position, float uniformScale, float yaw)
        {
            return Place(prefab, parent, scene, position, Vector3.one * uniformScale, yaw);
        }

        static Bounds RenderBounds(GameObject instance)
        {
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return new Bounds(instance.transform.position, Vector3.one);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        static GameObject PlaceCenteredAtY(GameObject prefab, Transform parent, Scene scene,
            Vector3 center, float surfaceY, Vector3 scale, float yaw, bool alignTop)
        {
            Bounds bounds = Measure(prefab);
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 rotatedCenter = rotation * Vector3.Scale(bounds.center, scale);
            float sourceY = alignTop ? bounds.max.y : bounds.min.y;
            Vector3 position = new Vector3(center.x - rotatedCenter.x,
                surfaceY - sourceY * scale.y,
                center.z - rotatedCenter.z);
            return Place(prefab, parent, scene, position, scale, yaw);
        }

        static void RemoveGeneratedVergeMaterials()
        {
            AssetDatabase.DeleteAsset("Assets/MathRush/Environment Materials/Verge Dirt.mat");
            AssetDatabase.DeleteAsset("Assets/MathRush/Environment Materials/Verge Grass.mat");
        }

        static void AddTerrainSurface(Transform parent, Scene scene)
        {
            GameObject prefab = Load("Cliff 1");
            Bounds bounds = Measure(prefab);
            Vector3 scale = new Vector3(22f / bounds.size.x, 1f, (CourseLength + 8f) / bounds.size.z);
            Vector3 scaledCenter = Vector3.Scale(bounds.center, scale);
            float centerZ = CourseStart + CourseLength * 0.5f;
            Vector3 position = new Vector3(-scaledCenter.x, RoadSurfaceY - bounds.max.y * scale.y,
                centerZ - scaledCenter.z);
            Place(prefab, parent, scene, position, scale, 0f);
        }

        static void AddRoadSurface(Transform parent, Scene scene)
        {
            GameObject prefab = Load("Road 1 ");
            Bounds bounds = Measure(prefab);
            bool xIsLong = bounds.size.x > bounds.size.z;
            float yaw = xIsLong ? 90f : 0f;
            Vector3 scale = xIsLong
                ? new Vector3(CourseLength / bounds.size.x, 1f, 4.05f / bounds.size.z)
                : new Vector3(4.05f / bounds.size.x, 1f, CourseLength / bounds.size.z);
            Vector3 scaledCenter = Vector3.Scale(bounds.center, scale);
            Vector3 rotatedCenter = Quaternion.Euler(0f, yaw, 0f) * scaledCenter;
            float centerZ = CourseStart + CourseLength * 0.5f;
            Vector3 position = new Vector3(-rotatedCenter.x,
                RoadSurfaceY + 0.025f - bounds.max.y * scale.y,
                centerZ - rotatedCenter.z);
            Place(prefab, parent, scene, position, scale, yaw);
        }

        static void AddTrees(Transform parent, Scene scene)
        {
            GameObject treeA = Load("Tree 1 ");
            GameObject treeB = Load("Tree 2 ");
            Bounds boundsA = Measure(treeA);
            Bounds boundsB = Measure(treeB);
            float yA = RoadSurfaceY - boundsA.min.y;
            float yB = RoadSurfaceY - boundsB.min.y;

            for (int i = 0; i < 6; i++)
            {
                float z = 12f + i * 24f;
                GameObject prefab = i % 2 == 0 ? treeA : treeB;
                float y = i % 2 == 0 ? yA : yB;
                foreach (float side in new[] { -1f, 1f })
                {
                    float x = side * 7.6f;
                    Place(prefab, parent, scene, new Vector3(x, y, z), 1f, (i % 2) * 18f);
                }
            }
        }
    }
}
