using System;
using System.Collections.Generic;
using Data;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Lean;
using Room;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// 游戏角色生成器，控制移动和游戏实体
/// </summary>
public class GameEnterController : SingletonBehaviour<GameEnterController>
{
    public int defaultNum =200;
    
    public GameObject[] pointsCorner;

    public GameObject agentPrefab;
    public List<GameAgent> allAgents = new List<GameAgent>();

    public GameObject objParentAgent;
    void Start()
    {
        Root.Instance.gameManager.OnGameStateChanged += OnGameStateChange;
        Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdated;
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        try
        {
            Root.Instance.gameManager.OnGameStateChanged -= OnGameStateChange;
            Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdated;
        }
        catch
        {
            
        }
       
    }


    private void OnGameStateChange(GameManager.GameState obj)
    {
        
    }
    private void OnGameInfoUpdated(GameInfoData data)
    {
        try
        {
            var playMgr = PlayerManager.Instance;
            data.roomList = data.roomList==null?new double[]{}:data.roomList;
            data.userList = data.userList==null?new():data.userList;
            data.betList = data.betList==null?new ():data.betList;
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
                    CreateAgent(item,RoomManager.Instance.GetRoomRandomPosition(item.roomId));
                }
            }

            foreach (var _room in data.roomList)
            {
            
            }

            foreach (var _betInfo in data.betList)
            {
                int roomID = _betInfo.roomId;
                _betInfo.nickNameList ??= new List<GameUser>();
        
                //重置房间数据
                if (RoomManager.Instance.roomsDic.ContainsKey(roomID))
                {
                    var room = RoomManager.Instance.roomsDic[roomID];
                    room.Clear();
                }
                else
                {
                    RoomManager.Instance.roomsDic[roomID] = new RoomEntity();
                }
                //更新房间玩家，并且加入房间
                foreach (var user in  _betInfo.nickNameList)//房间下注的玩家
                {
                    int userId = user.userId;
                    if (playMgr.agentIdToIndex.ContainsKey(userId))
                    {
                        playMgr.agents_[playMgr.agentIdToIndex[userId]].UpdateSelf(user);//更新自己的数据
                    }
                    else
                    {
                        CreateAgent(user,RoomManager.Instance.GetRoomRandomPosition(roomID));//创建并且更新玩家的数据，房间数据
                    }
                }
            }
    
        }
        catch(Exception exception)
        {
            Debug.LogError(exception.Message);
        }
        
    }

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


    private Dictionary<int, GameAgent> m_agentMap = new Dictionary<int, GameAgent>();

    public void CreateAgent(UserInfoItem userInfoItem,UnityEngine.Vector2 position)
    {
        int sid = PlayerManager.Instance.Add(int.Parse(userInfoItem.userId),userInfoItem.roomId,position);
        if (sid >= 0)
        {
            GameObject go = LeanPool.Spawn(agentPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity);
            GameAgent ga = go.GetComponent<GameAgent>();
            // Assert.IsNotNull(ga);
            ga.sid = sid;
            go.name = $"Agent_{sid}_{userInfoItem.nickName}";
            m_agentMap.Add(sid, ga);
        }
    }

    public void CreateAgent(GameUser data, UnityEngine.Vector2 position)
    {
        int sid = PlayerManager.Instance.Add(data.userId,data.room_Id,position);
        if (sid >= 0)
        {
            GameObject go = LeanPool.Spawn(agentPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity);
            GameAgent ga = go.GetComponent<GameAgent>();
            // Assert.IsNotNull(ga);
            ga.sid = sid;
            go.name = $"Agent_{sid}_{data.nickName}";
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

    /// <summary>
    /// 角色更换房间
    /// </summary>
    /// <param name="roomId"></param>
    /// <param name="userId"></param>
    /// <param name="targetRoomId"></param>
    public void ChangeRoom(int roomId,int userId,int targetRoomId)
    {
         var _player=m_agentMap[userId];
         _player.MoveImmiditately(targetRoomId);

         // gameManager.JoinRoom(roomId);
    }

    public GameAgent GetLocalPlayerAgent()
    {
        var id = GameDataManager.Instance.userInfo.id;
        if (m_agentMap.ContainsKey((int)id))
        {
            return m_agentMap[(int)id];
        }
        Debug.LogError("获取本地角色错误！");
        return null;
    }
}
