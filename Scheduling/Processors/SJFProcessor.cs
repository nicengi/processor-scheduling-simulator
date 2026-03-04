using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用短进程优先调度方式。
    /// </summary>
    internal sealed class SJFProcessor : Processor
    {
        #region Fields
        private readonly List<ProcessControlBlock> readyList = new List<ProcessControlBlock>();
        #endregion

        #region Constructor
        public SJFProcessor()
        {
        }

        public SJFProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.SJF;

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
