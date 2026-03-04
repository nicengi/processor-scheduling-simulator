namespace ProcessorScheduling
{
    /// <summary>
    /// 提供进程控制块快照 <see cref="IProcessControlBlockSnapshot"/> 的实现。
    /// </summary>
    internal class ProcessControlBlockSnapshot : IProcessControlBlockSnapshot
    {
        #region Constructor
        public ProcessControlBlockSnapshot()
        {

        }
        #endregion

        #region Properties
        public int ProcessId { get; set; }
        public string ProcessName { get; set; }
        public int Priority { get; set; }
        public ProcessStatus Status { get; set; }
        public int ArrivedTime { get; set; }
        public int RequestTime { get; set; }
        public int ElapsedTime { get; set; }
        public int WaitedTime { get; set; }
        public int RemainingTime { get; set; }
        public IProcessControlBlockSnapshot LastPausedSnapshot { get; set; }

        public double ResponseRatio { get; set; }

        public int TimeSliceCount { get; set; }
        #endregion

        #region Methods
        /// <summary>
        /// 获取进程控制块 <see cref="ProcessControlBlock"/> 的拷贝 <see cref="IProcessControlBlockSnapshot"/>。
        /// </summary>
        /// <param name="process">指定进程控制块</param>
        /// <returns></returns>
        public static ProcessControlBlockSnapshot GetSnapshot(ProcessControlBlock process)
        {
            ProcessControlBlockSnapshot snapshot = new ProcessControlBlockSnapshot
            {
                ProcessId = process.ProcessId,
                ProcessName = process.ProcessName,
                Priority = process.Priority,
                Status = process.Status,
                ArrivedTime = process.ArrivedTime,
                RequestTime = process.RequestTime,
                ElapsedTime = process.ElapsedTime,
                WaitedTime = process.WaitedTime,
                RemainingTime = process.RemainingTime,
                ResponseRatio = process.ResponseRatio,
                TimeSliceCount = process.TimeSliceCount,
                LastPausedSnapshot = process.LastPausedSnapshot,
            };

            return snapshot;
        }
        #endregion
    }
}
