namespace StateMacine
{
    /// <summary>
    /// 状态基类
    /// --by 玉良
    /// --时间：2023年10月23日
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class FState<T> where T :class
    {

        public object root;
        public StateMacine<T> CurrFsm;

        public virtual void OnInit()
        {
        }
        public virtual void OnEnter()
        {
        }
        public virtual void OnUpdate()
        {
        }
        public virtual void OnLeave()
        {
        }
        public virtual void OnDestory()
        {
        }
    }
}