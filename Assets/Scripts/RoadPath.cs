using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RoadPath : MonoBehaviour
{
    public List<GameObject> wayPoints;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wayPoints.Clear();
        foreach (Transform child in transform)
        {
            wayPoints.Add(child.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    public Vector3[] GetLst()
    {
        return wayPoints.Select(w => w.transform.position).ToArray();
    }
}
