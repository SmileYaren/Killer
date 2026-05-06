using UI;

namespace StateMacine.State
{
    public class PlayingState: GameState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            UITipPanel.Instance.ShowTip("游戏进行中！");
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }
    }
}