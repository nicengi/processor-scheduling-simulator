namespace ProcessorScheduling
{
    /// <summary>
    /// 指示进程当前的状态。
    /// </summary>
    public enum ProcessStatus
    {
        /// <summary>
        /// 指示进程准备就绪。默认状态。
        /// </summary>
        Ready,

        /// <summary>
        /// 指示进程正在阻塞（暂停）。
        /// </summary>
        Paused,

        /// <summary>
        /// 指示进程正在执行。
        /// </summary>
        Running,

        /// <summary>
        /// 指示进程已经结束。
        /// </summary>
        Ended,
    }


}
