using System;
using System.Collections.Generic;
using UnityEngine;
using DTSGame.Client.Core;
using DTSGame.Client.Models;

namespace DTSGame.Client.Managers
{
    /// <summary>
    /// 管理员管理器 - 处理所有管理员后台 API
    /// </summary>
    public class AdminManager
    {
        private readonly NetworkManager _network;

        public AdminManager()
        {
            _network = NetworkManager.Instance;
        }

        /// <summary>
        /// 检查是否已登录管理员
        /// </summary>
        public bool IsAdminLoggedIn()
        {
            return !string.IsNullOrEmpty(PlayerPrefs.GetString("admin_token", ""));
        }

        // ==================== 认证 ====================

        /// <summary>
        /// 管理员登录
        /// </summary>
        public async void Login(string username, string password, Action<ApiResponse<AdminLoginData>> callback)
        {
            var response = await _network.Api.AdminLogin(username, password);
            if (response.code == 200 && response.data != null)
            {
                _network.SaveAdminToken(response.data.token);
            }
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取管理员信息
        /// </summary>
        public async void GetProfile(Action<ApiResponse<AdminProfileData>> callback)
        {
            var response = await _network.Api.GetAdminProfile();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        public async void ChangePassword(string oldPwd, string newPwd, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.ChangePassword(oldPwd, newPwd);
            callback?.Invoke(response);
        }

        // ==================== 游戏配置 ====================

        /// <summary>
        /// 获取游戏配置
        /// </summary>
        public async void GetGameConfig(Action<ApiResponse<GameConfigData>> callback)
        {
            var response = await _network.Api.GetGameConfig();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 更新游戏配置
        /// </summary>
        public async void UpdateGameConfig(UpdateGameConfigRequest req, Action<ApiResponse<GameConfigData>> callback)
        {
            var response = await _network.Api.UpdateGameConfig(req);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 重置游戏配置
        /// </summary>
        public async void ResetGameConfig(Action<ApiResponse<GameConfigData>> callback)
        {
            var response = await _network.Api.ResetGameConfig();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取手动控制状态
        /// </summary>
        public async void GetManualControl(Action<ApiResponse<ManualControlData>> callback)
        {
            var response = await _network.Api.GetManualControl();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 设置手动杀手房间
        /// </summary>
        public async void SetManualKillerRoom(int roomNumber, Action<ApiResponse<SetManualKillerRoomData>> callback)
        {
            var response = await _network.Api.SetManualKillerRoom(roomNumber);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 取消手动控制
        /// </summary>
        public async void CancelManualControl(Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.CancelManualControl();
            callback?.Invoke(response);
        }

        // ==================== 排行榜管理 ====================

        /// <summary>
        /// 更新排行榜
        /// </summary>
        public async void UpdateRankings(Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.UpdateRankings();
            callback?.Invoke(response);
        }

        // ==================== Bot 管理 ====================

        /// <summary>
        /// 获取 Bot 配置
        /// </summary>
        public async void GetBotConfig(Action<ApiResponse<BotConfigData>> callback)
        {
            var response = await _network.Api.GetBotConfig();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 更新 Bot 配置
        /// </summary>
        public async void UpdateBotConfig(UpdateBotConfigRequest req, Action<ApiResponse<BotConfigData>> callback)
        {
            var response = await _network.Api.UpdateBotConfig(req);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取 Bot 统计
        /// </summary>
        public async void GetBotStats(Action<ApiResponse<BotStatsData>> callback)
        {
            var response = await _network.Api.GetBotStats();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 开关 Bot 系统
        /// </summary>
        public async void ToggleBotSystem(Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.ToggleBotSystem();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 设置 Bot 数量
        /// </summary>
        public async void SetBotCount(int count, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.SetBotCount(count);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 批量创建 Bot
        /// </summary>
        public async void BatchCreateBots(int count, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.BatchCreateBots(count);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 删除所有 Bot
        /// </summary>
        public async void BatchDeleteAllBots(Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.BatchDeleteAllBots();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 导出 Bot
        /// </summary>
        public async void ExportBots(Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.ExportBots();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取 Bot 用户列表
        /// </summary>
        public async void GetBotUsers(Action<ApiResponse<List<BotUserInfo>>> callback)
        {
            var response = await _network.Api.GetBotUsers();
            callback?.Invoke(response);
        }

        // ==================== 用户管理 ====================

        /// <summary>
        /// 创建管理员
        /// </summary>
        public async void CreateAdmin(string username, string password, string email, string role, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.CreateAdmin(username, password, email, role);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        public async void GetUsers(Action<ApiResponse<List<AdminUserInfo>>> callback)
        {
            var response = await _network.Api.GetUsers();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取用户详情
        /// </summary>
        public async void GetUser(uint userId, Action<ApiResponse<AdminUserInfo>> callback)
        {
            var response = await _network.Api.GetUser(userId);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 更新用户余额
        /// </summary>
        public async void UpdateUserBalance(uint userId, double balance, string reason, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.UpdateUserBalance(userId, balance, reason);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 封禁用户
        /// </summary>
        public async void BanUser(uint userId, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.BanUser(userId);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 解封用户
        /// </summary>
        public async void UnbanUser(uint userId, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.UnbanUser(userId);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public async void DeleteUser(uint userId, Action<ApiResponse<object>> callback)
        {
            var response = await _network.Api.DeleteUser(userId);
            callback?.Invoke(response);
        }

        // ==================== 统计 ====================

        /// <summary>
        /// 获取游戏统计
        /// </summary>
        public async void GetGameStatistics(Action<ApiResponse<GameStatisticsData>> callback)
        {
            var response = await _network.Api.GetGameStatistics();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取玩家统计
        /// </summary>
        public async void GetPlayerStatistics(Action<ApiResponse<PlayerStatisticsData>> callback)
        {
            var response = await _network.Api.GetPlayerStatistics();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取轮次统计
        /// </summary>
        public async void GetRoundStatistics(Action<ApiResponse<RoundStatisticsData>> callback)
        {
            var response = await _network.Api.GetRoundStatistics();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取收入报告
        /// </summary>
        public async void GetRevenueReport(Action<ApiResponse<RevenueReportData>> callback)
        {
            var response = await _network.Api.GetRevenueReport();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取游戏轮次历史
        /// </summary>
        public async void GetGameRoundsHistory(int page, int limit, Action<ApiResponse<GameRoundHistoryData>> callback)
        {
            var response = await _network.Api.GetGameRoundsHistory(page, limit);
            callback?.Invoke(response);
        }
    }
}