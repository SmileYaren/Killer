using System.Collections.Generic;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Lean;
using UnityEngine;

/// <summary>
/// 入口控制
/// </summary>
public class GameEnterController : SingletonBehaviour<GameEnterController>
{
    public int defaultNum =200;
    
    public GameObject[] pointsCorner;


    void Start()
    {
        Root.Instance.gameManager.OnGameStateChanged += OnGameStateChange;
        Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdated;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        Root.Instance.gameManager.OnGameStateChanged -= OnGameStateChange;
        Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdated;
    }


    private void OnGameStateChange(GameManager.GameState obj)
    {
        
    }
    private void OnGameInfoUpdated(GameInfoData data)
    {
        var playMgr = PlayerManager.Instance;
        Debug.Log($"房间数量{data.roomList.Length} 用户lst count：{data.userList.Count} 批次： {data.round}  下注list count {data.betList.Count} 杀手房间：{data.killRoomId} 状态：{data.state}  加入的人数：{data.joinPeople } " +
                  $"最大人数：{data.maxPeople} 杀手上次：{data.lastKillRoom}  总奖池：{data.totalKillerAmount} 时间：{data.timer} 下注总额：{data.userAmount}");
        foreach (var item in data.userList)
        {
            Debug.Log($"{item.nickName}  {item.roomId}  {item.userId} {item.avatarId}  {item.amount}");
            int userId =int.Parse(item.userId) ;
            if (playMgr.agentIdToIndex.ContainsKey(userId))
            {
                playMgr. agents_[playMgr.agentIdToIndex[userId]].UpdateSelf(item);
            }
            else
            {
                CreateAgent(item,RandomPoint());
            }
        }

        foreach (var _room in data.roomList)
        {
            
        }
    }
    public List<GameAgent> allAgents = new List<GameAgent>();
    /// <summary>
    /// 生成所有玩家 在指定区域
    /// </summary>
    public void CreateAllPlayers()
    {
        for (int i = 0; i < defaultNum; i++)
        {
            // Root.Instance.CreateAgent(RandomPoint());

            // Debug.Log($"Created Agent  {i}");
        }
    }
    public GameObject agentPrefab;

    private Dictionary<int, GameAgent> m_agentMap = new Dictionary<int, GameAgent>();

    public void CreateAgent(UserInfoItem userInfoItem,UnityEngine.Vector2 position)
    {
        int sid = PlayerManager.Instance.Add(userInfoItem,position);
        if (sid >= 0)
        {
            GameObject go = LeanPool.Spawn(agentPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity);
            GameAgent ga = go.GetComponent<GameAgent>();
            // Assert.IsNotNull(ga);
            ga.sid = sid;
            m_agentMap.Add(sid, ga);
        }
    }

    private Vector2 RandomPoint()
    {
        float x = Random.Range(pointsCorner[0].transform.position.x, pointsCorner[1].transform.position.x);
        float y = Random.Range(pointsCorner[0].transform.position.y, pointsCorner[1].transform.position.y);
        return new  Vector2(x, y);
    }
    public GameAgent GetRandomAgent()
    {
        int random = Random.Range(0, m_agentMap.Count);
        return m_agentMap[random];
    }
  
}
