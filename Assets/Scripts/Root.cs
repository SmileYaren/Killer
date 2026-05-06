using Data;
using DTSGame.Client.Core;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using Lean;
using Room;
using StateMacine;
using UnityEngine;
using UnityEngine.Events;
using Vector2 = UnityEngine.Vector2;

public class Root : SingletonBehaviour<Root>
{

    [HideInInspector] public Vector2 mousePosition;

    private Plane m_hPlane = new Plane(Vector3.forward, Vector3.zero);

    public UnityEvent<object> initEvent;
    
    public GameManager gameManager;
    
    public AuthManager authManager;

    /// <summary>
    /// 游戏创建管理
    /// </summary>
    public GameEnterController gameEnterController;
    /// <summary>
    /// 状态机管理器
    /// </summary>
    public StateMachineManager mStateMachineManager { get; private set; }


    void Awake()
    {
        
        mStateMachineManager = new StateMachineManager();
        gameManager = new GameManager();
        authManager = new AuthManager();
        gameManager.OnSelectRoom += OnSelectRoom;
    }

  

    // Use this for initialization
    void Start()
    {
        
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
                // localUser = info;
                authManager.Login(info.username,OnLoginSuccess);

            }
        });
      
        
        // //获取杀手房间统计
        //  gameManager.GetKillRoomStats(GetSkillRoomStateCallback);
 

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
        
        GameDataManager.Instance.userInfo = arg3.user;
        //连接游戏服务器 websocket connect
        gameManager.ConnectToGame(null,(a) =>
        {
            var pos= RoomManager.Instance.GetRoomRandomPosition(0);
            UserInfoItem info = new UserInfoItem();
            info.userId = a.user_id.ToString();
            info.roomId = 0;
            GameDataManager.Instance.roomId = 0;
            Debug.Log($"$创建本地角色。{info.userId}  {info.roomId}");
            //进入等待区h
            gameEnterController.CreateAgent(info,pos);
            
        });
    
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

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            gameManager.JoinRoom(1);
        }
            
    }

    /// <summary>
    ///玩家 移动到房间
    /// </summary>
    /// <param name="roomId"></param>
    public void SetTargetRoom(int roomId)
    {
        //根据房间id 移动角色
        var Player= GameEnterController.Instance.GetLocalPlayerAgent();
        Player.Move(roomId,GameDataManager.Instance.roomId != 0);
        gameManager.JoinRoom(roomId);

    }
    /// <summary>
    /// Response-确认房间完成
    /// </summary>
    /// <param name="obj"></param>
    private void OnSelectRoom(SelectRoomData obj)
    {
        Debug.Log($"selectRoom : {obj.roomId}");
        GameDataManager.Instance.roomId = obj.roomId;
    }
}