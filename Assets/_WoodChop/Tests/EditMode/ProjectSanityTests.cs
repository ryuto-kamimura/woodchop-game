using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace WoodChop.Tests
{
    /// <summary>
    /// プロジェクトの土台が壊れていないかを確認する最小テスト。
    /// AI が環境を変更したときの安全網として機能する。
    /// </summary>
    public class ProjectSanityTests
    {
        [Test]
        public void RenderPipeline_IsConfigured()
        {
            Assert.That(
                GraphicsSettings.currentRenderPipeline,
                Is.Not.Null,
                "URP の Render Pipeline Asset が Graphics Settings に設定されていません。");
        }

        [Test]
        public void AtLeastOneScene_ExistsInAssets()
        {
            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets" });

            Assert.That(guids, Is.Not.Empty, "Assets 配下にシーンが 1 つもありません。");
        }

        [Test]
        public void EnterPlayModeOptions_StayAtEditorDefault()
        {
            Assert.That(
                EditorSettings.enterPlayModeOptionsEnabled,
                Is.False,
                "Enter Play Mode Options は Unity の初期状態（オフ）のままにします。");
        }
    }
}
