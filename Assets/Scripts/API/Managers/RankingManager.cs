using System;
using System.Collections.Generic;
using UnityEngine;
using DTSGame.Client.Core;
using DTSGame.Client.Models;

namespace DTSGame.Client.Managers
{
    /// <summary>
    /// 排行榜管理器 - 处理排行榜相关 API
    /// </summary>
    public class RankingManager
    {
        private readonly NetworkManager _network;

        public RankingManager()
        {
            _network = NetworkManager.Instance;
        }

        /// <summary>
        /// 获取上期排行榜
        /// </summary>
        public async void GetLastRanking(int page, int pageSize, Action<ApiResponse<PaginatedData<RankingItem>>> callback)
        {
            var response = await _network.Api.GetLastRankingList(page, pageSize);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取本期排行榜
        /// </summary>
        public async void GetNowRanking(int page, int pageSize, Action<ApiResponse<PaginatedData<RankingItem>>> callback)
        {
            var response = await _network.Api.GetNowRankingList(page, pageSize);
            callback?.Invoke(response);
        }

        /// <summary>
        /// 获取躲避值统计
        /// </summary>
        public async void GetAvoidValue(Action<ApiResponse<AvoidValueData>> callback)
        {
            var response = await _network.Api.GetAvoidValue();
            callback?.Invoke(response);
        }
    }
}