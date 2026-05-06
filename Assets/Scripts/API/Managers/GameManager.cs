using System;
using System.Collections.Generic;
using Data;
using UnityEngine;
using DTSGame.Client.Core;
using DTSGame.Client.Models;
using StateMacine;
using StateMacine.GameState;
using StateMacine.State;

namespace DTSGame.Client.Managers
{
    /// <summary>
    /// 游戏管理器 - 处理游戏核心逻辑和 WebSocket 通信
    /// </summary>
    public class GameManager: SingletonBehaviour<GameManager>
    {
        private readonly NetworkManager _network;
        private GameInfoData _currentGameInfo;
        private List<GameModeData> _gameModes;
        private double _userBalance;

        // 游戏状态
        public enum GameState
        {
            Idle = 0,
            Waiting = 1,
            Playing = 2,
            Settling = 3
        }

        // 事件
        public event Action<GameInfoData> OnGameInfoUpdated;
        public event Action<GameState> OnGameStateChanged;
        public event Action<int> OnCountdownUpdated;
        /// <summary>
        /// 杀手来了
        /// </summary>
        public event Action<int> OnKillRoomRevealed;
        public event Action<double, double> OnWinResult;  // inputAmount, winAmount
        public event Action<double, double> OnLoseResult; // inputAmount, loseAmount
        public event Action<double> OnBalanceUpdated;
        public event Action<string> OnGameEnded;
        /// <summary>
        /// 准备阶段开始
        /// </summary>
        public event Action<int> OnPreparePhaseStart;
        public event Action<int> OnGameStart;
        public event Action<BetResultData> OnBetConfirmed;

        
        // 房间管理事件
        public event Action<RoomInfoData> OnRoomInfoReceived;
        public event Action<RoomUpdatedData> OnRoomUpdated;
        public event Action<BetPlacedData> OnBetPlacedBroadcast;
        public event Action<BettingStoppedData> OnBettingStopped;
        public event Action<SelectRoomData> OnSelectRoom;

        /// <summary>
        /// 游戏信息
        /// </summary>
        public GameInfoData CurrentGameInfo => _currentGameInfo;
        /// <summary>
        /// 用户资产
        /// </summary>
        public double UserBalance => _userBalance;
        /// <summary>
        /// 当前服务器的游戏状态
        /// </summary>
        public GameState CurrentState { get; private set; } = GameState.Idle;

        /// <summary>
        /// 游戏状态机
        /// </summary>
        public GameStateManager gameStateManager { get; private set; }

        public GameManager()
        {
            _network = NetworkManager.Instance;
            gameStateManager = new GameStateManager();
            RegisterEvents();
            OnGameInfoUpdated+=GameInfoUpdated;
            OnGameStateChanged+=GameStateChanged;
            
        }

     
        /// <summary>
        /// 同步服务器状态后 更改客户端的状态
        /// </summary>
        /// <param name="_state"></param>

        private void GameStateChanged(GameState _state)
        {
            switch (_state)
            {
                case GameState.Idle:
                    gameStateManager.ChangeState( GmaeStateType.Idle);
                    break;
                case GameState.Waiting:
                    gameStateManager.ChangeState( GmaeStateType.Waitting);
                    break;
                case GameState.Playing:
                    gameStateManager.ChangeState( GmaeStateType.Playing);
                    break;
                case GameState.Settling:
                    gameStateManager.ChangeState( GmaeStateType.Settling);
                    break;
            }
        }

        private void GameInfoUpdated(GameInfoData obj)
        {

        }

        private void RegisterEvents()
        {
            _network.WebSocket.OnGameInfo += (data) =>
            {
                _currentGameInfo = data;
                CurrentState = (GameState)data.state;
                OnGameInfoUpdated?.Invoke(data);
                OnGameStateChanged?.Invoke(CurrentState);
                OnCountdownUpdated?.Invoke(data.timer);
            };

            _network.WebSocket.OnGameModeInfo += (modes) =>
            {
                _gameModes = modes;
            };

            _network.WebSocket.OnPreparePhaseStart += (data) =>
            {
                CurrentState = GameState.Waiting;
                OnPreparePhaseStart?.Invoke(data.timer);
                OnGameStateChanged?.Invoke(CurrentState);
            };

            _network.WebSocket.OnGameStart += (data) =>
            {
                CurrentState = GameState.Playing;
                OnGameStart?.Invoke(data.timer);
                OnGameStateChanged?.Invoke(CurrentState);
            };

            _network.WebSocket.OnKillResult += (data) =>
            {
                OnKillRoomRevealed?.Invoke(data.killRoomId);
            };

            _network.WebSocket.OnWinResult += (data) =>
            {
                OnWinResult?.Invoke(data.inputAmount, data.amount);
            };

            _network.WebSocket.OnLoseResult += (data) =>
            {
                OnLoseResult?.Invoke(data.inputAmount, data.amount);
            };

            _network.WebSocket.OnBetResult += (data) =>
            {
                OnBetConfirmed?.Invoke(data);
            };

            _network.WebSocket.OnUserAssetUpdate += (balance) =>
            {
                _userBalance = balance;
                OnBalanceUpdated?.Invoke(balance);
            };

            _network.WebSocket.OnGameEnd += (data) =>
            {
                CurrentState = GameState.Idle;
                OnGameEnded?.Invoke(data.message);
                OnGameStateChanged?.Invoke(CurrentState);
            };
            
            // 房间管理事件
            _network.WebSocket.OnRoomInfo += (data) =>
            {
                OnRoomInfoReceived?.Invoke(data);
            };

            _network.WebSocket.OnRoomUpdated += (data) =>
            {
                OnRoomUpdated?.Invoke(data);
            };

            _network.WebSocket.OnBetPlaced += (data) =>
            {
                OnBetPlacedBroadcast?.Invoke(data);
            };

            _network.WebSocket.OnBettingStopped += (data) =>
            {
                OnBettingStopped?.Invoke(data);
            };
            _network.WebSocket.OnSelectRooom += (data) =>
            {
                OnSelectRoom?.Invoke(data);
            };
        }

