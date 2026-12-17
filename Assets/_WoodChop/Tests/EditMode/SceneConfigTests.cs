using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WoodChop.Tests
{
    /// <summary>
    /// Main シーンの参照切れと、設定アセットの不正な値を検出する。
    /// </summary>
    public sealed class SceneConfigTests
    {
        private const string MainScenePath = "Assets/_WoodChop/Scenes/Main.unity";
        private const string ConfigFolder = "Assets/_WoodChop/Config";

        [Test]
        public void MainScene_IsEnabledInBuildSettings()
        {
            bool found = false;
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.path == MainScenePath && scene.enabled)
                {
                    found = true;
                }
            }

            Assert.IsTrue(found, "Main シーンが Build Settings で有効になっていません。");
        }

        [Test]
        public void MainScene_HasNoMissingScripts()
        {
            Scene scene = OpenMain();
            try
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
                    {
                        foreach (Component component in transform.GetComponents<Component>())
                        {
                            Assert.IsNotNull(
                                component,
                                "スクリプトが外れたコンポーネントがあります: " + PathOf(transform));
                        }
                    }
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void MainScene_HasRequiredReferences()
        {
            Scene scene = OpenMain();
            try
            {
                PlayerState playerState = FindInScene<PlayerState>(scene);
                ChopController chop = FindInScene<ChopController>(scene);
                TreeSpawner spawner = FindInScene<TreeSpawner>(scene);
                PlayerProgression progression = FindInScene<PlayerProgression>(scene);

                Assert.IsNotNull(playerState, "PlayerState がシーンにありません。");
                Assert.IsNotNull(chop, "ChopController がシーンにありません。");
                Assert.IsNotNull(spawner, "TreeSpawner がシーンにありません。");
                Assert.IsNotNull(progression, "PlayerProgression がシーンにありません。");

                AssertAssigned(playerState, "config");
                AssertAssigned(chop, "input");
                AssertAssigned(chop, "playerState");
                AssertAssigned(chop, "hud");
                AssertAssigned(chop, "view");
                AssertAssigned(chop, "tool");
                AssertAssigned(chop, "sellPoint");
                AssertAssigned(spawner, "playerState");
                AssertAssigned(progression, "playerState");
                AssertAssigned(progression, "catalog");
                AssertAssigned(progression, "motor");
                AssertAssigned(progression, "chopController");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void MainScene_TreePlacementsMatchZones()
        {
            Scene scene = OpenMain();
            try
            {
                TreeSpawner spawner = FindInScene<TreeSpawner>(scene);
                Assert.IsNotNull(spawner, "TreeSpawner がシーンにありません。");

                SerializedProperty placements = new SerializedObject(spawner).FindProperty("placements");
                Assert.IsNotNull(placements, "TreeSpawner に placements がありません。");
                Assert.AreEqual(30, placements.arraySize, "木は 30 本です（docs/game.md）。");

                int small = 0;
                int medium = 0;
                int large = 0;
                for (int i = 0; i < placements.arraySize; i++)
                {
                    SerializedProperty placement = placements.GetArrayElementAtIndex(i);
                    Assert.IsNotNull(
                        placement.FindPropertyRelative("visual").objectReferenceValue,
                        i + " 番目の木の見た目が未設定です。");

                    int logs = placement.FindPropertyRelative("logs").intValue;
                    if (logs == 10)
                    {
                        small++;
                    }
                    else if (logs == 30)
                    {
                        medium++;
                    }
                    else if (logs == 60)
                    {
                        large++;
                    }
                    else
                    {
                        Assert.Fail(i + " 番目の木のログ量 " + logs + " はゾーンの値（10 / 30 / 60）ではありません。");
                    }
                }

                Assert.AreEqual(12, small, "浜辺（HP 10）は 12 本です。");
                Assert.AreEqual(12, medium, "林（HP 30）は 12 本です。");
                Assert.AreEqual(6, large, "奥（HP 60）は 6 本です。");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [Test]
        public void ConfigAssets_MatchShopRules()
        {
            ShopCatalog[] catalogs = LoadAll<ShopCatalog>();
            Assert.AreEqual(1, catalogs.Length, "ShopCatalog は 1 つだけにします。");
            ShopCatalog catalog = catalogs[0];
            Assert.IsNotNull(catalog.StartingTool, "初期装備が未設定です。");
            Assert.AreEqual(0, catalog.StartingTool.Price, "初期装備の価格は 0 です。");
            Assert.AreEqual(4, catalog.Tools.Length, "道具は 4 種です。");

            for (int i = 0; i < catalog.Tools.Length; i++)
            {
                ToolDefinition tool = catalog.Tools[i];
                Assert.IsNotNull(tool, "道具の参照が空です。");
                Assert.Greater(tool.Damage, 0, tool.name);
                Assert.Greater(tool.Interval, 0f, tool.name);
                Assert.Greater(tool.Range, 0f, tool.name);
                Assert.GreaterOrEqual(tool.Price, 0, tool.name);
                if (tool != catalog.StartingTool)
                {
                    Assert.Greater(tool.Price, 0, tool.name + " は購入価格が必要です。");
                }
            }

            Assert.AreEqual(4, catalog.Abilities.Length, "能力は 4 種です。");
            bool[] seen = new bool[4];
            for (int i = 0; i < catalog.Abilities.Length; i++)
            {
                AbilityDefinition ability = catalog.Abilities[i];
                Assert.IsNotNull(ability, "能力の参照が空です。");
                Assert.IsFalse(string.IsNullOrEmpty(ability.DisplayName), ability.name);
                Assert.Greater(ability.BasePrice, 0, ability.name);
                Assert.Greater(ability.PriceGrowth, 1f, ability.name);
                Assert.Greater(ability.PerLevelValue, 0f, ability.name);
                int kind = (int)ability.Kind;
                Assert.IsTrue(kind >= 0 && kind < seen.Length, ability.name);
                Assert.IsFalse(seen[kind], "能力の種類が重複しています: " + ability.Kind);
                seen[kind] = true;
            }

            EconomyConfig[] economies = LoadAll<EconomyConfig>();
            Assert.AreEqual(1, economies.Length, "EconomyConfig は 1 つだけにします。");
            Assert.Greater(economies[0].LogPrice, 0);
            Assert.Greater(economies[0].InitialCapacity, 0);
        }

        private static Scene OpenMain()
        {
            return EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Additive);
        }

        private static T FindInScene<T>(Scene scene) where T : Component
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                T found = root.GetComponentInChildren<T>(true);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static void AssertAssigned(Object target, string propertyName)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            Assert.IsNotNull(property, target.GetType().Name + " に " + propertyName + " がありません。");
            Assert.IsNotNull(
                property.objectReferenceValue,
                target.GetType().Name + " の " + propertyName + " が未設定です。");
        }

        private static T[] LoadAll<T>() where T : Object
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { ConfigFolder });
            T[] assets = new T[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                assets[i] = AssetDatabase.LoadAssetAtPath<T>(path);
            }

            return assets;
        }

        private static string PathOf(Transform transform)
        {
            string path = transform.name;
            while (transform.parent != null)
            {
                transform = transform.parent;
                path = transform.name + "/" + path;
            }

            return path;
        }
    }
}
