using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用先来先服务调度方式。
    /// </summary>
    internal sealed class FCFSProcessor : Processor
    {
        #region Fields
        private readonly Queue<ProcessControlBlock> readyQueue = new Queue<ProcessControlBlock>();
        #endregion

        #region Constructor
        public FCFSProcessor()
        {
        }

        public FCFSProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.FCFS;

        public override ProcessControlBlock[][] ReadyLists
        {
            get
            {
                return new ProcessControlBlock[][] { readyQueue.ToArray() };
            }
        }

        #endregion

        #region Methods
        /// <summary>
        /// 进程到达处理。当有新的进程到达时调用此方法。发生抢占时返回被抢占进程的快照。
        /// </summary>
        /// <param name="process">到达的进程。</param>
        protected override IProcessControlBlockSnapshot ProcessArrivedHandler(ProcessControlBlock process)
        {
            if (process == null)
            {
                throw new ArgumentNullException(nameof(process));
            }
            readyQueue.Enqueue(process);
            return null;
        }

        /// <summary>
        /// 进程调度处理。当处理机处于空闲状态时调用此方法。
        /// </summary>
        protected override void ProcessSchedulingHandler()
        {
            if (LastActiveProcessSnapshot == null || LastActiveProcessSnapshot.Status == ProcessStatus.Ended)
            {
                if (readyQueue.Count > 0)
                {
                    ProcessControlBlock nextProcess = readyQueue.Dequeue();
                    ActiveProcess = nextProcess;
                }
            }
        }

        /// <summary>
        /// 活动进程进行步进之前调用此方法。
        /// </summary>
        protected override void ActiveProcessSteppingHandler()
        {

        }

        /// <summary>
        /// 活动进程进行步进之后调用此方法。
        /// </summary>
        /// <returns>处理结束后的进程快照。</returns>
        protected override IProcessControlBlockSnapshot ActiveProcessSteppedHandler()
        {
            return ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
        }
        #endregion
    }
}
