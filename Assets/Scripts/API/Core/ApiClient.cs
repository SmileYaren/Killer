using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using DTSGame.Client.Models;

namespace DTSGame.Client.Core
{
    /// <summary>
    /// HTTP API 客户端 - 对接服务器所有 REST API
    /// </summary>
    public class ApiClient
    {
        private readonly GameConfig _config;
        private string _authToken;
        private string _adminToken;

        public ApiClient(GameConfig config)
        {
            _config = config;
        }

        /// <summary>
        /// 设置用户认证 Token
        /// </summary>
        public void SetAuthToken(string token)
        {
            _authToken = token;
        }

        /// <summary>
        /// 设置管理员 Token
        /// </summary>
        public void SetAdminToken(string token)
        {
            _adminToken = token;
        }

        /// <summary>
        /// 清除所有 Token
        /// </summary>
        public void ClearTokens()
        {
            _authToken = null;
            _adminToken = null;
        }

        // ==================== 通用请求方法 ====================

        /// <summary>
        /// 发送 GET 请求
        /// </summary>
        public async Task<ApiResponse<T>> GetAsync<T>(string endpoint, bool useAuth = false, bool useAdminAuth = false)
        {
            string url = _config.GetApiUrl(endpoint);
            using UnityWebRequest request = UnityWebRequest.Get(url);
            AddHeaders(request, useAuth, useAdminAuth);
            await SendRequest(request);
            return ParseResponse<T>(request);
        }

        /// <summary>
        /// 发送 POST 请求
        /// </summary>
        public async Task<ApiResponse<T>> PostAsync<T>(string endpoint, object body, bool useAuth = false, bool useAdminAuth = false)
        {
            string url = _config.GetApiUrl(endpoint);
            string jsonBody = JsonUtility.ToJson(body);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using UnityWebRequest request = new UnityWebRequest(url, "POST");
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            AddHeaders(request, useAuth, useAdminAuth);
            await SendRequest(request);
            return ParseResponse<T>(request);
        }

        /// <summary>
        /// 发送 PUT 请求
        /// </summary>
        public async Task<ApiResponse<T>> PutAsync<T>(string endpoint, object body, bool useAdminAuth = false)
        {
            string url = _config.GetApiUrl(endpoint);
            string jsonBody = JsonUtility.ToJson(body);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using UnityWebRequest request = new UnityWebRequest(url, "PUT");
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            AddHeaders(request, false, useAdminAuth);
            await SendRequest(request);
            return ParseResponse<T>(request);
        }

        /// <summary>
        /// 发送 DELETE 请求
        /// </summary>
        public async Task<ApiResponse<T>> DeleteAsync<T>(string endpoint, bool useAdminAuth = false)
        {
            string url = _config.GetApiUrl(endpoint);
            using UnityWebRequest request = UnityWebRequest.Delete(url);
            AddHeaders(request, false, useAdminAuth);
            await SendRequest(request);
            return ParseResponse<T>(request);
        }

        /// <summary>
        /// 发送带查询参数的 GET 请求
        /// </summary>
        public async Task<ApiResponse<T>> GetWithQueryAsync<T>(string endpoint, Dictionary<string, string> queryParams, bool useAuth = false, bool useAdminAuth = false)
        {
            string url = _config.GetApiUrl(endpoint);
            StringBuilder sb = new StringBuilder(url);
            sb.Append("?");
            foreach (var param in queryParams)
            {
                sb.Append($"{UnityWebRequest.EscapeURL(param.Key)}={UnityWebRequest.EscapeURL(param.Value)}&");
            }
            url = sb.ToString().TrimEnd('&');

            using UnityWebRequest request = UnityWebRequest.Get(url);
            AddHeaders(request, useAuth, useAdminAuth);
            await SendRequest(request);
            return ParseResponse<T>(request);
        }

        // ==================== 私有辅助方法 ====================

        private void AddHeaders(UnityWebRequest request, bool useAuth, bool useAdminAuth)
        {
            if (useAuth && !string.IsNullOrEmpty(_authToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + _authToken);
            }
            if (useAdminAuth && !string.IsNullOrEmpty(_adminToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + _adminToken);
            }
        }

        private async Task SendRequest(UnityWebRequest request)
        {
            request.timeout = _config.RequestTimeout;
            var operation = request.SendWebRequest();
            while (!operation.isDone)
            {
                await Task.Yield();
            }
        }

