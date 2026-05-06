using System;
using System.Collections.Generic;

namespace DTSGame.Client.Models
{
    // ==================== WebSocket 消息码 ====================

    /// <summary>
    /// 客户端消息码
    /// </summary>
    public static class ClientMessageCode
    {
        public const int Auth = 1001;       // 鉴权消息
        public const int Game = 1002;       // 游戏消息
        public const int Connect = 1003;    // 连接消息
        public const int Room = 1004;       // 进入房间消息
        public const int Bet = 1005;        // 投注消息
        public const int Heart = 1006;      // 心跳消息
        public const int OpenBox = 1007;    // 开宝箱消息
        public const int IMSend = 1008;     // IM消息发送
        public const int Error = -1;        // 错误消息
    }

    /// <summary>
    /// 服务器消息码
    /// </summary>
    public static class ServerMessageCode
    {
        public const int AuthResult = 3001;             // 鉴权信息
        public const int GameResult = 3011;             // 游戏状态信息
        public const int ChooseResult = 3021;           // 当前游戏模式信息
        public const int PreparePhaseStart = 3030;      // 准备阶段开始
        public const int StartResult = 3031;            // 游戏开始
        public const int SysSendResult = 3032;          // 系统推送游戏信息
        public const int BetResult = 3035;              // 投注消息
        public const int SelectRoomResult = 3036;        // 投注消息
        public const int KillResult = 3041;             // 杀手进入游戏
        public const int WinResult = 3042;              // 躲避杀手成功
        public const int LoseResult = 3043;             // 躲避杀手失败
        public const int EndResult = 3051;              // 游戏结束
        public const int BoxResult = 3061;              // 宝箱消息
        public const int BoxOpenResult = 3062;          // 宝箱开启结果
        public const int UserAssetMessage = 3071;       // 用户资产消息
        public const int IMMessageResult = 3072;        // IM聊天消息结果
        public const int IMMessage = 3073;              // IM聊天消息
        public const int C2CGoodsPaySuccess = 3074;     // C2C支付成功
        public const int C2CGoodsSendSuccess = 3075;    // C2C发货成功
        public const int C2CGoodsBuyMsg = 3076;         // C2C购买

        // 房间管理消息码（golang版本扩展）
        public const int RoomInfo = 3085;               // 房间信息（发送给单个玩家）
        public const int RoomUpdated = 3086;            // 房间更新广播
        public const int BetPlaced = 3087;              // 下注广播
        public const int BettingStopped = 3088;         // 停止下注广播
    }

    // ==================== WebSocket 消息结构 ====================

    /// <summary>
    /// WebSocket 消息（通用）
    /// 注意：JsonUtility 不支持 object 类型，也不支持将 JSON 对象直接映射到 string 字段。
    /// 所以这里只解析 code，data 通过手动提取原始 JSON 中的 data 值来获取。
    /// </summary>
    [Serializable]
    public class WSMessage
    {
        public int code;
    }

    /// <summary>
    /// WebSocket 请求消息
    /// </summary>
    [Serializable]
    public class WSRequest
    {
        public int code;
        public string token;
        public int gameType;
        public int roomId;
        public double betAmount;
    }

    /// <summary>
    /// 客户端认证消息
    /// </summary>
    [Serializable]
    public class ClientAuthMessage
    {
        public int code = ClientMessageCode.Auth;
        public string token;
    }

    /// <summary>
    /// 客户端游戏信息请求
    /// </summary>
    [Serializable]
    public class ClientGameMessage
    {
        public int code = ClientMessageCode.Game;
    }

    /// <summary>
    /// 客户端连接游戏消息
    /// </summary>
    [Serializable]
    public class ClientConnectMessage
    {
        public int code = ClientMessageCode.Connect;
    }

    /// <summary>
    /// 客户端选择房间消息
    /// </summary>
    [Serializable]
    public class ClientRoomMessage
    {
        public int code = ClientMessageCode.Room;
        public int roomId;
    }

    /// <summary>
    /// 客户端投注消息
    /// </summary>
    [Serializable]
    public class ClientBetMessage
    {
        public int code = ClientMessageCode.Bet;
        public double betAmount;
    }

    /// <summary>
    /// 客户端心跳消息
    /// </summary>
    [Serializable]
    public class ClientHeartMessage
    {
        public int code = ClientMessageCode.Heart;
    }

    // ==================== 服务器推送消息数据 ====================

    /// <summary>
    /// 认证结果数据
    /// </summary>
    [Serializable]
    public class AuthResultData
    {
        public uint user_id;
    }

