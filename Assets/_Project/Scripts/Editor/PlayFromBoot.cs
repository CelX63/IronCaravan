using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Game.EditorTools
{
    [InitializeOnLoad]
    public static class PlayFromBoot
    {
        private const string SceneFolder = "Assets/_Project/Scenes/";

        static PlayFromBoot()
        {
            EditorSceneManager.activeSceneChangedInEditMode += ChooseStartScene;
            EditorApplication.delayCall += ChooseForOpenScene;
        }

        private static void ChooseForOpenScene() => ChooseStartScene(default, SceneManager.GetActiveScene());

        private static void ChooseStartScene(Scene _, Scene current)
        {
            bool isGameScene = current.path.StartsWith(SceneFolder, System.StringComparison.Ordinal);
            EditorSceneManager.playModeStartScene = isGameScene
                ? AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneFolder + "Boot.unity")
                : null;
        }
    }
}
