using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 入口控制
/// </summary>
public class GameEnterController : SingletonBehaviour<GameEnterController>
{
    public int defaultNum =200;
    
    public GameObject[] pointsCorner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameMainManager.Instance.initEvent.AddListener((x) => { CreateAllPlayers();});
    }

    public List<GameAgent> allAgents = new List<GameAgent>();
    /// <summary>
    /// 生成所有玩家 在指定区域
    /// </summary>
    public void CreateAllPlayers()
    {
        for (int i = 0; i < defaultNum; i++)
        {
            GameMainManager.Instance.CreateAgent(RandomPoint());

            Debug.Log($"Created Agent  {i}");
        }
    }

    private Vector2 RandomPoint()
    {
        float x = Random.Range(pointsCorner[0].transform.position.x, pointsCorner[1].transform.position.x);
        float y = Random.Range(pointsCorner[0].transform.position.y, pointsCorner[1].transform.position.y);
        return new  Vector2(x, y);
    }

    public GameAgent GetRandomAgent()
    {
        return GameMainManager.Instance.GetRandomAgent();
    }
}
