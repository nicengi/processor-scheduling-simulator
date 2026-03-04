using System;
using System.Collections.Generic;

namespace ProcessorScheduling.Scheduling.Processors
{
    /// <summary>
    /// 实现 <see cref="Processor"/>，使用抢占式优先级调度方式。
    /// </summary>
    internal sealed class PSAProcessor : Processor
    {
        #region Fields
        private readonly List<ProcessControlBlock> readyList = new List<ProcessControlBlock>();
        #endregion

        #region Constructor
        public PSAProcessor()
        {
        }

        public PSAProcessor(int interval) : base(interval)
        {
        }
        #endregion

        #region Properties
        public override ProcessorType ProcessorType => ProcessorType.PSA;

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

            // 将就绪队列按优先级和到达时间排序
            readyList.Sort((p1, p2) =>
            {
                if (p2.Priority != p1.Priority)
                {
                    return p2.Priority.CompareTo(p1.Priority);
                }
                else
                {
                    return p1.ArrivedTime.CompareTo(p2.ArrivedTime);
                }
            });

            // 如果当前存在活动进程，判断是否需要抢占
            if(ActiveProcess != EmptyProcess)
            {
                IProcessControlBlockSnapshot activeProcessSnapshot = null;

                // 获取优先级最高的进程
                ProcessControlBlock firstReadyProcess = readyList[0];

                if (firstReadyProcess.Priority > ActiveProcess.Priority)
                {
                    ActiveProcess.Pause();
                    activeProcessSnapshot = ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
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
                    // 将就绪队列按优先级和到达时间排序
                    readyList.Sort((p1, p2) =>
                    {
                        if (p2.Priority != p1.Priority)
                        {
                            return p2.Priority.CompareTo(p1.Priority);
                        }
                        else
                        {
                            return p1.ArrivedTime.CompareTo(p2.ArrivedTime);
                        }
                    });

                    // 获取优先级最高的进程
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
            return ProcessControlBlockSnapshot.GetSnapshot(ActiveProcess);
        }
        #endregion
    }
}
