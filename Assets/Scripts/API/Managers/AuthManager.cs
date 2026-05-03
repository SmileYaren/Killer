using System;
using UnityEngine;
using DTSGame.Client.Core;
using DTSGame.Client.Models;

namespace DTSGame.Client.Managers
{
    /// <summary>
    /// 认证管理器 - 处理用户登录/注册和 Token 管理
    /// </summary>
    public class AuthManager
    {
        private readonly NetworkManager _network;

        public AuthManager()
        {
            _network = NetworkManager.Instance;
        }

        /// <summary>
        /// 使用用户名登录（如果用户不存在则自动注册）
        /// </summary>
        public async void Login(string username, Action<bool, string, TokenResponseData> callback)
        {
            if (string.IsNullOrEmpty(username))
            {
                callback?.Invoke(false, "用户名不能为空", null);
                return;
            }

            var response = await _network.Api.GenerateToken(username);

            if (response.code == 0 && response.data != null)
            {
                // 保存 Token
                _network.SaveToken(response.data.token);

                string message = response.data.user.is_new
                    ? $"注册成功！欢迎 {response.data.user.username}"
                    : $"登录成功！欢迎回来 {response.data.user.username}";

                callback?.Invoke(true, message, response.data);
            }
            else
            {
                callback?.Invoke(false, $"登录失败: {response.msg}", null);
            }
        }

        /// <summary>
        /// 验证当前 Token 是否有效
        /// </summary>
        public async void ValidateCurrentToken(Action<bool, UserInfo> callback)
        {
            string token = PlayerPrefs.GetString("auth_token", "");
            if (string.IsNullOrEmpty(token))
            {
                callback?.Invoke(false, null);
                return;
            }

            var response = await _network.Api.ValidateToken(token);

            if (response.code == 0 && response.data != null)
            {
                callback?.Invoke(true, response.data);
            }
            else
            {
                // Token 无效，清除
                _network.ClearAllTokens();
                callback?.Invoke(false, null);
            }
        }

        /// <summary>
        /// 登出
        /// </summary>
        public void Logout()
        {
            _network.DisconnectFromGame();
            _network.ClearAllTokens();
            Debug.Log("[AuthManager] Logged out");
        }

        /// <summary>
        /// 检查是否已登录
        /// </summary>
        public bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(PlayerPrefs.GetString("auth_token", ""));
        }

        /// <summary>
        /// 获取当前用户 ID
        /// </summary>
        public uint GetCurrentUserId()
        {
            return (uint)PlayerPrefs.GetInt("user_id", 0);
        }

        /// <summary>
        /// 保存用户 ID
        /// </summary>
        public void SaveUserId(uint userId)
        {
            PlayerPrefs.SetInt("user_id", (int)userId);
            PlayerPrefs.Save();
        }
    }
}