    /// <summary>
    /// 游戏信息数据（3032 系统推送）
    /// </summary>
    [Serializable]
    public class GameInfoData
    {
        public int round;
        public int state;
        public int timer;
        public int killRoomId;
        public int lastKillRoom;
        public int joinPeople;
        public int maxPeople;
        public string totalKillerAmount;
        public double userAmount;
        public List<UserInfoItem> userList;
        public List<RoomBetInfo> betList;
        public double[] roomList;
    }


    /// <summary>
    /// 用户信息
    /// </summary>
    [Serializable]
    public class UserInfoItem
    {
        public string userId;
        public string nickName;
        public int roomId;
        public double amount;
        public int avatarId;
    }
    //UserID     uint      `json:"userId"`            // 前端期望：数字或字符串都可以
    // Nickname   string    `json:"nickName"`          // 注意：前端期望驼峰命名
    // RoomID     int       `json:"room_id,omitempty"` // 前端会自动添加此字段
    // Amount     float64   `json:"amount"`            // 前端期望：用户投注金额
    // WalletAddr string    `json:"wallet_addr,omitempty"`
    // AvatarID   int       `json:"avatar_id,omitempty"`
    // LastActive time.Time `json:"last_active,omitempty"`
    // InGame     bool      `json:"in_game,omitempty"` // true: 参与游戏, false: 等待区
    [Serializable]
    public class GameUser
    {
        public int userId;
        public string nickName;
        /// <summary>
        /// 服务器没有传 保留
        /// </summary>
        public int room_Id;
        public double amount;
        public string wallet_addr;
        public string avatar_id;
        public bool in_game;

    }
    /// <summary>
    /// 房间下注信息
    /// </summary>
    [Serializable]
    public class RoomBetInfo
    {
        public int roomId;
        public double totalAmount;
        public List<GameUser> nickNameList;
    }

    /// <summary>
    /// 游戏开始数据（3031）
    /// </summary>
    [Serializable]
    public class GameStartData
    {
        public int state;
        public int timer;
    }

    /// <summary>
    /// 准备阶段开始数据（3030）
    /// </summary>
    [Serializable]
    public class PreparePhaseStartData
    {
        public int state;
        public int timer;
    }

    /// <summary>
    /// 杀手进入游戏数据（3041）
    /// </summary>
    [Serializable]
    public class KillResultData
    {
        public int killRoomId;
    }

    /// <summary>
    /// 获胜数据（3042）
    /// </summary>
    [Serializable]
    public class WinResultData
    {
        public double inputAmount;
        public double amount;
        public int hideStatus;
    }

    /// <summary>
    /// 失败数据（3043）
    /// </summary>
    [Serializable]
    public class LoseResultData
    {
        public double inputAmount;
        public double amount;
        public int hideStatus;
    }

    /// <summary>
    /// 投注结果数据（3035）
    /// </summary>
    [Serializable]
    public class BetResultData
    {
        public double amount;
        public int roomId;
        public string userId;
    }

    /// <summary>
    /// 用户资产数据（3071）
    /// </summary>
    [Serializable]
    public class UserAssetData
    {
        public double balance;
    }

    /// <summary>
    /// 游戏结束数据（3051）
    /// </summary>
    [Serializable]
    public class EndResultData
    {
        public string message;
    }

    /// <summary>
    /// 游戏模式信息（3021）
    /// </summary>
    [Serializable]
    public class GameModeData
    {
        public int gameType;
        public int status;
        public int userNum;
        public int openNum;
    }

    /// <summary>
    /// 错误消息数据
    /// </summary>
    [Serializable]
    public class ErrorData
    {
        public string error;
    }

    // ==================== 房间管理消息数据（3085-3088） ====================

    /// <summary>
    /// 房间信息数据（3085）
    /// </summary>
    [Serializable]
    public class RoomInfoData
    {
        public int room_number;
        public int player_count;
        public int max_players;
        public double bet_amount;
        public int bet_count;
        public bool is_active;
    }

    /// <summary>
    /// 房间更新数据（3086）
    /// </summary>
    [Serializable]
    public class RoomUpdatedData
    {
        public int room_number;
        public int player_count;
        public double bet_amount;
        public int bet_count;
    }

    /// <summary>
    /// 下注广播数据（3087）
    /// </summary>
    [Serializable]
    public class BetPlacedData
    {
        public string user_id;
        public int room_number;
        public double amount;
        public long timestamp;
    }

    /// <summary>
    /// 停止下注数据（3088）
    /// </summary>
    [Serializable]
    public class BettingStoppedData
    {
        public long timestamp;
    }
    /// <summary>
    /// 房间选择结果数据（3036）
    /// </summary>
    [Serializable]
    public class SelectRoomData
    {
        public int roomId;
        public int userId;
    }
}
