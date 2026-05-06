using UnityEngine;
using UnityEngine.UI;

public class UIRoomItem : MonoBehaviour
{
    
    public Text txt_name;
    public Text txt_betNum;
    
    private RoomCofig config;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadConfig(int indx, RoomCofig cfg)
    {
        string name = cfg == null ? $"Room_{indx}" : cfg.roomName;
        txt_name.text= name;
        
    }

    public void SetBetNum(float number)
    {
        txt_betNum.text = number.ToString();
        
    }
}
