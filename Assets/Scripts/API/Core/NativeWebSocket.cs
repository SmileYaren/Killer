using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// Unity Native WebSocket 实现（适配器模式）
    /// 使用 Unity 内置的 WebSocket 支持（基于 C# 的 System.Net.WebSockets）
    /// 需要 Unity 2018.3+ 和 .NET 4.x 或更高版本
    /// 
    /// 处理粘包/拆包：ReceiveAsync 可能将一条消息分成多次接收，
    /// 通过检查 EndOfMessage 标志来拼接完整消息。
    /// 
    /// 适用于：Windows、macOS、Linux、Android、iOS 等原生平台
    /// </summary>
    public class NativeWebSocket : IWebSocket
    {
        private System.Net.WebSockets.ClientWebSocket _webSocket;
        private Uri _uri;
        private bool _isConnected;
        private System.Threading.CancellationTokenSource _cts;

        public event Action OnOpen;
        public event Action<string> OnError;
        public event Action<byte[]> OnMessage;
        public event Action<ushort> OnClose;

        public bool IsConnected => _isConnected;

        public NativeWebSocket(string url)
        {
            _uri = new Uri(url);
        }

        /// <summary>
        /// 连接 WebSocket
        /// </summary>
        public async void Connect()
        {
            if (_isConnected) return;

            try
            {
                _webSocket = new System.Net.WebSockets.ClientWebSocket();
                _cts = new System.Threading.CancellationTokenSource();

                Debug.Log($"[NativeWebSocket] Connecting to {_uri}");
                await _webSocket.ConnectAsync(_uri, _cts.Token);

                _isConnected = true;
                OnOpen?.Invoke();

                // 启动接收循环
                ReceiveLoop();
            }
            catch (Exception e)
            {
                Debug.LogError($"[NativeWebSocket] Connection error: {e.Message}");
                OnError?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// 接收循环 - 处理粘包/拆包
        /// 
        /// ClientWebSocket.ReceiveAsync 可能将一条完整的 WebSocket 消息
        /// 分成多个片段返回（当消息较大时）。需要持续接收直到 
        /// EndOfMessage 为 true，表示消息完整。
        /// </summary>
        private async void ReceiveLoop()
        {
            // 缓冲区大小设为 8192，但消息可能更大，需要拼接
            var buffer = new byte[8192];
            var messageBuffer = new List<byte>();

            try
            {
                while (_webSocket != null && _webSocket.State == System.Net.WebSockets.WebSocketState.Open)
                {
                    var result = await _webSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer),
                        _cts.Token
                    );

                    if (result.MessageType == System.Net.WebSockets.WebSocketMessageType.Close)
                    {
                        await _webSocket.CloseAsync(
                            System.Net.WebSockets.WebSocketCloseStatus.NormalClosure,
                            "Closing",
                            System.Threading.CancellationToken.None
                        );
                        OnClose?.Invoke(1000);
                        break;
                    }

                    if (result.MessageType == System.Net.WebSockets.WebSocketMessageType.Text ||
                        result.MessageType == System.Net.WebSockets.WebSocketMessageType.Binary)
                    {
                        // 将本次接收到的数据加入消息缓冲区
                        if (result.Count > 0)
                        {
                            messageBuffer.AddRange(new ArraySegment<byte>(buffer, 0, result.Count));
                        }

                        // 检查是否消息完整
                        if (result.EndOfMessage)
                        {
                            // 完整消息已收到，触发事件
                            byte[] completeMessage = messageBuffer.ToArray();
                            messageBuffer.Clear();
                            OnMessage?.Invoke(completeMessage);
                        }
                        // 如果 !result.EndOfMessage，继续接收下一片段
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log("[NativeWebSocket] Receive cancelled");
            }
            catch (Exception e)
            {
                Debug.LogError($"[NativeWebSocket] Receive error: {e.Message}");
                OnError?.Invoke(e.Message);
            }
            finally
            {
                _isConnected = false;
            }
        }

        /// <summary>
        /// 发送文本消息
        /// </summary>
        public async void Send(string message)
        {
            if (!_isConnected || _webSocket == null) return;

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message);
                await _webSocket.SendAsync(
                    new ArraySegment<byte>(data),
                    System.Net.WebSockets.WebSocketMessageType.Text,
                    true,  // endOfMessage = true，一次性发送完整消息
                    _cts.Token
                );
            }
            catch (Exception e)
            {
                Debug.LogError($"[NativeWebSocket] Send error: {e.Message}");
                OnError?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// 发送二进制消息
        /// </summary>
        public async void Send(byte[] data)
        {
            if (!_isConnected || _webSocket == null) return;

            try
            {
                await _webSocket.SendAsync(
                    new ArraySegment<byte>(data),
                    System.Net.WebSockets.WebSocketMessageType.Binary,
                    true,  // endOfMessage = true
                    _cts.Token
                );
            }
            catch (Exception e)
            {
                Debug.LogError($"[NativeWebSocket] Send error: {e.Message}");
                OnError?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// 关闭连接
        /// </summary>
        public async void Close()
        {
            if (!_isConnected || _webSocket == null) return;

            try
            {
                _cts?.Cancel();

                if (_webSocket.State == System.Net.WebSockets.WebSocketState.Open ||
                    _webSocket.State == System.Net.WebSockets.WebSocketState.CloseReceived)
                {
                    await _webSocket.CloseAsync(
                        System.Net.WebSockets.WebSocketCloseStatus.NormalClosure,
                        "Closing",
                        System.Threading.CancellationToken.None
                    );
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[NativeWebSocket] Close error: {e.Message}");
            }
            finally
            {
                _isConnected = false;
                _webSocket?.Dispose();
                _webSocket = null;
                _cts?.Dispose();
                _cts = null;
            }
        }
    }
}