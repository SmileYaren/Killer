using System;
using StateMacine.State;

namespace StateMacine.GameState
{
    public enum GmaeStateType
    {
        Idle = 0,
        Waitting = 1,
        Playing =2,
        Settling =3,
    }
    /// <summary>
    /// 游戏状态机
    /// </summary>
    public class GameStateManager: IDisposable
    {


        private StateMacine<GameStateManager> stateMacine;
        public GameStateManager()
        {
            InitState();
        }
  
        public void InitState()
        {

            FState<GameStateManager>[] array = new FState<GameStateManager>[4];
            array[0] = new IdleState();
            array[1] = new WatingState();
            array[2] = new PlayingState();
            array[3] = new SettlingState();
            stateMacine= Root.Instance.mStateMachineManager.Create<GameStateManager>(this,array);
        }


        public void ChangeState(GmaeStateType type)
        {
            if(stateMacine==null)return;
            stateMacine.ChangeState((sbyte)type);
        }
        public void Dispose()
        {
        }
    }
}