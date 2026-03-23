using UnityEngine;
using UnityEngine.UI;
using TaigaSurvival.Core;

namespace TaigaSurvival.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private SceneFlowController sceneFlowController;
        [SerializeField] private NetworkSessionManager networkSessionManager;

        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject networkPanel;

        [Header("Network UI")]
        [SerializeField] private InputField joinCodeField;
        [SerializeField] private Text connectionStateLabel;

        private void Start()
        {
            OpenMainPanel();
            RefreshConnectionState();
        }

        public void StartSinglePlayer()
        {
            if (networkSessionManager != null)
                networkSessionManager.StartOffline();

            sceneFlowController?.LoadGameplay();
        }

        public void HostPrivateGame()
        {
            if (networkSessionManager != null)
                networkSessionManager.HostSession(joinCodeField != null ? joinCodeField.text : string.Empty);

            RefreshConnectionState();
            sceneFlowController?.LoadGameplay();
        }

        public void JoinPrivateGame()
        {
            if (networkSessionManager != null)
                networkSessionManager.JoinSession(joinCodeField != null ? joinCodeField.text : string.Empty);

            RefreshConnectionState();
            sceneFlowController?.LoadGameplay();
        }

        public void ConnectDedicatedServer()
        {
            if (networkSessionManager != null)
                networkSessionManager.ConnectDedicated(joinCodeField != null ? joinCodeField.text : string.Empty);

            RefreshConnectionState();
            sceneFlowController?.LoadGameplay();
        }

        public void OpenMainPanel()
        {
            SetPanelState(mainPanel, true);
            SetPanelState(settingsPanel, false);
            SetPanelState(networkPanel, false);
        }

        public void OpenSettingsPanel()
        {
            SetPanelState(mainPanel, false);
            SetPanelState(settingsPanel, true);
            SetPanelState(networkPanel, false);
        }

        public void OpenNetworkPanel()
        {
            SetPanelState(mainPanel, false);
            SetPanelState(settingsPanel, false);
            SetPanelState(networkPanel, true);
            RefreshConnectionState();
        }

        public void QuitGame() => sceneFlowController?.QuitGame();

        private void RefreshConnectionState()
        {
            if (connectionStateLabel == null || networkSessionManager == null) return;
            connectionStateLabel.text = $"Mode: {networkSessionManager.CurrentMode}\nConnected: {networkSessionManager.IsConnected}\nCode: {networkSessionManager.JoinCode}";
        }

        private static void SetPanelState(GameObject panel, bool state)
        {
            if (panel != null)
                panel.SetActive(state);
        }
    }
}
