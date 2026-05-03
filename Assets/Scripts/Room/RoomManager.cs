using System;
using System.Collections.Generic;
using Lean;
using UnityEngine;
namespace Room
{

 
    public class RoomManager: SingletonBehaviour<RoomManager>
    {
        public List<Room> rooms = new List<Room>();


        public Dictionary<int,Room> roomsDic = new Dictionary<int, Room>();
        
        public event Action<PlayerEntity,Room> OnPlayerEnterRoom;
        public event Action<PlayerEntity,Room> OnPlayerExitRoom;

        public void AddUser(PlayerEntity entity,int roomId)
        {
            Room r = null;
            if (roomsDic.ContainsKey(roomId))
            {
                r=  roomsDic[roomId];
                r.AddEntity(entity);
            }
            else
            {
                roomsDic[roomId] = new Room(){ id = roomId ,entities =  new List<PlayerEntity>() };
                r= roomsDic[roomId];
            }
            OnPlayerEnterRoom?.Invoke(entity,r);
        }

        public void RemoveUser(PlayerEntity entity,int roomId)
        {
            Room r = null;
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
                                                                                                                                                                                                                                                                                        
    }
}