using System.Collections.Generic;
using DTSGame.Client.Core;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Lean;
using UnityEditor.Embree;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

public class Root : SingletonBehaviour<Root>
{

    [HideInInspector] public Vector2 mousePosition;

    private Plane m_hPlane = new Plane(Vector3.forward, Vector3.zero);

    public UnityEvent<object> initEvent;
    
    public GameManager gameManager;
    
    public AuthManager authManager;

    public GameEnterController gameEnterController;
    void Awake()
    {
        gameManager = new GameManager();
        authManager = new AuthManager();
    }
    // Use this for initialization
    void Start()
    {


        UserInfo localUser = null;
        //token 验证
        authManager.ValidateCurrentToken((state, info) =>
        {
            
            if(!state)
            {
                //注册游戏用户
                int randomId = Random.Range(0, 99999);
                authManager.Login($"Player {randomId}",OnLoginSuccess);
            }
            else
            {
                Debug.Log($"Auth Token: {JsonUtility.ToJson(info)}");
                localUser = info;
                authManager.Login(info.username,OnLoginSuccess);

            }
        });
      
        
        //获取杀手房间统计
         gameManager.GetKillRoomStats(GetSkillRoomStateCallback);
 

        initEvent?.Invoke(this);
    }

   

    private void GetSkillRoomStateCallback(ApiResponse<KillRoomStatsData> result)
    {
        Debug.Log($"{result.code} {result.msg}");
        foreach (var kv in result.data.list)
        {
            Debug.Log(kv.killer_room + "  "+ kv.kill_count);
        }
    }


    private void GetAllSkillRoomState()
    {
        var recod = NetworkManager.Instance.Api.GetKillRoomStats();
        var data = recod.Result.data;
       
    }
    /// <summary>
    /// 登录成功
    /// </summary>
    /// <param name="arg1"></param>
    /// <param name="arg2"></param>
    /// <param name="arg3"></param>
    private void OnLoginSuccess(bool arg1, string arg2, TokenResponseData arg3)
    {
        Debug.Log($"OnLoginSuccess: {arg1} {arg2}   {JsonUtility.ToJson(arg3)}");
        
        //连接游戏服务器 websocket connect
        gameManager.ConnectToGame();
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

 
  
    public GameAgent GetRandomAgent()
    {
        return gameEnterController.GetRandomAgent();
    }


    // Update is called once per frame
    private void Update()
    {
        UpdateMousePosition();
        if (Input.GetKeyDown(KeyCode.A))
        {
            var Player= GameEnterController.Instance.GetRandomAgent();
            int roadId = Random.Range(0, 3);
            Player.Move(roadId);
        }

    }

    public void SetTargetRoom(int roomId)
    {
        //根据房间id 移动角色
        var Player= GameEnterController.Instance.GetRandomAgent();
        
        Player.Move(roomId);

        gameManager.JoinRoom(roomId);

    }
}