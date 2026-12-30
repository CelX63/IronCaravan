using System.Collections;
using Game.Simulation;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    public sealed class SceneFlow : MonoBehaviour
    {
        [SerializeField] private BalanceDefinition balance;
        [SerializeField] private FadeView fade;
        [SerializeField] private GameObject[] menuObjects;

        private Expedition _expedition;
        private IGameScene _current;
        private Scene _scene;

        private void OnEnable() => SceneManager.sceneLoaded += BeginScene;

        private void Start() => StartCoroutine(fade.Lighten());

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= BeginScene;
            Leave();
        }

        public void StartExpedition()
        {
            _expedition = balance.CreateExpedition();
            StartCoroutine(MoveTo(SceneNames.Station));
        }

        private IEnumerator MoveTo(string sceneName)
        {
            yield return fade.Darken();
            HideMenu();
            if (_scene.isLoaded)
                yield return SceneManager.UnloadSceneAsync(_scene);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            yield return fade.Lighten();
        }

        private void HideMenu()
        {
            foreach (GameObject menuObject in menuObjects)
                menuObject.SetActive(false);
        }

        private void BeginScene(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Additive)
                return;
            _scene = scene;
            SceneManager.SetActiveScene(scene);
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.TryGetComponent(out _current))
                    break;
            _current.Begin(_expedition);
            _current.Finished += OpenNextScene;
        }

        private void OpenNextScene()
        {
            Leave();
            StartCoroutine(MoveTo(_scene.name == SceneNames.Station ? SceneNames.World : SceneNames.Station));
        }

        private void Leave()
        {
            if (_current != null)
                _current.Finished -= OpenNextScene;
            _current = null;
        }
    }
}
