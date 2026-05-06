using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using DTSGame.Client.Models;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// WebSocket 客户端 - 对接游戏实时通信
    /// 使用 IWebSocket 接口，自动适配平台（原生/WebGL）
    /// </summary>
    public class WebSocketClient : IDisposable
    {
        private readonly GameConfig _config;
        private IWebSocket _webSocket;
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
        /// <summary>
        /// 游戏结束
        /// </summary>
        public event Action<EndResultData> OnGameEnd;
        public event Action<List<GameModeData>> OnGameModeInfo;

        // 房间管理事件
        public event Action<RoomInfoData> OnRoomInfo;
        public event Action<RoomUpdatedData> OnRoomUpdated;
        public event Action<BetPlacedData> OnBetPlaced;
        public event Action<BettingStoppedData> OnBettingStopped;
        public event Action<SelectRoomData> OnSelectRooom;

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
        public void Connect(string token = null,Action onConnected = null,Action<AuthResultData> onAuthResult = null)
        {
            if (_isConnected) return;

            _token = token ?? _token;
            _reconnectAttempts = 0;

            string wsUrl = _config.WebSocketUrl;
            OnConnected += onConnected;
            OnAuthResult += onAuthResult;
            if (!string.IsNullOrEmpty(_token))
            {
                wsUrl += $"?token={Uri.EscapeDataString(_token)}";
            }

            Debug.Log($"[WebSocketClient] Connecting to {wsUrl}");

            // 使用工厂创建平台适配的 WebSocket 实例
            _webSocket = WebSocketFactory.Create(wsUrl);
            RegisterWebSocketEvents();
            _webSocket.Connect();
        }

        /// <summary>
        /// 注册 WebSocket 事件
        /// </summary>
        private void RegisterWebSocketEvents()
        {
            _webSocket.OnOpen += () =>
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

            _webSocket.OnMessage += (data) =>
            {
                ProcessReceivedData(data);
            };

            _webSocket.OnError += (error) =>
            {
                Debug.LogError($"[WebSocketClient] Error: {error}");
                OnError?.Invoke(error);
                HandleReconnect();
            };

            _webSocket.OnClose += (code) =>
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

            if (_webSocket != null)
            {
                _webSocket.Close();
                _webSocket = null;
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
            if (roomId < 1|| roomId > 8)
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
                _webSocket?.Send(json);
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
                var message = JsonUtility.FromJson<WSMessage>(json);
                if (message == null) return;

                // 手动提取 data 字段的原始 JSON 字符串
                // 查找第一个 "data": 后面的内容
                string dataJson = ExtractDataJson(json);
                HandleServerMessage(message.code, dataJson);
            //}
            // catch (Exception e)
            // {
            //     Debug.LogError($"[WebSocketClient] Parse error: {e.Message}");
            // }
        }

        /// <summary>
        /// 从原始 JSON 中提取 "data" 字段的值（保留原始 JSON 格式）
        /// 支持：对象 {"key":"val"}、数字 100.5、字符串 "text"、数组 [...]、null
        /// </summary>
        private string ExtractDataJson(string json)
        {
            // 查找 "data": 的位置
            string dataKey = "\"data\":";
            int dataIndex = json.IndexOf(dataKey);
            if (dataIndex < 0) return null;

            // 跳过 "data": 本身
            int startIndex = dataIndex + dataKey.Length;
            // 跳过可能的空白字符
            while (startIndex < json.Length && (json[startIndex] == ' ' || json[startIndex] == '\t'))
            {
                startIndex++;
            }

            if (startIndex >= json.Length) return null;

            char firstChar = json[startIndex];

            if (firstChar == '{')
            {
                // 对象类型：找到匹配的 }
                int braceCount = 0;
                for (int i = startIndex; i < json.Length; i++)
                {
                    if (json[i] == '{') braceCount++;
                    else if (json[i] == '}') braceCount--;
                    if (braceCount == 0)
                    {
                        return json.Substring(startIndex, i - startIndex + 1);
                    }
                }
            }
            else if (firstChar == '[')
            {
                // 数组类型：找到匹配的 ]
                int bracketCount = 0;
                for (int i = startIndex; i < json.Length; i++)
                {
                    if (json[i] == '[') bracketCount++;
                    else if (json[i] == ']') bracketCount--;
                    if (bracketCount == 0)
                    {
                        return json.Substring(startIndex, i - startIndex + 1);
                    }
                }
            }
            else if (firstChar == '"')
            {
                // 字符串类型：找到匹配的 "
                for (int i = startIndex + 1; i < json.Length; i++)
                {
                    if (json[i] == '"' && json[i - 1] != '\\')
                    {
                        return json.Substring(startIndex, i - startIndex + 1);
                    }
                }
            }
            else
            {
                // 数字或布尔值：找到逗号或 }
                for (int i = startIndex; i < json.Length; i++)
                {
                    if (json[i] == ',' || json[i] == '}' || json[i] == ']')
                    {
                        return json.Substring(startIndex, i - startIndex).Trim();
                    }
                }
                // 如果一直到末尾
                return json.Substring(startIndex).Trim();
            }

            return null;
        }

        /// <summary>
        /// 处理服务器消息
        /// </summary>
        private void HandleServerMessage(int code, string dataJson)
        {
            Debug.Log($"[WebSocketClient] Handle message code={code}");

            switch (code)
            {
                case ServerMessageCode.AuthResult:
                    var authData = JsonUtility.FromJson<AuthResultData>(dataJson);
                    _isAuthenticated = true;
                    OnAuthResult?.Invoke(authData);
                    break;

                case ServerMessageCode.GameResult:
                    // 游戏模式列表需要特殊处理，因为 JsonUtility 不支持直接解析 List<T>
                    // 这里使用包装方式
                    var gameData = JsonUtility.FromJson<GameModeListWrapper>(dataJson);
                    if (gameData?.list != null)
                    {
                        OnGameModeInfo?.Invoke(gameData.list);
                    }
                    break;

                case ServerMessageCode.PreparePhaseStart:
                    var prepareData = JsonUtility.FromJson<PreparePhaseStartData>(dataJson);
                    OnPreparePhaseStart?.Invoke(prepareData);
                    break;

                case ServerMessageCode.StartResult:
                    var startData = JsonUtility.FromJson<GameStartData>(dataJson);
                    OnGameStart?.Invoke(startData);
                    break;

                case ServerMessageCode.SysSendResult:
                    var infoData = JsonUtility.FromJson<GameInfoData>(dataJson);
                    OnGameInfo?.Invoke(infoData);
                    break;

                case ServerMessageCode.BetResult:
                    var betData = JsonUtility.FromJson<BetResultData>(dataJson);
                    OnBetResult?.Invoke(betData);
                    break;

                case ServerMessageCode.KillResult:
                    var killData = JsonUtility.FromJson<KillResultData>(dataJson);
                    OnKillResult?.Invoke(killData);
                    break;

                case ServerMessageCode.WinResult:
                    var winData = JsonUtility.FromJson<WinResultData>(dataJson);
                    OnWinResult?.Invoke(winData);
                    break;

                case ServerMessageCode.LoseResult:
                    var loseData = JsonUtility.FromJson<LoseResultData>(dataJson);
                    OnLoseResult?.Invoke(loseData);
                    break;

                case ServerMessageCode.EndResult:
                    var endData = JsonUtility.FromJson<EndResultData>(dataJson);
                    OnGameEnd?.Invoke(endData);
                    break;

                case ServerMessageCode.UserAssetMessage:
                    if (double.TryParse(dataJson, out double balance))
                    {
                        OnUserAssetUpdate?.Invoke(balance);
                    }
                    break;

                // 房间管理消息
                case ServerMessageCode.RoomInfo:
                    var roomInfoData = JsonUtility.FromJson<RoomInfoData>(dataJson);
                    OnRoomInfo?.Invoke(roomInfoData);
                    break;

                case ServerMessageCode.RoomUpdated:
                    var roomUpdatedData = JsonUtility.FromJson<RoomUpdatedData>(dataJson);
                    OnRoomUpdated?.Invoke(roomUpdatedData);
                    break;

                case ServerMessageCode.BetPlaced:
                    var betPlacedData = JsonUtility.FromJson<BetPlacedData>(dataJson);
                    OnBetPlaced?.Invoke(betPlacedData);
                    break;

                case ServerMessageCode.BettingStopped:
                    var bettingStoppedData = JsonUtility.FromJson<BettingStoppedData>(dataJson);
                    OnBettingStopped?.Invoke(bettingStoppedData);
                    break;
                case ServerMessageCode.SelectRoomResult:
                    var data = JsonUtility.FromJson<SelectRoomData>(dataJson);
                    OnSelectRooom?.Invoke(data);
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