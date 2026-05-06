using UnityEngine;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// WebSocket 适配器工厂
    /// 根据当前平台自动选择合适的 WebSocket 实现
    /// 
    /// - WebGL 平台：使用 WebGLWebSocket（基于浏览器 JavaScript WebSocket API）
    /// - 其他平台：使用 NativeWebSocket（基于 System.Net.WebSockets）
    /// </summary>
    public static class WebSocketFactory
    {
        /// <summary>
        /// 创建适合当前平台的 WebSocket 实例
        /// </summary>
        /// <param name="url">WebSocket 服务器地址</param>
        /// <returns>IWebSocket 实例</returns>
        public static IWebSocket Create(string url)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Debug.Log("[WebSocketFactory] Creating WebGL WebSocket for WebGL platform");
            return new WebGLWebSocket(url);
#else
            Debug.Log("[WebSocketFactory] Creating Native WebSocket for non-WebGL platform");
            return new NativeWebSocket(url);
#endif
        }
    }
}