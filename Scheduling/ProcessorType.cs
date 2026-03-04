namespace ProcessorScheduling.Scheduling
{
    internal enum ProcessorType
    {
        /// <summary>
        /// 先来先服务调度。
        /// </summary>
        FCFS,

        /// <summary>
        /// 短作业优先调度。
        /// </summary>
        SJF,

        /// <summary>
        /// 时间片轮转调度。
        /// </summary>
        RR,

        /// <summary>
        /// 优先级调度。
        /// </summary>
        PSA,

        /// <summary>
        /// 高响应比优先调度。
        /// </summary>
        HRRN,

        /// <summary>
        /// 多级反馈队列调度。
        /// </summary>
        MFQ,

        /// <summary>
        /// 最短剩余优先调度。
        /// </summary>
        SRTN,
    }
}
