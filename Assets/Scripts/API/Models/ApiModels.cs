using System;
using System.Collections.Generic;

namespace DTSGame.Client.Models
{
    // ==================== 通用响应模型 ====================

    /// <summary>
    /// 通用 API 响应
    /// </summary>
    [Serializable]
    public class ApiResponse<T>
    {
        public int code;
        public string msg;
        public T data;
    }

    /// <summary>
    /// 分页数据
    /// </summary>
    [Serializable]
    public class PaginatedData<T>
    {
        public List<T> list;
        public long total;
        public int page;
        public int page_size;
        public long total_page;
    }

    // ==================== 认证相关 ====================

    /// <summary>
    /// 生成 Token 请求
    /// </summary>
    [Serializable]
    public class GenerateTokenRequest
    {
        public string username;
    }

    /// <summary>
    /// Token 响应数据
    /// </summary>
    [Serializable]
    public class TokenResponseData
    {
        public string token;
        public UserInfo user;
    }

    /// <summary>
    /// 用户信息
    /// </summary>
    [Serializable]
    public class UserInfo
    {
        public uint id;
        public string username;
        public double balance;
        public bool is_new;
    }

    /// <summary>
    /// 验证 Token 请求
    /// </summary>
    [Serializable]
    public class ValidateTokenRequest
    {
        public string token;
    }

    // ==================== 系统相关 ====================

    /// <summary>
    /// 版本检查请求
    /// </summary>
    [Serializable]
    public class VersionCheckRequest
    {
        public string platform;
        public string version;
    }

    /// <summary>
    /// 版本检查响应
    /// </summary>
    [Serializable]
    public class VersionCheckData
    {
        public string platform;
        public string latest_version;
        public string current_version;
        public bool force_update;
        public string download_url;
        public string description;
        public bool need_update;
    }

    /// <summary>
    /// 协议请求
    /// </summary>
    [Serializable]
    public class AgreementRequest
    {
        public string type;
        public string language;
    }

    /// <summary>
    /// 协议响应
    /// </summary>
    [Serializable]
    public class AgreementData
    {
        public string type;
        public string title;
        public string content;
        public string language;
        public string version;
    }

    // ==================== 游戏相关 ====================

    /// <summary>
    /// 分页请求
    /// </summary>
    [Serializable]
    public class PaginationRequest
    {
        public int page = 1;
        public int page_size = 20;
    }

    /// <summary>
    /// 杀手房间统计
    /// </summary>
    [Serializable]
    public class KillRoomStatsItem
    {
        public int killer_room;
        public long kill_count;
    }

    /// <summary>
    /// 杀手房间统计响应
    /// </summary>
    [Serializable]
    public class KillRoomStatsData
    {
        public List<KillRoomStatsItem> list;
        public int total;
    }

    /// <summary>
    /// 杀手房间记录
    /// </summary>
    [Serializable]
    public class KillRoomRecord
    {
        public string round_id;
        public int killer_room;
        public double total_amount;
        public double kill_amount;
        public string created_at;
    }

    /// <summary>
    /// 杀手轮次记录
    /// </summary>
    [Serializable]
    public class KillRoundRecord
    {
        public string round_id;
        public int killer_room;
        public int player_count;
        public int winner_count;
        public string created_at;
    }

    /// <summary>
    /// 用户资产数据
    /// </summary>
    [Serializable]
    public class PlayAssetData
    {
        public double totalInput;
        public double totalGain;
    }

    /// <summary>
    /// 游戏记录
    /// </summary>
    [Serializable]
    public class PlayRecordItem
    {
        public string round;
        public int roomId;
        public int killRoomId;
        public double inputAssets;
        public double rewardAssets;
        public int playStatus;
        public string createdTime;
    }

    // ==================== 排行榜相关 ====================

    /// <summary>
    /// 排行榜条目
    /// </summary>
    [Serializable]
    public class RankingItem
    {
        public int rank;
        public uint user_id;
        public string nickname;
        public double win_amount;
        public double bet_amount;
        public int win_count;
        public int game_count;
        public double avoid_value;
        public string wallet_addr;
    }

    /// <summary>
    /// 躲避值数据
    /// </summary>
    [Serializable]
    public class AvoidValueData
    {
        public string date;
        public double avoid_value;
        public int user_count;
    }

    // ==================== 游戏历史相关 ====================

