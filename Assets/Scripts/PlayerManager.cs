using System.Collections.Generic;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Room;
using UnityEngine;

public class PlayerEntity
{
    public int id;
    public int gold;
    public int health;
    public UnityEngine.Vector2 Velocity;

    public Vector2 position_;
    public bool needDelete_;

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
        if (tick > checkTime)
        {
            tick = 0;
            PlayerManager.Instance.Remove(this);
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
    public int Add(UserInfoItem userInfoItem,UnityEngine.Vector2 mouPosition)
    {
        int userId = int.Parse(userInfoItem.userId);
        PlayerEntity agent = new PlayerEntity(userId,userInfoItem.roomId,mouPosition);
        agents_.Add(agent);
        if(userInfoItem.roomId>0&&userInfoItem.roomId<9)
        RoomManager.Instance.AddUser(agent, userInfoItem.roomId);
        OnAddEvent();
        return agent.id;
    }
    private void OnAddEvent()
    {
        if(agents_.Count == 0)
            return;
        int index = agents_.Count - 1;
        int agentNo = agents_[index].id;
        agentIdToIndex.Add(agentNo, index);
        agentIndexToID.Add(index, agentNo);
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
        return agents_[agentIdToIndex[sid]];
    }

    public void SetAgentPosition(int sid, Vector3 transformPosition)
    {
        agents_[agentIdToIndex[sid]].position_ = transformPosition;
    }
}