        private ApiResponse<T> ParseResponse<T>(UnityWebRequest request)
        {
            ApiResponse<T> result = new ApiResponse<T>();

            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                result.code = (int)request.responseCode;
                result.msg = request.error;
                Debug.LogError($"[ApiClient] Request failed: {request.url} - {request.error}");
                return result;
            }

            string json = request.downloadHandler.text;
            Debug.Log($"[ApiClient] Response: {json}");

            try
            {
                // 使用 JsonUtility 解析
                // 注意：JsonUtility 不支持泛型 List 顶层解析，需要特殊处理
                // 这里使用包装类方式
                var wrapper = JsonUtility.FromJson<ApiResponseWrapper<T>>(json);
                if (wrapper != null)
                {
                    result.code = wrapper.code;
                    result.msg = wrapper.msg;
                    result.data = wrapper.data;
                }
                else
                {
                    result.code = 200;
                    result.msg = "SUCCESS";
                    result.data = JsonUtility.FromJson<T>(json);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[ApiClient] Parse error: {e.Message}");
                result.code = -1;
                result.msg = $"Parse error: {e.Message}";
            }

            return result;
        }

        // ==================== 公开 API 方法 ====================

        #region 系统接口

        /// <summary>
        /// 版本检查
        /// POST /app/version/check
        /// </summary>
        public async Task<ApiResponse<VersionCheckData>> VersionCheck(string platform, string version)
        {
            var req = new VersionCheckRequest { platform = platform, version = version };
            return await PostAsync<VersionCheckData>("/version/check", req);
        }

        /// <summary>
        /// 获取协议详情
        /// POST /app/agreement/agreementDetail
        /// </summary>
        public async Task<ApiResponse<AgreementData>> GetAgreementDetail(string type, string language = "zh")
        {
            var req = new AgreementRequest { type = type, language = language };
            return await PostAsync<AgreementData>("/agreement/agreementDetail", req);
        }

        #endregion

        #region 认证接口

        /// <summary>
        /// 生成用户 Token（登录/注册）
        /// POST /app/auth/token
        /// </summary>
        public async Task<ApiResponse<TokenResponseData>> GenerateToken(string username)
        {
            var req = new GenerateTokenRequest { username = username };
            var response = await PostAsync<TokenResponseData>("/auth/token", req);
            if (response.code == 0 && response.data != null)
            {
                _authToken = response.data.token;
            }
            return response;
        }

        /// <summary>
        /// 验证 Token
        /// POST /app/auth/validate
        /// </summary>
        public async Task<ApiResponse<UserInfo>> ValidateToken(string token)
        {
            var req = new ValidateTokenRequest { token = token };
            return await PostAsync<UserInfo>("/auth/validate", req);
        }

        #endregion

        #region 游戏接口

        /// <summary>
        /// 获取杀手房间统计
        /// POST /app/battleRound/killRoomStats
        /// </summary>
        public async Task<ApiResponse<KillRoomStatsData>> GetKillRoomStats()
        {
            return await PostAsync<KillRoomStatsData>("/battleRound/killRoomStats", new { });
        }

        /// <summary>
        /// 获取杀手房间记录
        /// POST /app/battleRound/killRoom
        /// </summary>
        public async Task<ApiResponse<PaginatedData<KillRoomRecord>>> GetKillRoomRecords(int page = 1, int pageSize = 20)
        {
            var req = new PaginationRequest { page = page, page_size = pageSize };
            return await PostAsync<PaginatedData<KillRoomRecord>>("/battleRound/killRoom", req, useAuth: true);
        }

        /// <summary>
        /// 获取杀手轮次记录
        /// POST /app/battleRound/killRound
        /// </summary>
        public async Task<ApiResponse<PaginatedData<KillRoundRecord>>> GetKillRoundRecords(int page = 1, int pageSize = 20)
        {
            var req = new PaginationRequest { page = page, page_size = pageSize };
            return await PostAsync<PaginatedData<KillRoundRecord>>("/battleRound/killRound", req, useAuth: true);
        }

        /// <summary>
        /// 获取用户资产
        /// POST /app/playRecord/playAsset
        /// </summary>
        public async Task<ApiResponse<PlayAssetData>> GetPlayAsset()
        {
            return await PostAsync<PlayAssetData>("/playRecord/playAsset", new { }, useAuth: true);
        }

        /// <summary>
        /// 获取用户游戏记录
        /// POST /app/playRecord/playRecord
        /// </summary>
        public async Task<ApiResponse<PaginatedData<PlayRecordItem>>> GetPlayRecords(int page = 1, int pageSize = 20)
        {
            var req = new PaginationRequest { page = page, page_size = pageSize };
            return await PostAsync<PaginatedData<PlayRecordItem>>("/playRecord/playRecord", req, useAuth: true);
        }

