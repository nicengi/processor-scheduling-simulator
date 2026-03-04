using System;

namespace ProcessorScheduling.Scheduling
{
    /// <summary>
    /// 提供有关进程调度事件的数据。
    /// </summary>
    internal class ProcessSchedulingEventArgs : EventArgs
    {
        #region Constructor
        public ProcessSchedulingEventArgs(IProcessControlBlockSnapshot processSnapshot)
        {
            ProcessSnapshot = processSnapshot;
        }
        #endregion

        #region Properties
        /// <summary>
        /// 获取有关进程调度事件的进程控制块 <see cref="ProcessControlBlock"/> 快照。
        /// </summary>
        public IProcessControlBlockSnapshot ProcessSnapshot { get; }
        #endregion
    }
}
