using System;
using System.Collections.Generic;
using DTSGame.Client.Models;
using Lean;
using UnityEngine;
namespace Room
{

 
    public class RoomManager: SingletonBehaviour<RoomManager>
    {
        /// <summary>
        /// 房间实体数据
        /// </summary>
        public List<RoomEntity> rooms = new List<RoomEntity>();


        /// <summary>
        /// 房间id->房间数据
        /// </summary>
        public Dictionary<int,RoomEntity> roomsDic = new Dictionary<int, RoomEntity>();
        
        public event Action<PlayerEntity,RoomEntity> OnPlayerEnterRoom;
        public event Action<PlayerEntity,RoomEntity> OnPlayerExitRoom;
        
        /// <summary>
        /// 房间列表
        /// </summary>
        public List<RoomAgent> roomAgents = new List<RoomAgent>();

        private void Start()
        {
            Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdate;
        }

        private void OnGameInfoUpdate(GameInfoData obj)
        {
            //同步角色位置，根据用户当前房间id和服务器的房间id 同步
            
        }

        /// <summary>
        /// 外部信息同步后，添加玩家到指定房间
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="roomId"></param>
        public void AddUser(PlayerEntity entity,int roomId)
        {
            RoomEntity r = null;
            if (roomsDic.ContainsKey(roomId))
            {
                r=  roomsDic[roomId];
                r.AddEntity(entity);
            }
            else
            {
                roomsDic[roomId] = new RoomEntity(){ id = roomId ,entities =  new List<PlayerEntity>(){entity} };
                r= roomsDic[roomId];
            }
            OnPlayerEnterRoom?.Invoke(entity,r);
        }

        /// <summary>
        /// 移除房间的玩家
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="roomId"></param>
        public void RemoveUser(PlayerEntity entity,int roomId)
        {
            RoomEntity r = null;
            if (roomsDic.ContainsKey(roomId))
            {
                r=  roomsDic[roomId];
                r.RemoveEntity(entity);
            }
            else
            {
                Debug.LogError($"房间id 不存在，移除失败。{roomId}");
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            try
            {
                Root.Instance.gameManager.OnGameInfoUpdated -= OnGameInfoUpdate;
            }
            catch
            {
                
            }
        }

        

        /// <summary>
        /// 获取世界中房间的一个随机位置
        /// </summary>
        /// <param name="roomId"></param>
        /// <returns></returns>
        public Vector3 GetRoomRandomPosition(int roomId)
        {
            int id = roomId ;
          
            var r=  roomAgents[roomId];
            return r.RandomPoint();
            return new Vector3();
        }
    }
}