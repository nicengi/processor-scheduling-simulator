using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用时间片轮转调度方式。
    /// </summary>
    internal sealed class RRProcessor : Processor
    {
        #region Fields
        private readonly Queue<ProcessControlBlock> readyQueue = new Queue<ProcessControlBlock>();
        private int timeSliceSize = 2;
        #endregion

        #region Constructor
        public RRProcessor()
        {
            TimeSliceSize = 2;
        }

        public RRProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.RR;

        public override ProcessControlBlock[][] ReadyLists
        {
            get
            {
                return new ProcessControlBlock[][] { readyQueue.ToArray() };
            }
        }

        public int TimeSliceSize
        {
            get { return timeSliceSize; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException("timeSliceSize");
                }
                timeSliceSize = value;
            }
        }
        #endregion

        #region Methods
        protected override IProcessControlBlockSnapshot ProcessArrivedHandler(ProcessControlBlock process)
        {
            if (process == null)
            {
                throw new ArgumentNullException(nameof(process));
            }
            readyQueue.Enqueue(process);
            return null;
        }

        protected override void ProcessSchedulingHandler()
        {
            // 只有在处理机空闲时，即上一个时间片结束
            // 才进行调度
            if (ActiveProcess == EmptyProcess)
            {
                if (readyQueue.Count > 0)
                {
                    // 将位于队列头的进程出队，并设置为当前进程（上处理机）
                    ProcessControlBlock firstReadyProcess = readyQueue.Dequeue();

                    // 分配时间片
                    firstReadyProcess.TimeSliceCount = TimeSliceSize;
                    ActiveProcess = firstReadyProcess;
                }
            }
        }


        protected override void ActiveProcessSteppingHandler()
        {

        }

        protected override IProcessControlBlockSnapshot ActiveProcessSteppedHandler()
        {
            if(ActiveProcess != EmptyProcess)
            {
                if (ActiveProcess.TimeSliceCount == 0)
                {
                    // 时间片用完，暂停进程
                    ActiveProcess.Pause();

                    // 如果剩余时间大于 0 ，表示进程还未结束
                    if (ActiveProcess.RemainingTime > 0)
                    {
                        readyQueue.Enqueue(ActiveProcess);
                    }

                    // 后续处理机将:
                    // 1.检测是否有新进程到达
                    // 2.为进程创建快照
                    // 3.然后开始下一轮调度
                }
            }

            return ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
        }
        #endregion
    }
}
