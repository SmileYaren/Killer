using UI;

namespace StateMacine.State
{
    public class IdleState: GameState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            UITipPanel.Instance.ShowTip("游戏待机状态：请等待！");
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }

      
    }
}