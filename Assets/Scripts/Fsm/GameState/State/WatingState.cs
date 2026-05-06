using UI;

namespace StateMacine.State
{
    public class WatingState: GameState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            UITipPanel.Instance.ShowTip("游戏开始，请选择房间下注！");
        }

        public override void OnLeave()
        {
            base.OnLeave();
        }

    }
}