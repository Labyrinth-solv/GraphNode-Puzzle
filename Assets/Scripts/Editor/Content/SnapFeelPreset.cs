using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Đặt bộ số snap của web-v2 (đặc tả mục Snap khi thả tay) vào asset cấu hình: preset Legacy, mọi tier của bộ luật
    /// web-v2 (chủ dự án chốt 2026-12-21: giống web, mọi tier chung một bộ số) và bỏ cú trượt lúc nhấc tay.
    /// </summary>
    public static class SnapFeelPreset
    {
        private const string BalancePath = "Assets/Content/Configs/GameplayBalanceConfig.asset";
        private const string WebV2Path = "Assets/Content/Configs/WebV2BalanceConfig.asset";
        private const string InputPath = "Assets/Content/Configs/InputConfig.asset";

        // Prototype/web-v2/game.js: PIN_ON_R, PIN_MAG_R/EXIT/RELEASE, PIN_MAG_PULL, MAG_R, BEND_MAG_EXIT_R,
        // BEND_RELEASE_SNAP_R, MAG_PULL, BEND_SNAP_0(_TARGET), NEEDLE_MAG_R/PULL, READY_LATCH_*
        private const float PinOn = 0.046f, PinMagnet = 0.06f, PinExit = 0.075f, PinRelease = 0.075f, Pull = 0.5f;
        private const float BendMagnet = 0.05f, BendExit = 0.06f, BendRelease = 0.06f, SnapStraight = 0.018f, SnapAtTarget = 0.022f;
        private const float NeedleMagnet = 0.025f, NeedlePull = 0.6f, LatchHold = 0.1f, LatchGrace = 0.15f;

        [MenuItem("GraphNode/Config/Apply Snap Feel Preset")]
        public static void Apply()
        {
            Set(BalancePath, so =>
            {
                so.FindProperty("pinMagnetRadius").floatValue = PinMagnet;
                so.FindProperty("pinMagnetPull").floatValue = Pull;
                so.FindProperty("pinMagnetExitRadius").floatValue = PinExit;
                so.FindProperty("pinReleaseSnapRadius").floatValue = PinRelease;
                so.FindProperty("pinSoftPull").boolValue = true;
                so.FindProperty("bendMagnetRadius").floatValue = BendMagnet;
                so.FindProperty("bendMagnetPull").floatValue = Pull;
                so.FindProperty("bendMagnetExitRadius").floatValue = BendExit;
                so.FindProperty("bendReleaseSnapRadius").floatValue = BendRelease;
                so.FindProperty("bendSoftPull").boolValue = true;
                so.FindProperty("readyLatchMinHoldSeconds").floatValue = LatchHold;
                so.FindProperty("readyLatchGraceSeconds").floatValue = LatchGrace;
            });
            Set(WebV2Path, so =>
            {
                var tiers = so.FindProperty("tiers");
                for (int i = 0; i < tiers.arraySize; i++)
                {
                    var t = tiers.GetArrayElementAtIndex(i);
                    t.FindPropertyRelative("pinOnRadius").floatValue = PinOn;
                    t.FindPropertyRelative("pinMagnetRadius").floatValue = PinMagnet;
                    t.FindPropertyRelative("bendMagnetRadius").floatValue = BendMagnet;
                    t.FindPropertyRelative("magnetPull").floatValue = Pull;
                    t.FindPropertyRelative("needleMagnetRadius").floatValue = NeedleMagnet;
                    t.FindPropertyRelative("needleMagnetPull").floatValue = NeedlePull;
                    t.FindPropertyRelative("snapStraight").floatValue = SnapStraight;
                    t.FindPropertyRelative("snapStraightAtTarget").floatValue = SnapAtTarget;
                    t.FindPropertyRelative("pinMagnetExitRadius").floatValue = PinExit;
                    t.FindPropertyRelative("pinReleaseSnapRadius").floatValue = PinRelease;
                    t.FindPropertyRelative("bendMagnetExitRadius").floatValue = BendExit;
                    t.FindPropertyRelative("bendReleaseSnapRadius").floatValue = BendRelease;
                    t.FindPropertyRelative("pinSoftPull").boolValue = true;
                    t.FindPropertyRelative("bendSoftPull").boolValue = true;
                    t.FindPropertyRelative("readyLatchMinHoldSeconds").floatValue = LatchHold;
                    t.FindPropertyRelative("readyLatchGraceSeconds").floatValue = LatchGrace;
                }
            });
            Set(InputPath, so => so.FindProperty("releaseRewindSeconds").floatValue = 0.08f);
            AssetDatabase.SaveAssets();
            Debug.Log("[SnapFeelPreset] applied");
        }

        private static void Set(string path, System.Action<SerializedObject> edit)
        {
            var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (asset == null)
            {
                Debug.LogError($"[SnapFeelPreset] missing {path}");
                return;
            }
            var so = new SerializedObject(asset);
            edit(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }
    }
}