    /// <summary>
    /// 游戏历史记录
    /// </summary>
    [Serializable]
    public class GameHistoryRecord
    {
        public uint id;
        public uint user_id;
        public string round_id;
        public int room_id;
        public double bet_amount;
        public double win_amount;
        public double net_profit;
        public bool is_winner;
        public int killer_room;
        public string created_at;
    }

    /// <summary>
    /// 游戏历史响应
    /// </summary>
    [Serializable]
    public class GameHistoryData
    {
        public List<GameHistoryRecord> records;
        public PaginationInfo pagination;
        public GameStatistics statistics;
    }

    /// <summary>
    /// 分页信息
    /// </summary>
    [Serializable]
    public class PaginationInfo
    {
        public int page;
        public int limit;
        public long total_count;
        public long total_pages;
    }

    /// <summary>
    /// 游戏统计
    /// </summary>
    [Serializable]
    public class GameStatistics
    {
        public long total_games;
        public double total_bets;
        public double total_wins;
        public double total_profit;
        public double win_rate;
        public long win_games;
    }

    /// <summary>
    /// 用户统计响应
    /// </summary>
    [Serializable]
    public class UserStatisticsData
    {
        public OverallStats overall_stats;
        public List<RecentStatsItem> recent_stats;
    }

    /// <summary>
    /// 总体统计
    /// </summary>
    [Serializable]
    public class OverallStats
    {
        public long total_games;
        public double total_bets;
        public double total_wins;
        public double total_profit;
        public long win_games;
        public long lose_games;
        public double win_rate;
        public double avg_bet_amount;
        public double avg_win_amount;
        public double max_win;
        public double max_loss;
    }

    /// <summary>
    /// 近期统计
    /// </summary>
    [Serializable]
    public class RecentStatsItem
    {
        public string date;
        public long games;
        public double total_bets;
        public double total_wins;
        public double net_profit;
    }

    /// <summary>
    /// 游戏轮次详情
    /// </summary>
    [Serializable]
    public class GameRoundDetailData
    {
        public object round_detail;
        public List<object> player_records;
        public int players_count;
    }

    // ==================== 管理员相关 ====================

    /// <summary>
    /// 管理员登录请求
    /// </summary>
    [Serializable]
    public class AdminLoginRequest
    {
        public string username;
        public string password;
    }

    /// <summary>
    /// 管理员登录响应
    /// </summary>
    [Serializable]
    public class AdminLoginData
    {
        public string token;
        public uint admin_id;
        public string username;
        public string role;
        public string email;
        public string expires_at;
    }

    /// <summary>
    /// 管理员信息
    /// </summary>
    [Serializable]
    public class AdminProfileData
    {
        public uint admin_id;
        public string username;
        public string email;
        public string role;
        public string last_login_at;
        public string login_ip;
        public string created_at;
    }

    /// <summary>
    /// 修改密码请求
    /// </summary>
    [Serializable]
    public class ChangePasswordRequest
    {
        public string old_password;
        public string new_password;
    }

    /// <summary>
    /// 创建管理员请求
    /// </summary>
    [Serializable]
    public class CreateAdminRequest
    {
        public string username;
        public string password;
        public string email;
        public string role;
    }

    // ==================== 游戏配置相关 ====================

    /// <summary>
    /// 游戏配置
    /// </summary>
    [Serializable]
    public class GameConfigData
    {
        public int id;
        public int game_duration_seconds;
        public int countdown_threshold;
        public int result_display_seconds;
        public int min_players_to_start;
        public int min_bets_required;
        public bool auto_start_if_no_bets;
        public int max_players;
        public int max_wait_time;
        public double kill_room_bonus;
        public double platform_fee;
        public double min_bet_amount;
        public double max_bet_amount;
        public bool allow_room_change;
        public bool allow_bet_increase;
        public int status;
        public string created_at;
        public string updated_at;
    }

    /// <summary>
    /// 更新游戏配置请求
    /// </summary>
    [Serializable]
    public class UpdateGameConfigRequest
    {
        public int game_duration_seconds;
        public int countdown_threshold;
        public int result_display_seconds;
        public int min_players_to_start;
        public int min_bets_required;
        public bool auto_start_if_no_bets;
        public int max_players;
        public int max_wait_time;
        public double kill_room_bonus;
        public double platform_fee;
        public double min_bet_amount;
        public double max_bet_amount;
        public bool allow_room_change;
        public bool allow_bet_increase;
    }

    /// <summary>
    /// 设置手动杀手房间请求
    /// </summary>
    [Serializable]
    public class SetManualKillerRoomRequest
    {
        public int room_number;
    }

