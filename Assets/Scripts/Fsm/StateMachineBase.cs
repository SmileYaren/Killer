namespace StateMacine
{
    /// <summary>
    /// 状态机基类，提供基础功能
    /// </summary>
    public abstract class StateMachineBase
    {
        /// <summary>
        /// 当前状态类型标识
        /// </summary>
        public sbyte CurrStateType { get; protected set; }

        /// <summary>
        /// 状态机唯一ID
        /// </summary>
        public int FsmId { get; }

        protected StateMachineBase(int fsmId)
        {
            FsmId = fsmId;
        }

        /// <summary>
        /// 关闭状态机，清理资源
        /// </summary>
        public abstract void ShutDown();
    }
}