        /// <summary>
        /// 连接到游戏
        /// </summary>
        public void ConnectToGame(Action onSuccess,Action<AuthResultData>  authorFinish)
        {
            Debug.Log("web socket connect to game");
            string token = PlayerPrefs.GetString("auth_token", "");
            if (string.IsNullOrEmpty(token))
            {
                Debug.LogError("[GameManager] No auth token available");
                return;
            }

            _network.ConnectToGame(token,onSuccess,authorFinish);
        }

        /// <summary>
        /// 断开游戏连接
        /// </summary>
        public void DisconnectFromGame()
        {
            _network.DisconnectFromGame();
            CurrentState = GameState.Idle;
        }

        /// <summary>
        /// 加入房间
        /// </summary>
        public void JoinRoom(int roomId)
        {
            if (roomId < 1 || roomId > 8)
            {
                Debug.LogError("[GameManager] Invalid room ID. Must be  1-8.");
                return;
            }

            GameDataManager.Instance.roomId = roomId;
            _network.JoinRoom(roomId);
        }

        /// <summary>
        /// 玩家确认投注金额
        /// </summary>
        public void OnConfirmBetNumber(double betNumber)
        {
            PlaceBet(betNumber);
        }
        /// <summary>
        /// 投注
        /// </summary>
        public void PlaceBet(double amount)
        {
            if (amount <= 0)
            {
                Debug.LogError("[GameManager] Invalid bet amount.");
                return;
            }

            if (amount > _userBalance)
            {
                Debug.LogError("[GameManager] Insufficient balance.");
                return;
            }

            _network.PlaceBet(amount);
        }

        /// <summary>
        /// 获取杀手房间统计（HTTP）
        /// </summary>
        public async void GetKillRoomStats(Action<ApiResponse<KillRoomStatsData>> callback)
        {
            var response = await _network.Api.GetKillRoomStats();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取杀手房间记录（HTTP）
        /// </summary>
        public async void GetKillRoomRecords(int page, int pageSize, Action<ApiResponse<PaginatedData<KillRoomRecord>>> callback)
        {
            var response = await _network.Api.GetKillRoomRecords(page, pageSize);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取杀手轮次记录（HTTP）
        /// </summary>
        public async void GetKillRoundRecords(int page, int pageSize, Action<ApiResponse<PaginatedData<KillRoundRecord>>> callback)
        {
            var response = await _network.Api.GetKillRoundRecords(page, pageSize);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取用户资产（HTTP）
        /// </summary>
        public async void GetPlayAsset(Action<ApiResponse<PlayAssetData>> callback)
        {
            var response = await _network.Api.GetPlayAsset();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取用户游戏记录（HTTP）
        /// </summary>
        public async void GetPlayRecords(int page, int pageSize, Action<ApiResponse<PaginatedData<PlayRecordItem>>> callback)
        {
            var response = await _network.Api.GetPlayRecords(page, pageSize);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取游戏历史（HTTP）
        /// </summary>
        public async void GetGameHistory(int page, int limit, Action<ApiResponse<GameHistoryData>> callback)
        {
            var response = await _network.Api.GetGameHistory(page, limit);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取用户统计（HTTP）
        /// </summary>
        public async void GetUserStatistics(Action<ApiResponse<UserStatisticsData>> callback)
        {
            var response = await _network.Api.GetUserStatistics();
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取游戏轮次详情（HTTP）
        /// </summary>
        public async void GetGameRoundDetail(string roundId, Action<ApiResponse<GameRoundDetailData>> callback)
        {
            var response = await _network.Api.GetGameRoundDetail(roundId);
            callback?.Invoke(response);
        }

   
    }
}