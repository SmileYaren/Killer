using System.Collections.Generic;
using UnityEngine;

namespace Room
{
    public class RoomArea
    {
        public int id;
        public List<EntityAgent> entities;

        public GameObject flagMin;
        public GameObject flagMax;


        public void AddEntity(EntityAgent entity)
        {
            
            entities.Add(entity);
        }

        public void RemoveEntity(EntityAgent entity)
        {
            entities.Remove(entity);
        }

        public void RemoveAllEntities()
        {
            
            entities.Clear();
        }
        
        

    }
}