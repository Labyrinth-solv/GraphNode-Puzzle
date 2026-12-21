using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GraphNode.Editor.Validation
{
    /// <summary>
    /// Nối <see cref="ReferenceValidator"/> vào hai chốt: sắp vào Play Mode (log lỗi rõ ràng, không chặn vì Play Mode là chỗ
    /// chủ dự án thử) và trước build (làm hỏng build, theo mẫu McpReleaseGuard).
    /// </summary>
    [InitializeOnLoad]
    public static class ReferenceValidatorPlayHook
    {
        static ReferenceValidatorPlayHook() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            // chỉ scene đang mở: mở thêm scene ngay lúc chuyển sang Play Mode là không an toàn
            var issues = ReferenceValidator.Run(ReferenceValidator.ScenePolicy.LoadedOnly);
            if (issues.Count > 0) Debug.LogError(ReferenceValidator.Format(issues));
        }
    }

    public sealed class ReferenceValidatorBuildGuard : IPreprocessBuildWithReport
    {
        public int callbackOrder => -10;

        public void OnPreprocessBuild(BuildReport report)
        {
            var issues = ReferenceValidator.Run(ReferenceValidator.ScenePolicy.BuildScenes);
            if (issues.Count == 0) return;
            throw new BuildFailedException(ReferenceValidator.Format(issues.ToList()));
        }
    }
}
