using System.Collections.Generic;
using Lean;
using UnityEditor.Embree;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

public class GameMainManager : SingletonBehaviour<GameMainManager>
{
    public GameObject agentPrefab;

    [HideInInspector] public Vector2 mousePosition;

    private Plane m_hPlane = new Plane(Vector3.forward, Vector3.zero);
    private Dictionary<int, GameAgent> m_agentMap = new Dictionary<int, GameAgent>();

    public UnityEvent<object> initEvent;
    // Use this for initialization
    void Start()
    {
        // //设置时步 越大越快
        // Simulator.Instance.setTimeStep(0.25f);
        // //设置Agent的默认属性
        // float neighborDist = 1.0f;//检测与邻居避障的最大距离（要关心的范围），越大纳入思考的数据量越大，越小越不安全  15
        // int maxNeighbors = 20;//检测与邻居避障的最大个数（要关心的其他单位），越大纳入思考的数据量越大，越小越不安全   10
        // float timeHorizon = 1.0f; //预测提前规避时间, 提前得越多，速度变化越频繁                                 5
        // float timeHorizonObst = 5.0f; //预测提前规避时间(针对固定障碍), 提前得越多，速度变化越频繁
        // float radius = 0.08f;//阻挡半径         0.25
        // float maxSpeed = 1.0f;//所能达到得最大速度  2
        // Vector2 velocity = new Vector2(0.0f, 0.0f);//初始的 2元线性速度，影响出生单位时排挤其他的速度
        // Simulator.Instance.setAgentDefaults(neighborDist, maxNeighbors, timeHorizon, timeHorizonObst,
        //     radius, maxSpeed, velocity);
        //
        // // add in awake
        // Simulator.Instance.processObstacles();
        initEvent?.Invoke(this);
    }

    private void UpdateMousePosition()
    {
        Vector3 position = Vector3.zero;
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        float rayDistance;
        if (m_hPlane.Raycast(mouseRay, out rayDistance))
            position = mouseRay.GetPoint(rayDistance);

        mousePosition.x = position.x;
        mousePosition.y = position.y;
    }

    void DeleteAgent()
    {
        // int agentNo = Simulator.Instance.queryNearAgent(mousePosition, 1.5f);
        // if (agentNo == -1 || !m_agentMap.ContainsKey(agentNo))
        //     return;
        //
        // Simulator.Instance.delAgent(agentNo);
        // LeanPool.Despawn(m_agentMap[agentNo].gameObject);
        // m_agentMap.Remove(agentNo);
    }

    public GameAgent GetRandomAgent()
    {
        int random = Random.Range(0, m_agentMap.Count);
        return m_agentMap[random];
    }
    void CreatAgent()
    {
        CreateAgent(mousePosition);
    }

    public void CreateAgent(UnityEngine.Vector2 position)
    {
        int sid = PlayerManager.Instance.Add(position);
        if (sid >= 0)
        {
            GameObject go = LeanPool.Spawn(agentPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity);
            GameAgent ga = go.GetComponent<GameAgent>();
            Assert.IsNotNull(ga);
            ga.sid = sid;
            m_agentMap.Add(sid, ga);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        UpdateMousePosition();
        // if (Input.GetMouseButtonUp(0))
        // {
        //     if (Input.GetKey(KeyCode.Delete))
        //     {
        //         DeleteAgent();
        //     }
        //     else
        //     {
        //         CreatAgent();
        //     }
        // }

        if (Input.GetKeyDown(KeyCode.A))
        {
            var Player= GameEnterController.Instance.GetRandomAgent();
            int roadId = Random.Range(0, 3);
            Player.Move(roadId);
        }

        // Simulator.Instance.doStep();
    }

    public void SetTargetRoom(int roomId)
    {
        //根据房间id 移动角色
        var Player= GameEnterController.Instance.GetRandomAgent();
        
        Player.Move(roomId);
        
    }
}