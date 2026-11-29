using UnityEditor;
using UnityEditor.SceneManagement;

namespace Game.Client.Editor
{
    /// <summary>Opens the skill preview tool scene (Scenes/SkillPreview.unity, <see cref="Game.Client.Battle.SkillPreviewController"/>) and enters Play mode.</summary>
    public static class SkillPreviewMenu
    {
        public const string ScenePath = ProjectSetup.SceneDir + "/SkillPreview.unity";

        [MenuItem("GameProto/Skill Preview (xem diễn chiêu)")]
        public static void Open()
        {
            if (EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.isPlaying = true;
        }
    }
}
