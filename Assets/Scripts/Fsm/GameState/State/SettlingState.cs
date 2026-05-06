using UI;

namespace StateMacine.State
{
    public class SettlingState: GameState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            UITipPanel.Instance.ShowTip("游戏结束！");
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}