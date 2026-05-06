using System;
using UnityEngine;
using DTSGame.Client.Models;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// 网络管理器 - 整合 HTTP API 和 WebSocket 通信
    /// 挂载到场景中的 GameObject 上使用
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        [Header("服务器配置")]
        [SerializeField] private string _serverHost = "localhost";
        [SerializeField] private int _serverPort = 8080;
        [SerializeField] private bool _useSSL = false;

        private GameConfig _config;
        private ApiClient _apiClient;
        private WebSocketClient _webSocketClient;

        // 单例
        private static NetworkManager _instance;
        public static NetworkManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("NetworkManager");
                    _instance = go.AddComponent<NetworkManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        public ApiClient Api => _apiClient;
        public WebSocketClient WebSocket => _webSocketClient;
        public GameConfig Config => _config;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        private void Initialize()
        {
            // 初始化配置
            _config = new GameConfig
            {
                ServerHost = _serverHost,
                ServerPort = _serverPort,
                UseSSL = _useSSL
            };

            // 初始化 API 客户端
            _apiClient = new ApiClient(_config);

            // 初始化 WebSocket 客户端
            _webSocketClient = new WebSocketClient(_config);
            _webSocketClient.SetCoroutineRunner(this);
            RegisterWebSocketEvents();

            Debug.Log("[NetworkManager] Initialized");
        }

        public event Action<SelectRoomData> OnSelectRoomData;
        private void RegisterWebSocketEvents()
        {
            _webSocketClient.OnConnected += () =>
            {
                Debug.Log("[NetworkManager] WebSocket connected");
            };

            _webSocketClient.OnDisconnected += () =>
            {
                Debug.Log("[NetworkManager] WebSocket disconnected");
            };

            _webSocketClient.OnError += (error) =>
            {
                Debug.LogError($"[NetworkManager] WebSocket error: {error}");
            };

            _webSocketClient.OnAuthResult += (data) =>
            {
                Debug.Log($"[NetworkManager] Authenticated. UserID: {data.user_id}");
            };

            _webSocketClient.OnUserAssetUpdate += (balance) =>
            {
                Debug.Log($"[NetworkManager] Balance updated: {balance}");
            };
            _webSocketClient.OnSelectRooom += (data) =>
            {
                Debug.Log($"[NetworkManager] OnSelectRooom: {data}");
                OnSelectRoomData?.Invoke(data);
            };
        }

        private void OnDestroy()
        {
            if (_webSocketClient != null)
            {
                _webSocketClient.Dispose();
            }
        }

        private void OnApplicationQuit()
        {
            if (_webSocketClient != null)
            {
                _webSocketClient.Disconnect();
            }
        }

        // ==================== 公开方法 ====================

        /// <summary>
        /// 使用用户名登录/注册（HTTP）
        /// </summary>
        public async void Login(string username, System.Action<ApiResponse<TokenResponseData>> callback)
        {
            var response = await _apiClient.GenerateToken(username);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 连接到游戏 WebSocket
        /// </summary>
        public void ConnectToGame(string token = null, Action success = null,Action<AuthResultData>  authorFinish =null)
        {
            _webSocketClient.Connect(token ?? GetCurrentToken(),success,authorFinish);
        }

        /// <summary>
        /// 断开游戏 WebSocket
        /// </summary>
        public void DisconnectFromGame()
        {
            _webSocketClient.Disconnect();
        }

        /// <summary>
        /// 加入房间（WebSocket）
        /// </summary>
        public void JoinRoom(int roomId)
        {
            _webSocketClient.JoinRoom(roomId);
        }

        /// <summary>
        /// 投注（WebSocket）
        /// </summary>
        public void PlaceBet(double amount)
        {
            _webSocketClient.PlaceBet(amount);
        }

        /// <summary>
        /// 获取当前用户 Token
        /// </summary>
        private string GetCurrentToken()
        {
            // 从 PlayerPrefs 或内存中获取
            return PlayerPrefs.GetString("auth_token", "");
        }

        /// <summary>
        /// 保存用户 Token
        /// </summary>
        public void SaveToken(string token)
        {
            PlayerPrefs.SetString("auth_token", token);
            PlayerPrefs.Save();
            _apiClient.SetAuthToken(token);
        }

        /// <summary>
        /// 保存管理员 Token
        /// </summary>
        public void SaveAdminToken(string token)
        {
            PlayerPrefs.SetString("admin_token", token);
            PlayerPrefs.Save();
            _apiClient.SetAdminToken(token);
        }

        /// <summary>
        /// 清除所有登录信息
        /// </summary>
        public void ClearAllTokens()
        {
            PlayerPrefs.DeleteKey("auth_token");
            PlayerPrefs.DeleteKey("admin_token");
            PlayerPrefs.Save();
            _apiClient.ClearTokens();
        }
    }
}