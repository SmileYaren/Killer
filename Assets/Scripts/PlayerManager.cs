using System.Collections.Generic;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Room;
using UnityEngine;

public class PlayerEntity
{
    /// <summary>
    /// 用户id
    /// </summary>
    public int id;
    public int gold;
    public int health;
    public UnityEngine.Vector2 Velocity;

    /// <summary>
    /// 世界位置
    /// </summary>
    public Vector2 position_;
    public bool needDelete_;

    /// <summary>
    /// 当前房间号
    /// </summary>
    public int curRoomId;
    private int checkTime = 10;
    private int tick = 0;
    public PlayerEntity(int sTotalID, int roomId, Vector2 mouPosition)
    { 
        IsLocalPlayer = sTotalID==0;
        id = sTotalID;
        position_ = mouPosition;
    }

    public bool IsLocalPlayer { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    public void UpdateSelf(UserInfoItem item)
    {
        Tick();
    }

    public void UpdateSelf(GameUser user)
    {

        if (user.room_Id != curRoomId)
        {
            //更换房间
            curRoomId = user.room_Id;
            // RoomManager.Instance.ChangePlayerRoom(curRoomId,user.userId,user.room_Id);
            GameEnterController.Instance.ChangeRoom(curRoomId,user.userId,user.room_Id);
        }
        Tick();
    }

    private void Tick()
    {
        if (tick > checkTime)
        {
            tick = 0;
            // PlayerManager.Instance.Remove(this);
        }
        tick++;
    }
}
public class PlayerManager : SingletonBehaviour<PlayerManager>
{
    
    public Dictionary<int,int > agentIdToIndex = new Dictionary<int,int>();
    public Dictionary<int,int> agentIndexToID = new Dictionary<int,int>();
    internal IList<PlayerEntity> agents_ = new List<PlayerEntity>();

    private int s_totalID = 0;

   

   

    public int Add(UnityEngine.Vector2 mouPosition)
    {
        PlayerEntity agent = new PlayerEntity(s_totalID,0,mouPosition);
        agents_.Add(agent);
        s_totalID++;
        OnAddEvent();
        return agent.id;
    }
    public int Add(int userID,int roomID,UnityEngine.Vector2 mouPosition)
    {

        if (agentIdToIndex.ContainsKey(userID))
        {
            Debug.LogError($"已经包含角色id {userID}!");
            return -1;
        }
        PlayerEntity agent = new PlayerEntity(userID,roomID,mouPosition);
        
        // int index = agents_.Count - 1;
        // int agentNo = agents_[index].id;
        agentIdToIndex.Add(userID, agents_.Count);
        agentIndexToID.Add(agents_.Count, userID);
        agents_.Add(agent);
        if(roomID>=0&&roomID<9)
            RoomManager.Instance.AddUser(agent,roomID);

        return agent.id;
    }
    private void OnAddEvent()
    {
        if(agents_.Count == 0)
            return;

    }
    private void UpdateDeleteAgent()
    {
        bool isDelete = false;
        for (int i = agents_.Count - 1; i >= 0; i--)
        {
            if (agents_[i].needDelete_)
            {
                agents_.RemoveAt(i);
                isDelete = true;
            }
        }
        if (isDelete)
            OnRemoveEvent();
    }
    private void OnRemoveEvent()
    {
        // agentIdToIndex.Clear();
        // agentIndexToID.Clear();
        //
        // for (int i = 0; i < agents_.Count; i++)
        // {
        //     int agentNo = agents_[i].id;
        //     agentIdToIndex.Add(agentNo, i);
        //     agentIndexToID.Add(i, agentNo);
        // }
    }
    public void Remove(PlayerEntity entity)
    {
        var  index = agentIdToIndex[entity.id];
        agentIdToIndex.Remove(entity.id);
        agentIndexToID.Remove(index);
        agents_.Remove(entity);
        OnRemoveEvent();
    }


    public Vector2 GetAgentPosition(int sid)
    {
        return agents_[agentIdToIndex[sid]].position_;
    }

    public Vector2 GetAgentPrefVelocity(int sid)
    {
        return agents_[agentIdToIndex[sid]].Velocity;
    }

    public void SetAgentPrefVelocity(int sid, Vector2 vel)
    {
        agents_[agentIdToIndex[sid]].Velocity = vel;
    }

    public PlayerEntity GetAgent(int sid)
    {
        if (!agentIdToIndex.ContainsKey(sid))
        {
            return null;
        }
        return agents_[agentIdToIndex[sid]];
    }

    public void SetAgentPosition(int sid, Vector3 transformPosition)
    {
        agents_[agentIdToIndex[sid]].position_ = transformPosition;
    }
}
