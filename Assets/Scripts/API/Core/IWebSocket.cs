using System;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// WebSocket 通用接口
    /// 支持跨平台（原生/WebGL）的 WebSocket 通信
    /// </summary>
    public interface IWebSocket
    {
        /// <summary>
        /// 连接成功事件
        /// </summary>
        event Action OnOpen;

        /// <summary>
        /// 错误事件
        /// </summary>
        event Action<string> OnError;

        /// <summary>
        /// 收到消息事件（二进制数据）
        /// </summary>
        event Action<byte[]> OnMessage;

        /// <summary>
        /// 连接关闭事件
        /// </summary>
        event Action<ushort> OnClose;

        /// <summary>
        /// 是否已连接
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// 连接到 WebSocket 服务器
        /// </summary>
        void Connect();

        /// <summary>
        /// 发送文本消息
        /// </summary>
        void Send(string message);

        /// <summary>
        /// 发送二进制消息
        /// </summary>
        void Send(byte[] data);

        /// <summary>
        /// 关闭连接
        /// </summary>
        void Close();
    }
}