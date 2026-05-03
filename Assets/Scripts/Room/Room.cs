using System.Collections.Generic;
using UnityEngine;

namespace Room
{
    public class Room
    {
        public int id;
        public List<PlayerEntity> entities;

        public GameObject flagMin;
        public GameObject flagMax;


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
        
        

    }
}