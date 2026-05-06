using System.Collections.Generic;
using UnityEngine;

namespace Room
{
    /// <summary>
    /// 房间实体
    /// </summary>
    public class RoomEntity
    {
        public int id;
        public List<PlayerEntity> entities = new List<PlayerEntity>();

        public GameObject flagMin;
        public GameObject flagMax;

        public RoomEntity()
        {
            
        }

        public void AddEntity(PlayerEntity playerEntity)
        {
            
            entities.Add(playerEntity);
        }

        public void RemoveEntity(PlayerEntity playerEntity)
        {
            entities.Remove(playerEntity);
        }

        public void RemoveAllEntities()
        {
            
            entities.Clear();
        }


        public void Clear()
        {
            entities.Clear();
        }
    }
}