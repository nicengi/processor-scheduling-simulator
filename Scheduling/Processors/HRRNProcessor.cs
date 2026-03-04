using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用高响应比优先调度方式。
    /// </summary>
    internal sealed class HRRNProcessor : Processor
    {
        #region Fields
        private readonly List<ProcessControlBlock> readyList = new List<ProcessControlBlock>();
        #endregion

        #region Constructor
        public HRRNProcessor()
        {
        }

        public HRRNProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.HRRN;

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
                    // 计算每个进程的响应比，并进行排序
                    readyList.Sort((p1, p2) =>
                    {
                        return p2.ResponseRatio.CompareTo(p1.ResponseRatio);
                    });

                    // 获取响应比最高的进程
                    ProcessControlBlock firstReadyProcess = readyList[0];

                    // 将其移出就绪进程列表，并设置为活动进程（上处理机）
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
/*            // 当前进程执行时，为就绪队列中的进程增加等待时间
            foreach (ProcessControlBlock process in readyList)
            {
                process.WaitedTime++;
            }
*/
            return ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
        }
        #endregion
    }
}
