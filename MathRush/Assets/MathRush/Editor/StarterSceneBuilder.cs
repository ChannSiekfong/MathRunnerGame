using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MathRush.Editor
{
    // Leader: creates structure and placeholders only. Never replaces existing scenes.
    public static class StarterSceneBuilder
    {
        private const string SceneFolder = "Assets/MathRush/Scenes";
        private const string MenuPath = SceneFolder + "/MainMenu.unity";
        private const string GamePath = SceneFolder + "/Gameplay.unity";

        [MenuItem("Math Rush/Create Starter Structure")]
        public static void CreateScenes()
        {
            if (File.Exists(MenuPath) || File.Exists(GamePath))
                throw new InvalidOperationException("Starter scenes already exist. Edit them in Unity; this tool never overwrites them.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(SceneFolder);
            AssetDatabase.Refresh();
            CreateMainMenu();
            CreateGameplay();
            SetBuildScenes();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(MenuPath);
            Debug.Log("Math Rush structure created: two scenes, a two-lane track, ten gate pairs, finish and team placeholders. Gameplay is not implemented.");
        }

        public static void SetBuildScenes()
        {
            var scenes = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(MenuPath, true),
                new EditorBuildSettingsScene(GamePath, true)
            };
            foreach (var scene in EditorBuildSettings.scenes)
                if (scene.path != MenuPath && scene.path != GamePath)
                    // Keep Unity's sample file as a reference, outside the starter build.
                    scenes.Add(new EditorBuildSettingsScene(scene.path,
                        scene.path != "Assets/Scenes/SampleScene.unity" && scene.enabled));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        private static void CreateMainMenu()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var ui = Empty("UI - M4");
            ui.gameObject.AddComponent<MainMenuUI>();
            Empty("Title - Math Rush - Placeholder", ui);
            Empty("Start Button - Placeholder", ui);
            Empty("Quit Button - Placeholder", ui);
            Empty("Audio - M4");
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), MenuPath);
        }

        private static void CreateGameplay()
        {
            EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var level = Empty("Level - Leader");
            Cube("Straight Track", level, new Vector3(0f, -0.25f, 66f), new Vector3(4f, 0.5f, 140f));
            Cube("Lane Divider", level, new Vector3(0f, 0.01f, 66f), new Vector3(0.04f, 0.02f, 140f));

            var runner = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            runner.name = "Runner - M2 - Placeholder";
            runner.transform.position = new Vector3(-1f, 1f, 0f);
            runner.transform.localScale = new Vector3(0.6f, 0.8f, 0.6f);
            runner.AddComponent<RunnerMovement>();
            var camera = Camera.main;
            camera.transform.position = new Vector3(0f, 6f, -8f);
            camera.transform.LookAt(new Vector3(0f, 1f, 6f));
            camera.gameObject.AddComponent<FollowCamera>();
            Empty("Run State - M3").gameObject.AddComponent<RunState>();

            for (int number = 1; number <= RunState.GateCount; number++)
            {
                var pair = Empty("GatePair_" + number.ToString("00"), level);
                pair.position = new Vector3(0f, 0f, 12f * number);
                pair.gameObject.AddComponent<GatePair>().SetGateNumber(number);
                GateFrame("Left Gate", pair, -1f);
                GateFrame("Right Gate", pair, 1f);
                Empty("Question Text - Placeholder", pair);
            }

            var finish = Empty("Finish", level);
            finish.position = new Vector3(0f, 0f, 132f);
            finish.gameObject.AddComponent<FinishLine>();
            Cube("Finish Stripe", finish, new Vector3(0f, 0.02f, 0f), new Vector3(4f, 0.04f, 0.5f));
            var ui = Empty("Gameplay UI - M4");
            ui.gameObject.AddComponent<GameplayUI>();
            foreach (string name in new[] { "Question", "Score", "Lives", "Result", "Restart Button", "Main Menu Button" })
                Empty(name + " - Placeholder", ui);
            Empty("Audio - M4");
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), GamePath);
        }

        private static Transform Empty(string name, Transform parent = null)
        {
            var item = new GameObject(name).transform;
            item.SetParent(parent, false);
            return item;
        }

        private static void GateFrame(string name, Transform pair, float x)
        {
            var frame = Empty(name, pair);
            frame.localPosition = new Vector3(x, 0f, 0f);
            Cube("Left Post", frame, new Vector3(-0.85f, 1.2f, 0f), new Vector3(0.12f, 2.4f, 0.12f));
            Cube("Right Post", frame, new Vector3(0.85f, 1.2f, 0f), new Vector3(0.12f, 2.4f, 0.12f));
            Cube("Top", frame, new Vector3(0f, 2.4f, 0f), new Vector3(1.82f, 0.12f, 0.12f));
            Empty("Answer Text - Placeholder", frame);
        }

        private static void Cube(string name, Transform parent, Vector3 localPosition, Vector3 scale)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = localPosition;
            cube.transform.localScale = scale;
        }
    }
}
