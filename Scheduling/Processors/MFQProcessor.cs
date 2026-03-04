using System;
using System.Collections.Generic;
using System.Linq;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用多级反馈队列调度方式。
    /// </summary>
    internal sealed class MFQProcessor : Processor
    {
        #region Fields
        private List<ProcessControlBlockQueue> queueList = new List<ProcessControlBlockQueue>();
        #endregion

        #region Constructor
        public MFQProcessor()
        {
            //ActiveQueue = queueList[0];
        }

        public MFQProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.MFQ;

        public override ProcessControlBlock[][] ReadyLists
        {
            get
            {
                return queueList.Select(q => q.ToArray()).ToArray();
            }
        }

        public ProcessControlBlockQueue ActiveQueue { get; private set; }
        #endregion

        #region Methods
        public void CreateQueue(int timeSliceSize, int priority)
        {
            queueList.Add(new ProcessControlBlockQueue(timeSliceSize, priority));
        }

        protected override IProcessControlBlockSnapshot ProcessArrivedHandler(ProcessControlBlock process)
        {
            if (process == null)
            {
                throw new ArgumentNullException(nameof(process));
            }
            queueList[0].Enqueue(process);

            // 如果当前存在活动进程，判断是否需要抢占
            if (ActiveProcess != EmptyProcess)
            {
                for (int i = 0; i < queueList.Count; i++)
                {
                    IProcessControlBlockSnapshot activeProcessSnapshot = null;
                    ProcessControlBlockQueue queue = queueList[i];

                    if (queue.Priority < ActiveQueue.Priority && queue.Count > 0)
                    {
                        ActiveProcess.Pause();

                        ActiveQueue.Enqueue(ActiveProcess);
                        activeProcessSnapshot = ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);

                        ProcessControlBlock firstReadyProcess = queue.Dequeue();

                        // 分配时间片
                        firstReadyProcess.TimeSliceCount = queue.TimeSliceSize;
                        //if (firstReadyProcess.TimeSliceCount <= 0)
                        //{
                        //    firstReadyProcess.TimeSliceCount = queue.TimeSliceSize;
                        //}

                        ActiveQueue = queue;
                        ActiveProcess = firstReadyProcess;

                        // 发生抢占，返回被抢占进程的快照
                        return activeProcessSnapshot;
                    }
                }
            }

            return null;
        }

        protected override void ProcessSchedulingHandler()
        {
            for (int i = 0; i < queueList.Count; i++)
            {
                ProcessControlBlockQueue queue = queueList[i];
                if (ActiveProcess == EmptyProcess)
                {
                    if (queue.Count > 0)
                    {
                        ProcessControlBlock firstReadyProcess = queue.Dequeue();

                        // 分配时间片
                        firstReadyProcess.TimeSliceCount = queue.TimeSliceSize;
                        //if (firstReadyProcess.TimeSliceCount <= 0)
                        //{
                        //    firstReadyProcess.TimeSliceCount = queue.TimeSliceSize;
                        //}

                        ActiveQueue = queue;
                        ActiveProcess = firstReadyProcess;
                    }
                }
            }
        }

        protected override void ActiveProcessSteppingHandler()
        {

        }

        protected override IProcessControlBlockSnapshot ActiveProcessSteppedHandler()
        {
            if (ActiveProcess != EmptyProcess)
            {
                if (ActiveProcess.TimeSliceCount == 0)
                {
                    // 时间片用完，暂停进程
                    ActiveProcess.Pause();

                    // 如果剩余时间大于 0 ，表示进程还未结束
                    if (ActiveProcess.RemainingTime > 0)
                    {
                        // 将未执行完的进程插入到下一级队列尾部
                        int nextIndex = queueList.IndexOf(ActiveQueue) + 1;
                        if (nextIndex >= queueList.Count)
                        {
                            nextIndex--;
                        }
                        queueList[nextIndex].Enqueue(ActiveProcess);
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

        #region Classes
        public class ProcessControlBlockQueue : Queue<ProcessControlBlock>
        {
            #region Fields
            private int timeSliceSize;
            #endregion


            #region Constructor
            public ProcessControlBlockQueue()
            {
                TimeSliceSize = 1;
            }

            public ProcessControlBlockQueue(int timeSliceSize, int priority) : this()
            {
                TimeSliceSize = timeSliceSize;
                Priority = priority;
            }
            #endregion

            #region Properties
            public int TimeSliceSize
            {
                get { return timeSliceSize; }
                set
                {
                    if (value <= 0)
                    {
                        throw new ArgumentException(nameof(timeSliceSize));
                    }
                    timeSliceSize = value;
                }
            }
            public int Priority { get; set; }
            #endregion
        }
        #endregion
    }
}
