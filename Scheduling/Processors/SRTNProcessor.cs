using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用最短优先剩余调度方式。
    /// </summary>
    internal sealed class SRTNProcessor : Processor
    {
        #region Fields
        private readonly List<ProcessControlBlock> readyList = new List<ProcessControlBlock>();
        #endregion

        #region Constructor
        public SRTNProcessor()
        {
        }

        public SRTNProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.SRTN;

        public override ProcessControlBlock[][] ReadyLists
        {
            get
            {
                return new ProcessControlBlock[][] { readyList.ToArray() };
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
            readyList.Add(process);

            readyList.Sort((p1, p2) =>
            {
                return p1.RemainingTime.CompareTo(p2.RemainingTime);
            });

            // 如果当前存在活动进程，判断是否需要抢占
            if (ActiveProcess != EmptyProcess)
            {
                IProcessControlBlockSnapshot activeProcessSnapshot = null;

                // 获取优先级最高的进程
                ProcessControlBlock firstReadyProcess = readyList[0];

                if (firstReadyProcess.RemainingTime < ActiveProcess.RemainingTime)
                {
                    ActiveProcess.Pause();
                    activeProcessSnapshot = ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
                    processedSnapshots.Add(activeProcessSnapshot);
                    LastActiveProcessSnapshot = activeProcessSnapshot;
                    readyList.Add(ActiveProcess);

                    // 将其移出就绪进程列表，并设置为活动进程（上处理机）
                    readyList.Remove(firstReadyProcess);
                    ActiveProcess = firstReadyProcess;
                }

                // 发生抢占时，返回被抢占进程的快照
                return activeProcessSnapshot;
            }

            return null;
        }

        protected override void ProcessSchedulingHandler()
        {
            if (LastActiveProcessSnapshot == null || LastActiveProcessSnapshot.Status == ProcessStatus.Ended)
            {
                if (readyList.Count > 0)
                {
                    readyList.Sort((p1, p2) =>
                    {
                        return p1.RemainingTime.CompareTo(p2.RemainingTime);
                    });

                    ProcessControlBlock firstReadyProcess = readyList[0];

                    readyList.Remove(firstReadyProcess);
                    ActiveProcess = firstReadyProcess;
                }
            }
        }

        protected override void ActiveProcessSteppingHandler()
        {

        }

        protected override IProcessControlBlockSnapshot ActiveProcessSteppedHandler()
        {
            return ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
        }
        #endregion
    }
}
