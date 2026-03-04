using System;

namespace ProcessorScheduling
{
    /// <summary>
    /// 进程控制块，提供有关进程控制的信息。
    /// </summary>
    internal class ProcessControlBlock : IProcessControlBlockSnapshot
    {
        #region Fields
        private ProcessStatus status;
        #endregion

        #region Constructor
        /// <summary>
        /// 初始化 <see cref="ProcessControlBlock"/> 类的新实例。
        /// </summary>
        public ProcessControlBlock()
        {
            // 默认忽略时间片数量
            TimeSliceCount = -1;
        }
        #endregion

        #region Properties
        /// <summary>
        /// 获取或设置进程的ID。
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// 获取或设置进程的名称。
        /// </summary>
        public string ProcessName { get; set; }

        /// <summary>
        /// 获取或设置进程的优先级。
        /// </summary>
        public int Priority { get; set; }

        /// <summary>
        /// 获取或设置进程的状态。
        /// </summary>
        public ProcessStatus Status
        {
            get { return status; }
            set
            {
                status = value;
                if (status == ProcessStatus.Running)
                {
                    LastPausedSnapshot = ProcessControlBlockSnapshot.GetSnapshot(this);
                }
            }
        }
        /// <summary>
        /// 获取或设置进程的到达时间（以秒为单位）。
        /// </summary>
        public int ArrivedTime { get; set; }

        /// <summary>
        /// 获取或设置进程的运行时间（以秒为单位）。
        /// </summary>
        public int RequestTime { get; set; }

        /// <summary>
        /// 获取或设置进程的已运行时间（以秒为单位）。
        /// </summary>
        public int ElapsedTime { get; private set; }

        /// <summary>
        /// 获取或设置进程处于就绪或阻塞（暂停）状态的等待时间（以秒为单位）。
        /// </summary>
        public int WaitedTime { get; set; }

        public int RemainingTime
        {
            get
            {
                return RequestTime - ElapsedTime;
            }
        }

        /// <summary>
        /// 获取或设置进程的时间片数量。设置为 -1 表示忽略时间片数量。
        /// </summary>
        public int TimeSliceCount { get; set; }

        /// <summary>
        /// 获取进程的响应比。
        /// </summary>
        /// <returns></returns>
        public double ResponseRatio
        {
            get { return (double)(WaitedTime + RequestTime) / RequestTime; }
        }

        /// <summary>
        /// 获取或设置进程上一次阻塞（暂停）时的的快照。
        /// </summary>
        public IProcessControlBlockSnapshot LastPausedSnapshot { get; private set; }
        #endregion

        #region Methods
        public void Step()
        {
            if (Status != ProcessStatus.Running)
            {
                throw new NotSupportedException("进程处于非运行状态。");
            }

            if (++ElapsedTime >= RequestTime)
            {
                Status = ProcessStatus.Ended;
                return;
            }

            if (TimeSliceCount != -1)
            {
                if (--TimeSliceCount == 0)
                {
                    // 应该由处理机暂停进程
                    // Status = ProcessStatus.Paused;
                    return;
                }
            }
        }

        public void Start()
        {
            if (Status != ProcessStatus.Ready && Status != ProcessStatus.Paused)
            {
                throw new NotSupportedException("只能将绪或暂停状态的进程转换到执行状态。");
            }
            Status = ProcessStatus.Running;
        }

        public void Pause()
        {
            if (Status != ProcessStatus.Running)
            {
                throw new NotSupportedException("只能暂停正在执行的进程。");
            }
            Status = ProcessStatus.Paused;
        }

        public void Stop()
        {
            if (Status == ProcessStatus.Ended)
            {
                throw new NotSupportedException("进程已处于结束状态。");
            }
            Status = ProcessStatus.Ended;
        }
        #endregion
    }
}