    /// <summary>
    /// 手动控制数据
    /// </summary>
    [Serializable]
    public class ManualControlData
    {
        public uint id;
        public int killer_room;
        public bool is_used;
        public string created_by;
        public string created_at;
    }

    /// <summary>
    /// 设置手动杀手房间响应
    /// </summary>
    [Serializable]
    public class SetManualKillerRoomData
    {
        public uint control_id;
        public int room_number;
        public string created_by;
        public string created_at;
    }

    // ==================== Bot 相关 ====================

    /// <summary>
    /// Bot 配置
    /// </summary>
    [Serializable]
    public class BotConfigData
    {
        public bool enabled;
        public int min_count;
        public int max_count;
        public int join_interval_min;
        public int join_interval_max;
        public double min_bet;
        public double max_bet;
        public int think_time_min;
        public int think_time_max;
    }

    /// <summary>
    /// 更新 Bot 配置请求
    /// </summary>
    [Serializable]
    public class UpdateBotConfigRequest
    {
        public bool enabled;
        public int min_count;
        public int max_count;
        public int join_interval_min;
        public int join_interval_max;
        public double min_bet;
        public double max_bet;
        public int think_time_min;
        public int think_time_max;
    }

    /// <summary>
    /// Bot 统计
    /// </summary>
    [Serializable]
    public class BotStatsData
    {
        public int total_bots;
        public int active_bots;
        public int online_bots;
        public double total_bets;
        public double total_wins;
        public double total_losses;
    }

    /// <summary>
    /// 设置 Bot 数量请求
    /// </summary>
    [Serializable]
    public class SetBotCountRequest
    {
        public int count;
    }

    /// <summary>
    /// 批量创建 Bot 请求
    /// </summary>
    [Serializable]
    public class BatchCreateBotsRequest
    {
        public int count;
    }

    /// <summary>
    /// Bot 用户信息
    /// </summary>
    [Serializable]
    public class BotUserInfo
    {
        public uint id;
        public string nickname;
        public double balance;
        public int status;
        public string created_at;
    }

    // ==================== 用户管理相关 ====================

    /// <summary>
    /// 用户管理信息
    /// </summary>
    [Serializable]
    public class AdminUserInfo
    {
        public uint id;
        public string nickname;
        public double balance;
        public int status;
        public string wallet_addr;
        public string phone;
        public string invite_code;
        public string created_at;
        public string updated_at;
    }

    /// <summary>
    /// 更新余额请求
    /// </summary>
    [Serializable]
    public class UpdateBalanceRequest
    {
        public double balance;
        public string reason;
    }

    // ==================== 统计相关 ====================

    /// <summary>
    /// 游戏统计数据
    /// </summary>
    [Serializable]
    public class GameStatisticsData
    {
        public long total_rounds;
        public long total_players;
        public double total_bets;
        public double total_wins;
        public double platform_revenue;
        public string period;
    }

    /// <summary>
    /// 玩家统计数据
    /// </summary>
    [Serializable]
    public class PlayerStatisticsData
    {
        public long total_players;
        public long active_players;
        public long new_players_today;
        public double avg_bet_per_player;
        public double avg_win_per_player;
    }

    /// <summary>
    /// 轮次统计数据
    /// </summary>
    [Serializable]
    public class RoundStatisticsData
    {
        public long total_rounds;
        public long completed_rounds;
        public long cancelled_rounds;
        public double avg_players_per_round;
        public double avg_bets_per_round;
    }

    /// <summary>
    /// 收入报告
    /// </summary>
    [Serializable]
    public class RevenueReportData
    {
        public double total_revenue;
        public double today_revenue;
        public double this_week_revenue;
        public double this_month_revenue;
        public List<RevenueItem> revenue_details;
    }

    /// <summary>
    /// 收入明细
    /// </summary>
    [Serializable]
    public class RevenueItem
    {
        public string date;
        public double amount;
        public string category;
    }

    /// <summary>
    /// 游戏轮次历史
    /// </summary>
    [Serializable]
    public class GameRoundHistoryData
    {
        public List<GameRoundItem> rounds;
        public PaginationInfo pagination;
    }

    /// <summary>
    /// 游戏轮次条目
    /// </summary>
    [Serializable]
    public class GameRoundItem
    {
        public uint id;
        public string round_id;
        public int round_num;
        public int killer_room;
        public int status;
        public int total_players;
        public double total_bets;
        public int winners;
        public string created_at;
    }
}