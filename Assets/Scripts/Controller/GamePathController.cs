using System.Collections.Generic;
using UnityEngine;

public class GamePathController : SingletonBehaviour<GamePathController>
{
    public List<RoadPath> roadPaths = new List<RoadPath>();


    public RoadPath GetRoadPaths(int id)
    {
        if (id < 1 || id > roadPaths.Count)
        {
            Debug.LogError("Invalid road path ID: " + id);
            return null;
        }
        return roadPaths[id-1];
    }
  
}
