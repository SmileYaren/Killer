using System;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// 游戏客户端配置
    /// </summary>
    [Serializable]
    public class GameConfig
    {
        /// <summary>
        /// 服务器地址
        /// </summary>
        public string ServerHost = "localhost";

        /// <summary>
        /// 服务器端口
        /// </summary>
        public int ServerPort = 8080;

        /// <summary>
        /// 是否使用 HTTPS
        /// </summary>
        public bool UseSSL = false;

        /// <summary>
        /// WebSocket 地址
        /// </summary>
        public string WebSocketPath = "/netty";

        /// <summary>
        /// API 基础路径
        /// </summary>
        public string ApiBasePath = "/app";

        /// <summary>
        /// 请求超时时间（秒）
        /// </summary>
        public int RequestTimeout = 30;

        /// <summary>
        /// 心跳间隔（秒）
        /// </summary>
        public int HeartbeatInterval = 10;

        /// <summary>
        /// 自动重连
        /// </summary>
        public bool AutoReconnect = true;

        /// <summary>
        /// 最大重连次数
        /// </summary>
        public int MaxReconnectAttempts = 5;

        /// <summary>
        /// 重连间隔（秒）
        /// </summary>
        public float ReconnectInterval = 3f;

        /// <summary>
        /// 获取 HTTP 基础地址
        /// </summary>
        public string HttpBaseUrl
        {
            get
            {
                string scheme = UseSSL ? "https" : "http";
                return $"{scheme}://{ServerHost}:{ServerPort}";
            }
        }

        /// <summary>
        /// 获取 WebSocket 地址
        /// </summary>
        public string WebSocketUrl
        {
            get
            {
                string scheme = UseSSL ? "wss" : "ws";
                return $"{scheme}://{ServerHost}:{ServerPort}{WebSocketPath}";
            }
        }

        /// <summary>
        /// 获取完整的 API URL
        /// </summary>
        public string GetApiUrl(string endpoint)
        {
            return $"{HttpBaseUrl}{ApiBasePath}{endpoint}";
        }
    }
}