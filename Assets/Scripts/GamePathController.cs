using System.Collections.Generic;
using UnityEngine;

public class GamePathController : SingletonBehaviour<GamePathController>
{
    public List<RoadPath> roadPaths = new List<RoadPath>();


    public RoadPath GetRoadPaths(int id)
    {
        return roadPaths[id];
    }
  
}
