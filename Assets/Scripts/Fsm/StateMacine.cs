using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace StateMacine
{
    /// <summary>
    /// --状态机state machine
    /// --by玉良
    /// --时间：2023年10月23日
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class StateMacine<T> : StateMachineBase where T : class
    {
        private Dictionary<sbyte, FState<T>> mStateDic;

        private Dictionary<string, object> mParamDic;

        private FState<T> mCurrState;

        private FState<T> mLastState;
        public T Owner { get; private set; }

        public StateMacine(int fsmId,T owner, FState<T>[] states):base(fsmId)
        {
            mStateDic = new Dictionary<sbyte, FState<T>>();
            mParamDic = new Dictionary<string, object>();
            Owner = owner;

            for (int i = 0; i < states.Length; i++)
            {
                var state = states[i];
                state.CurrFsm = this;
                state.OnInit();
                mStateDic[(sbyte)i] = state;
            }

            CurrStateType = -1;
        }

        /// <summary>
        /// 获取状态
        /// </summary>
        /// <param name="stateType"></param>
        /// <returns></returns>
        public FState<T> GetState(sbyte stateType)
        {
            FState<T> state = null;
            mStateDic.TryGetValue(stateType, out state);
            return state;
        }

        internal void OnUpdate()
        {
            if (mCurrState != null)
            {
                mCurrState.OnUpdate();
            }
        }

        /// <summary>
        /// 切换
        /// </summary>
        /// <param name="newState"></param>
        public void ChangeState(sbyte newState)
        {
            if(CurrStateType == newState)return;
            if (mCurrState != null)
            {
                mCurrState.OnLeave();
                mLastState = mCurrState;
            }

            CurrStateType = newState;
            mCurrState = mStateDic[newState];
            mCurrState.OnEnter();
        }

        public FState<T> GetLastState()
        {
            return mLastState;
        }
        public void SetData<TData>(string key, TData value)
        {
            
        }
        public override void ShutDown()
        {
            if (mCurrState != null)
            {
                mCurrState.OnLeave();
            }

            foreach (var item in mStateDic)
            {
                item.Value.OnDestory();
            }
            
            mStateDic.Clear();
            mParamDic.Clear();
        }
    }
}