using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using DTSGame.Client.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// WebSocket 客户端 - 对接游戏实时通信
    /// 使用 NativeWebSocket（基于 System.Net.WebSockets）实现
    /// </summary>
    public class WebSocketClient : IDisposable
    {
        private readonly GameConfig _config;
        private NativeWebSocket _nativeWebSocket;
        private string _token;
        private bool _isConnected;
        private bool _isAuthenticated;
        private Coroutine _heartbeatCoroutine;
        private Coroutine _reconnectCoroutine;
        private int _reconnectAttempts;
        private MonoBehaviour _coroutineRunner;

        // 事件回调
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<string> OnError;
        public event Action<AuthResultData> OnAuthResult;
        public event Action<GameInfoData> OnGameInfo;
        public event Action<GameStartData> OnGameStart;
        public event Action<PreparePhaseStartData> OnPreparePhaseStart;
        public event Action<KillResultData> OnKillResult;
        public event Action<WinResultData> OnWinResult;
        public event Action<LoseResultData> OnLoseResult;
        public event Action<BetResultData> OnBetResult;
        public event Action<double> OnUserAssetUpdate;
        public event Action<EndResultData> OnGameEnd;
        public event Action<List<GameModeData>> OnGameModeInfo;

        // 房间管理事件
        public event Action<RoomInfoData> OnRoomInfo;
        public event Action<RoomUpdatedData> OnRoomUpdated;
        public event Action<BetPlacedData> OnBetPlaced;
        public event Action<BettingStoppedData> OnBettingStopped;

        public bool IsConnected => _isConnected;
        public bool IsAuthenticated => _isAuthenticated;

        public WebSocketClient(GameConfig config)
        {
            _config = config;
        }

        /// <summary>
        /// 设置协程运行器（需要传入 MonoBehaviour 来启动协程）
        /// </summary>
        public void SetCoroutineRunner(MonoBehaviour runner)
        {
            _coroutineRunner = runner;
        }

        /// <summary>
        /// 连接到 WebSocket 服务器
        /// </summary>
        public void Connect(string token = null)
        {
            if (_isConnected) return;

            _token = token ?? _token;
            _reconnectAttempts = 0;

            string wsUrl = _config.WebSocketUrl;
            if (!string.IsNullOrEmpty(_token))
            {
                wsUrl += $"?token={Uri.EscapeDataString(_token)}";
            }

            Debug.Log($"[WebSocketClient] Connecting to {wsUrl}");

            _nativeWebSocket = new NativeWebSocket(wsUrl);
            RegisterNativeEvents();
            _nativeWebSocket.Connect();
        }

        /// <summary>
        /// 注册 NativeWebSocket 事件
        /// </summary>
        private void RegisterNativeEvents()
        {
            _nativeWebSocket.OnOpen += () =>
            {
                _isConnected = true;
                Debug.Log("[WebSocketClient] Connected successfully");
                OnConnected?.Invoke();

                // 如果有 token，自动认证
                if (!string.IsNullOrEmpty(_token))
                {
                    SendAuth(_token);
                }

                // 启动心跳
                StartHeartbeat();
            };

            _nativeWebSocket.OnMessage += (data) =>
            {
                ProcessReceivedData(data);
            };

            _nativeWebSocket.OnError += (error) =>
            {
                Debug.LogError($"[WebSocketClient] Error: {error}");
                OnError?.Invoke(error);
                HandleReconnect();
            };

            _nativeWebSocket.OnClose += (code) =>
            {
                Debug.Log($"[WebSocketClient] Closed with code: {code}");
                _isConnected = false;
                _isAuthenticated = false;
                StopHeartbeat();
                OnDisconnected?.Invoke();
                HandleReconnect();
            };
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            StopHeartbeat();
            StopReconnect();

            _isConnected = false;
            _isAuthenticated = false;

            if (_nativeWebSocket != null)
            {
                _nativeWebSocket.Close();
                _nativeWebSocket = null;
            }

            OnDisconnected?.Invoke();
            Debug.Log("[WebSocketClient] Disconnected");
        }

        /// <summary>
        /// 发送认证消息
        /// </summary>
        public void SendAuth(string token)
        {
            if (!_isConnected) return;

            var msg = new ClientAuthMessage { token = token };
            SendMessage(msg);
        }

        /// <summary>
        /// 请求游戏信息
        /// </summary>
        public void RequestGameInfo()
        {
            if (!_isConnected || !_isAuthenticated) return;

            var msg = new ClientGameMessage();
            SendMessage(msg);
        }

        /// <summary>
        /// 连接游戏
        /// </summary>
        public void ConnectGame()
        {
            if (!_isConnected || !_isAuthenticated) return;

            var msg = new ClientConnectMessage();
            SendMessage(msg);
        }

        /// <summary>
        /// 选择房间
        /// </summary>
        public void JoinRoom(int roomId)
        {
            if (!_isConnected || !_isAuthenticated) return;
            if (roomId < 1 || roomId > 8)
            {
                Debug.LogError("[WebSocketClient] Invalid room ID. Must be 1-8.");
                return;
            }

            var msg = new ClientRoomMessage { roomId = roomId };
            SendMessage(msg);
        }

        /// <summary>
        /// 投注
        /// </summary>
        public void PlaceBet(double amount)
        {
            if (!_isConnected || !_isAuthenticated) return;
            if (amount <= 0)
            {
                Debug.LogError("[WebSocketClient] Invalid bet amount.");
                return;
            }

            var msg = new ClientBetMessage { betAmount = amount };
            SendMessage(msg);
        }

        /// <summary>
        /// 发送心跳
        /// </summary>
        public void SendHeartbeat()
        {
            if (!_isConnected) return;

            var msg = new ClientHeartMessage();
            SendMessage(msg);
        }

        /// <summary>
        /// 发送通用消息
        /// </summary>
        private void SendMessage(object message)
        {
            try
            {
                string json = JsonUtility.ToJson(message);
                Debug.Log($"[WebSocketClient] Sending: {json}");
                _nativeWebSocket?.Send(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[WebSocketClient] Send error: {e.Message}");
            }
        }

        /// <summary>
        /// 处理接收到的消息
        /// 
        /// 服务器发送的 JSON 格式：{"code":3001,"data":{"user_id":1}}
        /// 或：{"code":3071,"data":100.5}
        /// 
        /// JsonUtility 无法将 JSON 对象映射到 string 字段，
        /// 所以这里手动提取 "data" 字段的原始 JSON 字符串。
        /// </summary>
        public void ProcessReceivedData(byte[] data)
        {
            string json = Encoding.UTF8.GetString(data);
            Debug.Log($"[WebSocketClient] Received: {json}");

            // try
            // {
                // 先解析 code
                var message = JsonConvert.DeserializeObject<WSMessage>(json);
                if (message == null) return;
                HandleServerMessage(message.code, message.data);
            // }
            // catch (Exception e)
            // {
            //     Debug.LogError($"[WebSocketClient] Parse error: {e.Message}");
            // }
        }

       

        /// <summary>
        /// 处理服务器消息
        /// </summary>
        private void HandleServerMessage(int code, JObject json)
        {
            string data = json.ToString();
            Debug.Log($"[WebSocketClient] Handle message code={code}");

            switch (code)
            {
                case ServerMessageCode.AuthResult:
                    AuthResultData authData = JsonConvert.DeserializeObject<AuthResultData>(data);
                    _isAuthenticated = true;
                    OnAuthResult?.Invoke(authData);
                    break;

                case ServerMessageCode.GameResult:
                    // 游戏模式列表需要特殊处理，因为 JsonUtility 不支持直接解析 List<T>
                    // 这里使用包装方式
                    var gameData = JsonConvert.DeserializeObject<GameModeListWrapper>(data);
                    if (gameData?.list != null)
                    {
                        OnGameModeInfo?.Invoke(gameData.list);
                    }
                    break;

                case ServerMessageCode.PreparePhaseStart:
                    var prepareData = JsonConvert.DeserializeObject<PreparePhaseStartData>(data);
                    OnPreparePhaseStart?.Invoke(prepareData);
                    break;

                case ServerMessageCode.StartResult:
                    var startData = JsonConvert.DeserializeObject<GameStartData>(data);
                    OnGameStart?.Invoke(startData);
                    break;

                case ServerMessageCode.SysSendResult:
                    var infoData = JsonConvert.DeserializeObject<GameInfoData>(data);
                    OnGameInfo?.Invoke(infoData);
                    break;

                case ServerMessageCode.BetResult:
                    var betData = JsonConvert.DeserializeObject<BetResultData>(data);
                    OnBetResult?.Invoke(betData);
                    break;

                case ServerMessageCode.KillResult:
                    var killData = JsonConvert.DeserializeObject<KillResultData>(data);
                    OnKillResult?.Invoke(killData);
                    break;

                case ServerMessageCode.WinResult:
                    var winData = JsonConvert.DeserializeObject<WinResultData>(data);
                    OnWinResult?.Invoke(winData);
                    break;

                case ServerMessageCode.LoseResult:
                    var loseData = JsonConvert.DeserializeObject<LoseResultData>(data);
                    OnLoseResult?.Invoke(loseData);
                    break;

                case ServerMessageCode.EndResult:
                    var endData = JsonConvert.DeserializeObject<EndResultData>(data);
                    OnGameEnd?.Invoke(endData);
                    break;

                case ServerMessageCode.UserAssetMessage:
                    if (double.TryParse(data, out double balance))
                    {
                        OnUserAssetUpdate?.Invoke(balance);
                    }
                    break;

                // 房间管理消息
                case ServerMessageCode.RoomInfo:
                    var roomInfoData = JsonConvert.DeserializeObject<RoomInfoData>(data);
                    OnRoomInfo?.Invoke(roomInfoData);
                    break;

                case ServerMessageCode.RoomUpdated:
                    var roomUpdatedData = JsonConvert.DeserializeObject<RoomUpdatedData>(data);
                    OnRoomUpdated?.Invoke(roomUpdatedData);
                    break;

                case ServerMessageCode.BetPlaced:
                    var betPlacedData = JsonConvert.DeserializeObject<BetPlacedData>(data);
                    OnBetPlaced?.Invoke(betPlacedData);
                    break;

                case ServerMessageCode.BettingStopped:
                    var bettingStoppedData = JsonConvert.DeserializeObject<BettingStoppedData>(data);
                    OnBettingStopped?.Invoke(bettingStoppedData);
                    break;

                default:
                    Debug.Log($"[WebSocketClient] Unhandled message code: {code}");
                    break;
            }
        }

        /// <summary>
        /// 启动心跳协程
        /// </summary>
        private void StartHeartbeat()
        {
            StopHeartbeat();
            if (_coroutineRunner != null && _coroutineRunner.isActiveAndEnabled)
            {
                _heartbeatCoroutine = _coroutineRunner.StartCoroutine(HeartbeatCoroutine());
            }
        }

        /// <summary>
        /// 停止心跳协程
        /// </summary>
        private void StopHeartbeat()
        {
            if (_heartbeatCoroutine != null && _coroutineRunner != null)
            {
                _coroutineRunner.StopCoroutine(_heartbeatCoroutine);
                _heartbeatCoroutine = null;
            }
        }

        /// <summary>
        /// 心跳协程
        /// </summary>
        private IEnumerator HeartbeatCoroutine()
        {
            while (_isConnected)
            {
                yield return new WaitForSeconds(_config.HeartbeatInterval);
                if (_isConnected)
                {
                    SendHeartbeat();
                }
            }
        }

        /// <summary>
        /// 处理重连
        /// </summary>
        private void HandleReconnect()
        {
            if (!_config.AutoReconnect) return;
            if (_reconnectAttempts >= _config.MaxReconnectAttempts)
            {
                Debug.LogWarning("[WebSocketClient] Max reconnect attempts reached");
                return;
            }

            _reconnectAttempts++;
            Debug.Log($"[WebSocketClient] Reconnecting... Attempt {_reconnectAttempts}/{_config.MaxReconnectAttempts}");

            if (_coroutineRunner != null && _coroutineRunner.isActiveAndEnabled)
            {
                _reconnectCoroutine = _coroutineRunner.StartCoroutine(ReconnectCoroutine());
            }
        }

        /// <summary>
        /// 重连协程
        /// </summary>
        private IEnumerator ReconnectCoroutine()
        {
            yield return new WaitForSeconds(_config.ReconnectInterval);
            if (!_isConnected)
            {
                Connect();
            }
        }

        /// <summary>
        /// 停止重连
        /// </summary>
        private void StopReconnect()
        {
            if (_reconnectCoroutine != null && _coroutineRunner != null)
            {
                _coroutineRunner.StopCoroutine(_reconnectCoroutine);
                _reconnectCoroutine = null;
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
    }

    /// <summary>
    /// 游戏模式列表包装类（用于 JsonUtility 解析）
    /// </summary>
    [Serializable]
    internal class GameModeListWrapper
    {
        public List<GameModeData> list;
    }
}