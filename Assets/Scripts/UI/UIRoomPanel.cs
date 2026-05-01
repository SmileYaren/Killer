using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRoomPanel : SingletonBehaviour<UIRoomPanel>
{
    
    public List<GameObject> roomBtns = new List<GameObject>();

    void Awake()
    {
        foreach (var btn in roomBtns)
        {
            btn.GetComponent<Button>().onClick.AddListener(() => { OnClickRoomBtn(btn);});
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
                GameMainManager.Instance.SetTargetRoom(1);
                break;
                
            case "Room (2)" :
                GameMainManager.Instance.SetTargetRoom(2);

                break;
            case "Room (3)" :
                GameMainManager.Instance.SetTargetRoom(3);

                break;
            case "Room (4)" :
                GameMainManager.Instance.SetTargetRoom(4);

                break;
            case "Room (5)" :
                GameMainManager.Instance.SetTargetRoom(5);

                break;
            case "Room (6)" :
                GameMainManager.Instance.SetTargetRoom(6);

                break;
            case "Room (7) ":
                GameMainManager.Instance.SetTargetRoom(7);

                break;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
