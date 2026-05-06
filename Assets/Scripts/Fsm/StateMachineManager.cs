using System;
using System.Collections.Generic;

namespace StateMacine
{

    /// <summary>
    /// 状态机管理器（实现IDisposable接口）
    /// </summary>
    public class StateMachineManager : IDisposable
    {

        #region 核心字段
        /// <summary>
        /// 状态机字典（Key: 状态机ID, Value: 状态机实例）
        /// </summary>
        private Dictionary<int, StateMachineBase> m_FsmDic;

        private int m_TemFsmId = 0;
        #endregion
        internal StateMachineManager()
        {
            m_FsmDic = new Dictionary<int, StateMachineBase>();
        }

        #region 公共方法
        /// <summary>
        /// 创建状态机实例
        /// </summary>
        /// <typeparam name="T">所有者类型</typeparam>
        /// <param name="owen">状态机所有者</param>
        /// <param name="state">状态集合</param>
        /// <returns>新创建的状态机实例</returns>
        public StateMacine<T> Create<T>(T owen, FState<T>[] state) where T : class
        {
            StateMacine<T> fsm = new StateMacine<T>(m_TemFsmId++, owen, state);
            m_FsmDic[m_TemFsmId] = fsm;
            return fsm;
        }

        /// <summary>
        /// 销毁指定状态机
        /// </summary>
        /// <param name="fsmId">要销毁的状态机ID</param>
        public void DestroyFsm(int fsmId)
        {
            StateMachineBase fsm = null;
            if (m_FsmDic.TryGetValue(fsmId, out fsm))
            {
                fsm.ShutDown();
                m_FsmDic.Remove(fsmId);
            }
        }

        #region 资源释放
        public void Dispose()
        {
            var enumerator = m_FsmDic.GetEnumerator();
            while (enumerator.MoveNext())
            {
                enumerator.Current.Value.ShutDown();
            }
            m_FsmDic.Clear();
        }
        #endregion

    }

    #endregion

}