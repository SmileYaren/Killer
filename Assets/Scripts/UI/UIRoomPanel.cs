using System;
using System.Collections.Generic;
using System.IO;
using DTSGame.Client.Managers;
using UnityEngine;
using UnityEngine.UI;
[Serializable]
public class RoomsData
{
   public List<RoomCofig> rooms = new List<RoomCofig>();
}
[Serializable]
public class RoomCofig
{
    public string roomName;
    public int roomID;
}
public class UIRoomPanel : SingletonBehaviour<UIRoomPanel>
{
    
    public List<GameObject> roomBtns = new List<GameObject>();

    private List<UIRoomItem> roomItems = new List<UIRoomItem>();

    private Dictionary<int, UIRoomItem> roomItemDict = new Dictionary<int, UIRoomItem>();
    public Text Text_gameState;
    public Text Text_CountDown;
    private RoomsData roomData;
    
    public Button Button_Bet;
    public Dropdown Dropdown_Bet;
    void Awake()
    {
        int indx = 1;
        foreach (var btn in roomBtns)
        {
            btn.GetComponent<Button>().onClick.AddListener(() => { OnClickRoomBtn(btn);});
            roomItems.Add(btn.GetComponent<UIRoomItem>());
            roomItemDict.Add(indx, btn.GetComponent<UIRoomItem>());
            indx++;
        }
        Button_Bet.onClick.AddListener(OnClickBet);
    }

    private void OnClickBet()
    {
        Root.Instance.gameManager.OnConfirmBetNumber(Dropdown_Bet.value);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Root.Instance.gameManager.OnGameStateChanged += OnGameStateChanged;
        Root.Instance.gameManager.OnCountdownUpdated += OnCountdownUpdated;

        string json_cfg = File.ReadAllText(Application.streamingAssetsPath + "/Configs/RoomsConfig.json");
        roomData = JsonUtility.FromJson<RoomsData>(json_cfg);
        UpdateRoomInfo();
    }

    private void OnCountdownUpdated(int obj)
    {
        if(Text_CountDown.gameObject.activeSelf == false)
            Text_CountDown.gameObject.SetActive(true); 
        Text_CountDown.text = obj.ToString();
    }

    private void UpdateRoomInfo()
    {
        int indx = 0;
        foreach (var item in roomItems)
        {
            var cfg = roomData.rooms[indx];
            item.LoadConfig(cfg.roomID,cfg);
            indx++;
        }
    }

    public void SetRoomBetById(int roomID, float bet)
    {
        if (roomItemDict.ContainsKey(roomID))
        {
            roomItemDict[roomID].SetBetNum(bet);
        }
    }
    void OnDestroy()
    {
        Root.Instance.gameManager.OnGameStateChanged -= OnGameStateChanged;
        Root.Instance.gameManager.OnCountdownUpdated -= OnCountdownUpdated;
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Idle:
                Text_gameState.text = "Idle";
                break;
            case GameManager.GameState.Playing:
                Text_gameState.text = "Playing";
                break;
            case GameManager.GameState.Waiting:
                Text_gameState.text = "Waiting";
                break;
            case GameManager.GameState.Settling:
                Text_gameState.text = "Settling";
                break;
            
        }
    }

    public Button currentSelectedRoomBtn;
    private void OnClickRoomBtn(GameObject btn)
    {
        Button btnComponent = btn.GetComponent<Button>();
        if (btnComponent != null)
        {
            if (currentSelectedRoomBtn != null)
            {
                currentSelectedRoomBtn.image.color = new Color32(255, 255, 255, 0);
            }
            currentSelectedRoomBtn = btnComponent;
        }
        currentSelectedRoomBtn.image.color = Color.white;
        switch (btn.name)
        {
            case "Room (1)" :
                Root.Instance.SetTargetRoom(1);
                break;
                
            case "Room (2)" :
                Root.Instance.SetTargetRoom(2);

                break;
            case "Room (3)" :
                Root.Instance.SetTargetRoom(3);

                break;
            case "Room (4)" :
                Root.Instance.SetTargetRoom(4);

                break;
            case "Room (5)" :
                Root.Instance.SetTargetRoom(5);

                break;
            case "Room (6)" :
                Root.Instance.SetTargetRoom(6);

                break;
            case "Room (7) ":
                Root.Instance.SetTargetRoom(7);

                break;
        }
    }



}
