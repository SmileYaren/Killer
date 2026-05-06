using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// WebGL WebSocket 原生接口
    /// 通过 jslib 或 Unity 内置插件与浏览器 JavaScript WebSocket API 交互
    /// </summary>
    internal static class WebGLWebSocketNative
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        internal static extern int WebSocketCreate(
            string url,
            Action<int> onOpen,
            Action<int, string> onError,
            Action<int, IntPtr, int> onMessage,
            Action<int, int> onClose
        );

        [DllImport("__Internal")]
        internal static extern void WebSocketSend(int socketId, string message);

        [DllImport("__Internal")]
        internal static extern void WebSocketSendBinary(int socketId, byte[] data, int dataLength);

        [DllImport("__Internal")]
        internal static extern void WebSocketClose(int socketId);
#else
        // // 非 WebGL 平台占位（实际不会调用）
        // internal static int Create(string url,
        //     Action<int> onOpen,
        //     Action<int, string> onError,
        //     Action<int, IntPtr, int> onMessage,
        //     Action<int, int> onClose)
        // {
        //     Debug.LogWarning("[WebGLWebSocket] WebGL WebSocket called on non-WebGL platform");
        //     return -1;
        // }
        //
        // internal static void Send(int socketId, string message)
        // {
        // }
        //
        // internal static void Send(int socketId, byte[] data, int dataLength)
        // {
        // }
        //
        // internal static void Close(int socketId)
        // {
        // }
#endif
    }
    /// <summary>
    /// WebGL WebSocket 实现（适配器模式）
    /// 使用 Unity WebGL 平台的 JavaScript WebSocket API
    /// 
    /// 通过 jslib 或 Unity 内置的 WebGL WebSocket 实现，
    /// 兼容 WebGL 平台（浏览器环境）
    /// 
    /// 适用于：WebGL（浏览器）平台
    /// </summary>
    public class WebGLWebSocket : IWebSocket
    {
        private string _url;
        private bool _isConnected;
        private int _socketId = -1;

        // 回调引用（防止被 GC 回收）
        private static Action<int> _onOpenCallback;
        private static Action<int, string> _onErrorCallback;
        private static Action<int, IntPtr, int> _onMessageCallback;
        private static Action<int, int> _onCloseCallback;

        // 实例映射（用于将 socketId 路由到正确的实例）
        private static System.Collections.Generic.Dictionary<int, WebGLWebSocket> _instances =
            new System.Collections.Generic.Dictionary<int, WebGLWebSocket>();

        public event Action OnOpen;
        public event Action<string> OnError;
        public event Action<byte[]> OnMessage;
        public event Action<ushort> OnClose;

        public bool IsConnected => _isConnected;

        public WebGLWebSocket(string url)
        {
            _url = url;
        }

        /// <summary>
        /// 连接 WebSocket
        /// </summary>
        public void Connect()
        {
            if (_isConnected) return;

            Debug.Log($"[WebGLWebSocket] Connecting to {_url}");

            // 注册静态回调
            _onOpenCallback = OnWebSocketOpen;
            _onErrorCallback = OnWebSocketError;
            _onMessageCallback = OnWebSocketMessage;
            _onCloseCallback = OnWebSocketClose;

            // 调用 JavaScript 创建 WebSocket 连接
            _socketId = -1;
#if UNITY_WEBGL && !UNITY_EDITOR
            _socketId = WebGLWebSocketNative.WebSocketCreate(_url, _onOpenCallback, _onErrorCallback, _onMessageCallback, _onCloseCallback);
#endif
            if (_socketId < 0)
            {
                Debug.LogError("[WebGLWebSocket] Failed to create WebSocket");
                OnError?.Invoke("Failed to create WebSocket");
                return;
            }

            _instances[_socketId] = this;
            Debug.Log($"[WebGLWebSocket] Created socket with ID: {_socketId}");
        }

        /// <summary>
        /// 发送文本消息
        /// </summary>
        public void Send(string message)
        {
            if (!_isConnected || _socketId < 0) return;

            Debug.Log($"[WebGLWebSocket] Sending text: {message}");
#if UNITY_WEBGL && !UNITY_EDITOR
            WebGLWebSocketNative.WebSocketSend(_socketId, message);
#endif
        }

        /// <summary>
        /// 发送二进制消息
        /// </summary>
        public void Send(byte[] data)
        {
            if (!_isConnected || _socketId < 0) return;
#if UNITY_WEBGL && !UNITY_EDITOR

            WebGLWebSocketNative.WebSocketSendBinary(_socketId, data, data.Length);
#endif
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        public void Close()
        {
            if (_socketId < 0) return;

            Debug.Log($"[WebGLWebSocket] Closing socket {_socketId}");
#if UNITY_WEBGL && !UNITY_EDITOR

            WebGLWebSocketNative.WebSocketClose(_socketId);
#endif

            _isConnected = false;
            _instances.Remove(_socketId);
            _socketId = -1;
        }

        // ==================== 静态回调方法 ====================

        /// <summary>
        /// WebSocket 打开回调
        /// </summary>
        [AOT.MonoPInvokeCallback(typeof(Action<int>))]
        private static void OnWebSocketOpen(int socketId)
        {
            if (_instances.TryGetValue(socketId, out var instance))
            {
                instance._isConnected = true;
                Debug.Log($"[WebGLWebSocket] Socket {socketId} connected");
                instance.OnOpen?.Invoke();
            }
        }

        /// <summary>
        /// WebSocket 错误回调
        /// </summary>
        [AOT.MonoPInvokeCallback(typeof(Action<int, string>))]
        private static void OnWebSocketError(int socketId, string error)
        {
            if (_instances.TryGetValue(socketId, out var instance))
            {
                Debug.LogError($"[WebGLWebSocket] Socket {socketId} error: {error}");
                instance.OnError?.Invoke(error);
            }
        }

        /// <summary>
        /// WebSocket 消息回调
        /// </summary>
        [AOT.MonoPInvokeCallback(typeof(Action<int, IntPtr, int>))]
        private static void OnWebSocketMessage(int socketId, IntPtr dataPtr, int dataLength)
        {
            if (_instances.TryGetValue(socketId, out var instance))
            {
                if (dataPtr != IntPtr.Zero && dataLength > 0)
                {
                    byte[] data = new byte[dataLength];
                    Marshal.Copy(dataPtr, data, 0, dataLength);
                    instance.OnMessage?.Invoke(data);
                }
            }
        }

        /// <summary>
        /// WebSocket 关闭回调
        /// </summary>
        [AOT.MonoPInvokeCallback(typeof(Action<int, int>))]
        private static void OnWebSocketClose(int socketId, int code)
        {
            if (_instances.TryGetValue(socketId, out var instance))
            {
                instance._isConnected = false;
                Debug.Log($"[WebGLWebSocket] Socket {socketId} closed with code: {code}");
                instance.OnClose?.Invoke((ushort)code);

                _instances.Remove(socketId);
            }
        }
    }

 
}