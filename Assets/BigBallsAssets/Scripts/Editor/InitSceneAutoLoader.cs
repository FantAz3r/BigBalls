using UnityEditor;
using UnityEditor.SceneManagement;

namespace Assets.BigBallsAssets.Scripts.Editor
{
    [InitializeOnLoad]
    public static class InitSceneAutoLoader
    {
        private const int InitSceneIndex = 0;

        private const string MenuPath = "PlayFromInit/Enabled";
        private const string PlayFromInitSceneKey = nameof(PlayFromInitSceneKey);

        static InitSceneAutoLoader()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [MenuItem(MenuPath)]
        private static void Toggle()
        {
            bool isEnabled = EditorPrefs.GetBool(PlayFromInitSceneKey);
            EditorPrefs.SetBool(PlayFromInitSceneKey, isEnabled == false);
        }

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, EditorPrefs.GetBool(PlayFromInitSceneKey));

            return true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode)
            {
                return;
            }

            if (EditorPrefs.GetBool(PlayFromInitSceneKey) == false)
            {
                EditorSceneManager.playModeStartScene = null;

                return;
            }

            if (EditorBuildSettings.scenes.Length <= 0)
            {
                return;
            }

            EditorSceneManager.playModeStartScene = AssetDatabase
                .LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes[InitSceneIndex].path);
        }
    }
}
