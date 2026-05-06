using System;
using System.Collections.Generic;
using System.IO;
using Data;
using DTSGame.Client.Managers;
using DTSGame.Client.Models;
using UnityEngine;
using UnityEngine.Serialization;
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
    [FormerlySerializedAs("text_Gold")] public Text Text_Gold;
    public Text Text_UserInfo;
    /// <summary>
    /// 下注
    /// </summary>
    public Text Text_Bet;
    public Text Text_CountDown;
    private RoomsData roomData;

    public Button Button_Bet;
    public Dropdown Dropdown_Bet;


    private double curBetValue = 0;
    void Awake()
    {
        int indx = 1;
        foreach (var btn in roomBtns)
        {
            btn.GetComponent<Button>().onClick.AddListener(() => { OnClickRoomBtn(btn); });
            roomItems.Add(btn.GetComponent<UIRoomItem>());
            roomItemDict.Add(indx, btn.GetComponent<UIRoomItem>());
            indx++;
        }

        Dropdown_Bet.onValueChanged.AddListener((value) =>
        {
            curBetValue = (double.Parse(Dropdown_Bet.options[value].text));
        });
        Button_Bet.onClick.AddListener(OnClickBet);
    }

    private void OnClickBet()
    {
        Root.Instance.gameManager.OnConfirmBetNumber(curBetValue);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Root.Instance.gameManager.OnGameStateChanged += OnGameStateChanged;
        Root.Instance.gameManager.OnCountdownUpdated += OnCountdownUpdated;
        Root.Instance.gameManager.OnGameInfoUpdated += OnGameInfoUpdated;

        // string json_cfg = File.ReadAllText(Application.streamingAssetsPath + "/Configs/RoomsConfig.json");
        // roomData = JsonUtility.FromJson<RoomsData>(json_cfg);
        UpdateRoomInfo();
    }

    private void OnGameInfoUpdated(GameInfoData obj)
    {
        Text_Gold.text = GameDataManager.Instance.Gold.ToString();
        Text_UserInfo.text = $"{obj.joinPeople}/{obj.maxPeople}";
        Text_Bet.text =$"bet:{ obj.userAmount.ToString()}";
        
        //刷新房间信息
        UpdateRoomBetAmount(obj);
    }

    private void UpdateRoomBetAmount(GameInfoData data)
    {
        int roomId = 1;
        foreach (var uiRoomItem in roomItems)
        {
            var roomData = data.betList.Find(x => x.roomId == roomId);
            uiRoomItem.txt_betNum .text= roomData.totalAmount.ToString();
            roomId++;
        }
    }

    private void OnCountdownUpdated(int obj)
    {
        if (Text_CountDown.gameObject.activeSelf == false)
            Text_CountDown.gameObject.SetActive(true);
        Text_CountDown.text = obj.ToString();
    }

    private void UpdateRoomInfo()
    {
        int indx = 0;
        foreach (var item in roomItems)
        {
            // var cfg = roomData.rooms[indx];
            // item.LoadConfig(cfg.roomID, cfg);
            item.LoadConfig(indx, null);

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
        try
        {
            Root.Instance.gameManager.OnGameStateChanged -= OnGameStateChanged;
            Root.Instance.gameManager.OnCountdownUpdated -= OnCountdownUpdated;
            Root.Instance.gameManager.OnGameInfoUpdated -= OnGameInfoUpdated;

        }
        catch
        {
        }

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
            case "Room (1)":
                Root.Instance.SetTargetRoom(1);
                break;

            case "Room (2)":
                Root.Instance.SetTargetRoom(2);

                break;
            case "Room (3)":
                Root.Instance.SetTargetRoom(3);

                break;
            case "Room (4)":
                Root.Instance.SetTargetRoom(4);

                break;
            case "Room (5)":
                Root.Instance.SetTargetRoom(5);

                break;
            case "Room (6)":
                Root.Instance.SetTargetRoom(6);

                break;
            case "Room (7)":
                Root.Instance.SetTargetRoom(7);

                break;
            case "Room (8)":
                Root.Instance.SetTargetRoom(8);
                break;
        }
    }

}

