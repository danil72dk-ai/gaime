using UnityEngine;

namespace TaigaSurvival.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Android Performance")]
        [SerializeField] private int targetFrameRate = 30;
        [SerializeField] private bool enableVSync = false;

        [Header("Persistent Systems")]
        [SerializeField] private GameSettings gameSettingsPrefab;
        [SerializeField] private NetworkSessionManager networkSessionManagerPrefab;
        [SerializeField] private SceneFlowController sceneFlowControllerPrefab;

        private void Awake()
        {
            QualitySettings.vSyncCount = enableVSync ? 1 : 0;
            Application.targetFrameRate = targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            EnsurePersistentSingleton(GameSettings.Instance, gameSettingsPrefab);
            EnsurePersistentSingleton(NetworkSessionManager.Instance, networkSessionManagerPrefab);
            EnsurePersistentSingleton(FindFirstObjectByType<SceneFlowController>(), sceneFlowControllerPrefab);
        }

        private static void EnsurePersistentSingleton<T>(T instance, T prefab) where T : Component
        {
            if (instance != null || prefab == null) return;
            Instantiate(prefab);
        }
    }
}
