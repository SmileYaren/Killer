using System.Collections.Generic;
using UnityEngine;

public class EntityAgent
{
    public int id;
    public int gold;
    public int health;
    public UnityEngine.Vector2 Velocity;

    public Vector2 position_;
    public bool needDelete_;

    public EntityAgent(int sTotalID, Vector2 mouPosition)
    { 
        IsLocalPlayer = sTotalID==0;
        id = sTotalID;
        position_ = mouPosition;
    }

    public bool IsLocalPlayer { get; set; }
}
public class PlayerManager : SingletonBehaviour<PlayerManager>
{
    
    public Dictionary<int,int > agentIdToIndex = new Dictionary<int,int>();
    public Dictionary<int,int> agentIndexToID = new Dictionary<int,int>();
    internal IList<EntityAgent> agents_ = new List<EntityAgent>();

    private int s_totalID = 0;
    public int Add(UnityEngine.Vector2 mouPosition)
    {
        EntityAgent agent = new EntityAgent(s_totalID,mouPosition);
        agents_.Add(agent);
        s_totalID++;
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
        agentIdToIndex.Clear();
        agentIndexToID.Clear();

        for (int i = 0; i < agents_.Count; i++)
        {
            int agentNo = agents_[i].id;
            agentIdToIndex.Add(agentNo, i);
            agentIndexToID.Add(i, agentNo);
        }
    }
    public void Remove()
    {
        EntityAgent agent = agents_[0];
        agents_.Remove(agent);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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

    public EntityAgent GetAgent(int sid)
    {
        return agents_[agentIdToIndex[sid]];
    }

    public void SetAgentPosition(int sid, Vector3 transformPosition)
    {
        agents_[agentIdToIndex[sid]].position_ = transformPosition;
    }
}
