using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Room;
using UnityEngine;
using Random = System.Random;
using Vector2 = UnityEngine.Vector2;

public class GameAgent : MonoBehaviour
{
    [HideInInspector] public int sid = -1;

    public bool isNav = true;
    /** Random number generator. */
    private Random m_random = new Random();
    // Use this for initialization
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        return;
        if(!isNav)return;
        PlayerEntity agent = PlayerManager.Instance.GetAgent(sid);
        if(agent==null)return;
        if (!agent.IsLocalPlayer)
        {
            return;
        }
        if (sid >= 0)
        {
            Vector2 pos = PlayerManager.Instance.GetAgentPosition(sid);;
            Vector2 vel = PlayerManager.Instance.GetAgentPrefVelocity(sid);
            // transform.position = new Vector3(pos.x, pos.y, transform.position.z);
            // if (Math.Abs(vel.x) > 0.01f && Math.Abs(vel.y) > 0.01f)
            //     //以Y轴为移动朝向
            //     transform.up = new Vector3(vel.x, vel.y, 0).normalized;
        }

        if (!Input.GetMouseButton(1))//如果没有按下右键的话, 就不给予速度向量
        {
           PlayerManager.Instance.SetAgentPrefVelocity(sid, new Vector2(0, 0));
            return;
        }
        Vector2 goal =Root.Instance.mousePosition- PlayerManager.Instance.GetAgentPosition(sid);;
        
        if (Math.Sqrt(goal.x * goal.x + goal.y * goal.y) > 1)
        {
            Vector3 nor = Vector3.Normalize(goal);
            PlayerManager.Instance.SetAgentPrefVelocity(sid,nor);
           
            Debug.Log($"goal:{goal}  {nor}");
            //transform 移动
            transform.position += new Vector3(nor.x, nor.y, transform.position.z)*0.1f;
            PlayerManager.Instance.SetAgentPosition(sid, transform.position);
        }
        // Vector2 goalVector = GameMainManager.Instance.mousePosition - Simulator.Instance.getAgentPosition(sid);
        // if (RVOMath.absSq(goalVector) > 1.0f)
        // {
        //     goalVector = RVOMath.normalize(goalVector);
        // }
        // Simulator.Instance.setAgentPrefVelocity(sid, goalVector);
        //
        // /* Perturb a little to avoid deadlocks due to perfect symmetry. */
        // /* 因为完美对称，所以需要加入些许抖动用来避免死锁
        //  * 这里的完美对称，测试出是指两个完全一样的单位，不抖动=中心点一样=无法把其他排斥出去
        //  */
        // float angle = (float)m_random.NextDouble() * 2.0f * (float)Math.PI;
        // float dist = (float)m_random.NextDouble() * 0.0001f;
        //
        // Simulator.Instance.setAgentPrefVelocity(sid, Simulator.Instance.getAgentPrefVelocity(sid) +
        //                                              dist *
        //                                              new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)));
    }

    public void Move(int pathId,bool rightNow = false)
    {
         var p=GamePathController.Instance.GetRoadPaths(pathId);
         float time = rightNow ? 0 : 3;
         transform.DOPath(p.GetLst(),time,PathType.Linear).OnComplete(() =>
         {
             isNav = false;
         });
    }



    /// <summary>
    /// 立即切换房间
    /// </summary>
    /// <param name="targetRoomId"></param>
    /// <exception cref="NotImplementedException"></exception>
    public void MoveImmiditately(int targetRoomId)
    {
        Vector3 pos = RoomManager.Instance.GetRoomRandomPosition(targetRoomId);

        transform.position = pos;
    }
}


























