using System;
using UnityEngine;

namespace TaigaSurvival.Core
{
    public enum NetworkMode
    {
        OfflineSingleplayer,
        HostPrivateSession,
        JoinPrivateSession,
        DedicatedOnline
    }

    public class NetworkSessionManager : MonoBehaviour
    {
        public static NetworkSessionManager Instance { get; private set; }

        [SerializeField] private bool autoPersist = true;
        [SerializeField] private string defaultJoinCode = "TAIGA-001";

        public NetworkMode CurrentMode { get; private set; } = NetworkMode.OfflineSingleplayer;
        public string JoinCode { get; private set; }
        public bool IsConnected { get; private set; }

        public event Action<NetworkMode> NetworkModeChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            JoinCode = defaultJoinCode;
            if (autoPersist)
                DontDestroyOnLoad(gameObject);
        }

        public void StartOffline()
        {
            CurrentMode = NetworkMode.OfflineSingleplayer;
            IsConnected = false;
            NetworkModeChanged?.Invoke(CurrentMode);
        }

        public void HostSession(string joinCode)
        {
            CurrentMode = NetworkMode.HostPrivateSession;
            JoinCode = string.IsNullOrWhiteSpace(joinCode) ? defaultJoinCode : joinCode.ToUpperInvariant();
            IsConnected = true;
            NetworkModeChanged?.Invoke(CurrentMode);
        }

        public void JoinSession(string joinCode)
        {
            CurrentMode = NetworkMode.JoinPrivateSession;
            JoinCode = string.IsNullOrWhiteSpace(joinCode) ? defaultJoinCode : joinCode.ToUpperInvariant();
            IsConnected = true;
            NetworkModeChanged?.Invoke(CurrentMode);
        }

        public void ConnectDedicated(string serverAddress)
        {
            CurrentMode = NetworkMode.DedicatedOnline;
            JoinCode = string.IsNullOrWhiteSpace(serverAddress) ? "DEDICATED" : serverAddress;
            IsConnected = true;
            NetworkModeChanged?.Invoke(CurrentMode);
        }

        public void Disconnect()
        {
            IsConnected = false;
            CurrentMode = NetworkMode.OfflineSingleplayer;
            NetworkModeChanged?.Invoke(CurrentMode);
        }
    }
}