        #endregion

        #region 排行榜接口

        /// <summary>
        /// 获取上期排行榜
        /// POST /app/lastRanking/rankList
        /// </summary>
        public async Task<ApiResponse<PaginatedData<RankingItem>>> GetLastRankingList(int page = 1, int pageSize = 20)
        {
            var req = new PaginationRequest { page = page, page_size = pageSize };
            return await PostAsync<PaginatedData<RankingItem>>("/lastRanking/rankList", req, useAuth: true);
        }

        /// <summary>
        /// 获取本期排行榜
        /// POST /app/nowRanking/rankList
        /// </summary>
        public async Task<ApiResponse<PaginatedData<RankingItem>>> GetNowRankingList(int page = 1, int pageSize = 20)
        {
            var req = new PaginationRequest { page = page, page_size = pageSize };
            return await PostAsync<PaginatedData<RankingItem>>("/nowRanking/rankList", req, useAuth: true);
        }

        /// <summary>
        /// 获取躲避值统计
        /// GET /app/lastRanking/avoidValue
        /// </summary>
        public async Task<ApiResponse<AvoidValueData>> GetAvoidValue()
        {
            return await GetAsync<AvoidValueData>("/lastRanking/avoidValue");
        }

        #endregion

        #region 游戏历史接口

        /// <summary>
        /// 获取用户游戏历史
        /// GET /app/game/history
        /// </summary>
        public async Task<ApiResponse<GameHistoryData>> GetGameHistory(int page = 1, int limit = 20)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "page", page.ToString() },
                { "limit", limit.ToString() }
            };
            return await GetWithQueryAsync<GameHistoryData>("/game/history", queryParams, useAuth: true);
        }

        /// <summary>
        /// 获取用户统计
        /// GET /app/game/statistics
        /// </summary>
        public async Task<ApiResponse<UserStatisticsData>> GetUserStatistics()
        {
            return await GetAsync<UserStatisticsData>("/game/statistics", useAuth: true);
        }

        /// <summary>
        /// 获取游戏轮次详情
        /// GET /app/game/round/{round_id}
        /// </summary>
        public async Task<ApiResponse<GameRoundDetailData>> GetGameRoundDetail(string roundId)
        {
            return await GetAsync<GameRoundDetailData>($"/game/round/{roundId}", useAuth: true);
        }

        #endregion

        #region 管理员认证接口

        /// <summary>
        /// 管理员登录
        /// POST /app/admin/login
        /// </summary>
        public async Task<ApiResponse<AdminLoginData>> AdminLogin(string username, string password)
        {
            var req = new AdminLoginRequest { username = username, password = password };
            var response = await PostAsync<AdminLoginData>("/admin/login", req);
            if (response.code == 200 && response.data != null)
            {
                _adminToken = response.data.token;
            }
            return response;
        }

        /// <summary>
        /// 获取管理员信息
        /// GET /app/admin/profile
        /// </summary>
        public async Task<ApiResponse<AdminProfileData>> GetAdminProfile()
        {
            return await GetAsync<AdminProfileData>("/admin/profile", useAdminAuth: true);
        }

        /// <summary>
        /// 修改管理员密码
        /// POST /app/admin/change-password
        /// </summary>
        public async Task<ApiResponse<object>> ChangePassword(string oldPassword, string newPassword)
        {
            var req = new ChangePasswordRequest { old_password = oldPassword, new_password = newPassword };
            return await PostAsync<object>("/admin/change-password", req, useAdminAuth: true);
        }

        #endregion

        #region 游戏配置管理接口

        /// <summary>
        /// 获取游戏配置
        /// GET /app/admin/gameConfig
        /// </summary>
        public async Task<ApiResponse<GameConfigData>> GetGameConfig()
        {
            return await GetAsync<GameConfigData>("/admin/gameConfig", useAdminAuth: true);
        }

        /// <summary>
        /// 更新游戏配置
        /// PUT /app/admin/gameConfig
        /// </summary>
        public async Task<ApiResponse<GameConfigData>> UpdateGameConfig(UpdateGameConfigRequest req)
        {
            return await PutAsync<GameConfigData>("/admin/gameConfig", req, useAdminAuth: true);
        }

        /// <summary>
        /// 重置游戏配置
        /// POST /app/admin/gameConfig/reset
        /// </summary>
        public async Task<ApiResponse<GameConfigData>> ResetGameConfig()
        {
            return await PostAsync<GameConfigData>("/admin/gameConfig/reset", new { }, useAdminAuth: true);
        }

        /// <summary>
        /// 获取当前手动控制
        /// GET /app/admin/gameConfig/manualKillerRoom
        /// </summary>
        public async Task<ApiResponse<ManualControlData>> GetManualControl()
        {
            return await GetAsync<ManualControlData>("/admin/gameConfig/manualKillerRoom", useAdminAuth: true);
        }

        /// <summary>
        /// 设置手动杀手房间
        /// POST /app/admin/gameConfig/manualKillerRoom
        /// </summary>
        public async Task<ApiResponse<SetManualKillerRoomData>> SetManualKillerRoom(int roomNumber)
        {
            var req = new SetManualKillerRoomRequest { room_number = roomNumber };
            return await PostAsync<SetManualKillerRoomData>("/admin/gameConfig/manualKillerRoom", req, useAdminAuth: true);
        }

        /// <summary>
        /// 取消手动控制
        /// DELETE /app/admin/gameConfig/manualKillerRoom
        /// </summary>
        public async Task<ApiResponse<object>> CancelManualControl()
        {
            return await DeleteAsync<object>("/admin/gameConfig/manualKillerRoom", useAdminAuth: true);
        }

        #endregion

        #region 排行榜管理接口

        /// <summary>
        /// 更新排行榜
        /// POST /app/admin/updateRankings
        /// </summary>
        public async Task<ApiResponse<object>> UpdateRankings()
        {
            return await PostAsync<object>("/admin/updateRankings", new { }, useAdminAuth: true);
        }

        #endregion

        #region Bot 管理接口

        /// <summary>
        /// 获取 Bot 配置
        /// GET /app/admin/bot/config
        /// </summary>
        public async Task<ApiResponse<BotConfigData>> GetBotConfig()
        {
            return await GetAsync<BotConfigData>("/admin/bot/config", useAdminAuth: true);
        }

        /// <summary>
        /// 更新 Bot 配置
        /// PUT /app/admin/bot/config
        /// </summary>
        public async Task<ApiResponse<BotConfigData>> UpdateBotConfig(UpdateBotConfigRequest req)
        {
            return await PutAsync<BotConfigData>("/admin/bot/config", req, useAdminAuth: true);
        }

        /// <summary>
        /// 获取 Bot 统计
        /// GET /app/admin/bot/stats
        /// </summary>
        public async Task<ApiResponse<BotStatsData>> GetBotStats()
        {
            return await GetAsync<BotStatsData>("/admin/bot/stats", useAdminAuth: true);
        }

        /// <summary>
        /// 开关 Bot 系统
        /// POST /app/admin/bot/toggle
        /// </summary>
        public async Task<ApiResponse<object>> ToggleBotSystem()
        {
            return await PostAsync<object>("/admin/bot/toggle", new { }, useAdminAuth: true);
        }

        /// <summary>
        /// 设置 Bot 数量
        /// POST /app/admin/bot/count
        /// </summary>
        public async Task<ApiResponse<object>> SetBotCount(int count)
        {
            var req = new SetBotCountRequest { count = count };
            return await PostAsync<object>("/admin/bot/count", req, useAdminAuth: true);
        }

        /// <summary>
        /// 批量创建 Bot
        /// POST /app/admin/bot/batch-create
        /// </summary>
        public async Task<ApiResponse<object>> BatchCreateBots(int count)
        {
            var req = new BatchCreateBotsRequest { count = count };
            return await PostAsync<object>("/admin/bot/batch-create", req, useAdminAuth: true);
        }

        /// <summary>
        /// 删除所有 Bot
        /// DELETE /app/admin/bot/batch-delete-all
        /// </summary>
        public async Task<ApiResponse<object>> BatchDeleteAllBots()
        {
            return await DeleteAsync<object>("/admin/bot/batch-delete-all", useAdminAuth: true);
        }

        /// <summary>
        /// 导出 Bot
        /// GET /app/admin/bot/export
        /// </summary>
        public async Task<ApiResponse<object>> ExportBots()
        {
            return await GetAsync<object>("/admin/bot/export", useAdminAuth: true);
        }

        /// <summary>
        /// 获取 Bot 用户列表
        /// GET /app/admin/bot/users
        /// </summary>
        public async Task<ApiResponse<List<BotUserInfo>>> GetBotUsers()
        {
            return await GetAsync<List<BotUserInfo>>("/admin/bot/users", useAdminAuth: true);
        }

        #endregion

        #region 管理员用户管理接口

        /// <summary>
        /// 创建管理员
        /// POST /app/admin/users
        /// </summary>
        public async Task<ApiResponse<object>> CreateAdmin(string username, string password, string email = "", string role = "admin")
        {
            var req = new CreateAdminRequest { username = username, password = password, email = email, role = role };
            return await PostAsync<object>("/admin/users", req, useAdminAuth: true);
        }

        /// <summary>
        /// 获取用户列表
        /// GET /app/admin/users
        /// </summary>
        public async Task<ApiResponse<List<AdminUserInfo>>> GetUsers()
        {
            return await GetAsync<List<AdminUserInfo>>("/admin/users", useAdminAuth: true);
        }

        /// <summary>
        /// 获取用户详情
        /// GET /app/admin/users/{id}
        /// </summary>
        public async Task<ApiResponse<AdminUserInfo>> GetUser(uint userId)
        {
            return await GetAsync<AdminUserInfo>($"/admin/users/{userId}", useAdminAuth: true);
        }

        /// <summary>
        /// 更新用户余额
        /// PUT /app/admin/users/{id}/balance
        /// </summary>
        public async Task<ApiResponse<object>> UpdateUserBalance(uint userId, double balance, string reason = "")
        {
            var req = new UpdateBalanceRequest { balance = balance, reason = reason };
            return await PutAsync<object>($"/admin/users/{userId}/balance", req, useAdminAuth: true);
        }

        /// <summary>
        /// 封禁用户
        /// POST /app/admin/users/{id}/ban
        /// </summary>
        public async Task<ApiResponse<object>> BanUser(uint userId)
        {
            return await PostAsync<object>($"/admin/users/{userId}/ban", new { }, useAdminAuth: true);
        }

        /// <summary>
        /// 解封用户
        /// POST /app/admin/users/{id}/unban
        /// </summary>
        public async Task<ApiResponse<object>> UnbanUser(uint userId)
        {
            return await PostAsync<object>($"/admin/users/{userId}/unban", new { }, useAdminAuth: true);
        }

        /// <summary>
        /// 删除用户
        /// DELETE /app/admin/users/{id}
        /// </summary>
        public async Task<ApiResponse<object>> DeleteUser(uint userId)
        {
            return await DeleteAsync<object>($"/admin/users/{userId}", useAdminAuth: true);
        }

        #endregion

        #region 统计接口

        /// <summary>
        /// 获取游戏统计
        /// GET /app/admin/statistics/games
        /// </summary>
        public async Task<ApiResponse<GameStatisticsData>> GetGameStatistics()
        {
            return await GetAsync<GameStatisticsData>("/admin/statistics/games", useAdminAuth: true);
        }

        /// <summary>
        /// 获取玩家统计
        /// GET /app/admin/statistics/players
        /// </summary>
        public async Task<ApiResponse<PlayerStatisticsData>> GetPlayerStatistics()
        {
            return await GetAsync<PlayerStatisticsData>("/admin/statistics/players", useAdminAuth: true);
        }

        /// <summary>
        /// 获取轮次统计
        /// GET /app/admin/statistics/rounds
        /// </summary>
        public async Task<ApiResponse<RoundStatisticsData>> GetRoundStatistics()
        {
            return await GetAsync<RoundStatisticsData>("/admin/statistics/rounds", useAdminAuth: true);
        }

        /// <summary>
        /// 获取收入报告
        /// GET /app/admin/statistics/revenue
        /// </summary>
        public async Task<ApiResponse<RevenueReportData>> GetRevenueReport()
        {
            return await GetAsync<RevenueReportData>("/admin/statistics/revenue", useAdminAuth: true);
        }

        /// <summary>
        /// 获取游戏轮次历史
        /// GET /app/admin/gameRounds/history
        /// </summary>
        public async Task<ApiResponse<GameRoundHistoryData>> GetGameRoundsHistory(int page = 1, int limit = 20)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "page", page.ToString() },
                { "limit", limit.ToString() }
            };
            return await GetWithQueryAsync<GameRoundHistoryData>("/admin/gameRounds/history", queryParams, useAdminAuth: true);
        }

        #endregion
    }

    /// <summary>
    /// API 响应包装类（用于 JsonUtility 解析）
    /// </summary>
    [Serializable]
    internal class ApiResponseWrapper<T>
    {
        public int code;
        public string msg;
        public T data;
    }
}