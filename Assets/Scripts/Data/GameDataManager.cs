using DTSGame.Client.Models;
using UnityEngine.UI;

namespace Data
{
    
    public class GameDataManager: Singleton<GameDataManager>
    {
        public UserInfo userInfo;
        public int roomId;
        public double Gold => Root.Instance.gameManager.UserBalance;
    }
}