using System;
using System.Collections.Generic;
using System.Threading;

namespace ProcessorScheduling.Scheduling
{
    /// <summary>
    /// 处理机基类。抽象类。
    /// </summary>
    internal abstract class Processor
    {
        #region Fields
        /// <summary>
        /// 获取或设置处理机系统最大运行时间。
        /// </summary>
        public static int MaxSystemTime = 30;

        /// <summary>
        /// 获取或设置用于模拟调度的进程（达时间按顺序排列）队列。
        /// </summary>
        public Queue<ProcessControlBlock> Processes = new Queue<ProcessControlBlock>();

        /// <summary>
        /// 系统空闲进程，在没有进程到达时占用处理机。此字段为只读。
        /// </summary>
        public readonly ProcessControlBlock EmptyProcess;

        protected int systemTime = -1;
        protected int freeTime = -1;
        protected readonly List<IProcessControlBlockSnapshot> processedSnapshots = new List<IProcessControlBlockSnapshot>();

        private ProcessControlBlock activeProcess;
        private ProcessControlBlock nextArrivedProcess;
        #endregion

        #region Constructor
        public Processor()
        {
            Interval = 1000;
            EmptyProcess = new ProcessControlBlock()
            {
                ProcessId = 0,
                ProcessName = "Empty Process",
                RequestTime = MaxSystemTime,
            };
            EmptyProcess.Start();
            ActiveProcess = EmptyProcess;
        }

        public Processor(int interval) : this()
        {
            Interval = interval;
        }
        #endregion

        #region Properties
        /// <summary>
        /// 获取处理机类型。
        /// </summary>
        public abstract ProcessorType ProcessorType { get; }

        /// <summary>
        /// 获取当前正在执行的进程。并引发 <see cref="ActiveProcessChanging"/> 和 <see cref="ActiveProcessChanged"/> 事件。
        /// 此属性的值设置为 <see cref="EmptyProcess"/> 时，表示处理机处于空闲状态，可以开始调度。
        /// </summary>
        public ProcessControlBlock ActiveProcess
        {
            get
            {
                return activeProcess;
            }

            protected set
            {
                IProcessControlBlockSnapshot snapshot = null;
                if (value != null)
                {
                    snapshot = ProcessControlBlockSnapshot.GetSnapshot(value);
                }

                OnActiveProcessChanging(snapshot);
                activeProcess = value;
                if (activeProcess != null)
                {
                    // 触发时间后 activeProcess 的可能发生变化，重新创建快照
                    snapshot = ProcessControlBlockSnapshot.GetSnapshot(activeProcess);
                }
                OnActiveProcessChanged(snapshot);
            }
        }

        /// <summary>
        /// 获取或设置上一个活动进程的快照。
        /// </summary>
        public IProcessControlBlockSnapshot LastActiveProcessSnapshot { get; protected set; }

        /// <summary>
        /// 获取就绪队列的集合。
        /// </summary>
        public abstract ProcessControlBlock[][] ReadyLists { get; }

        /// <summary>
        /// 获取已处理完成（结束或挂起）的进程快照集合。
        /// </summary>
        public IProcessControlBlockSnapshot[] ProcessedSnapshots
        {
            get
            {
                return processedSnapshots.ToArray();
            }
        }

        /// <summary>
        /// 获取处理机系统时间。
        /// </summary>
        public int SystemTime
        {
            get
            {
                return systemTime;
            }
        }

        /// <summary>
        /// 获取处理机空闲时间。
        /// </summary>
        public int FreeTime
        {
            get
            {
                return freeTime;
            }
        }

        /// <summary>
        /// 获取或设置处理机系统时间步长（以毫秒为单位）。
        /// </summary>
        public int Interval { get; set; }
        #endregion

        #region Events
        /// <summary>
        /// 在 <see cref="ActiveProcess"/> 属性的值被改变时触发。
        /// </summary>
        public event EventHandler<ProcessSchedulingEventArgs> ActiveProcessChanging;

        /// <summary>
        /// 在 <see cref="ActiveProcess"/> 属性的值被改变时触发。
        /// </summary>
        public event EventHandler<ProcessSchedulingEventArgs> ActiveProcessChanged;

        /// <summary>
        /// 在 <see cref="ActiveProcess"/> 步进（经过一个单位系统时间）时发生。
        /// </summary>
        public event EventHandler<ProcessSchedulingEventArgs> ActiveProcessStepped;

        /// <summary>
        /// 引发 <see cref="ActiveProcessChanging"/> 事件。
        /// </summary>
        /// <param name="e"></param>
        protected void OnActiveProcessChanging(IProcessControlBlockSnapshot snapshot)
        {
            ActiveProcessChanging?.Invoke(this, new ProcessSchedulingEventArgs(snapshot));
        }

        /// <summary>
        /// 引发 <see cref="ActiveProcessChanged"/> 事件。
        /// </summary>
        /// <param name="e"></param>
        protected void OnActiveProcessChanged(IProcessControlBlockSnapshot snapshot)
        {
            ActiveProcessChanged?.Invoke(this, new ProcessSchedulingEventArgs(snapshot));
        }

        /// <summary>
        /// 引发 <see cref="ActiveProcessStepped"/> 事件。
        /// </summary>
        /// <param name="e"></param>
        protected void OnActiveProcessStepped(IProcessControlBlockSnapshot snapshot)
        {
            ActiveProcessStepped?.Invoke(this, new ProcessSchedulingEventArgs(snapshot));
        }
        #endregion

        #region Methods
        /// <summary>
        /// 进程到达处理。当有新的进程到达时调用此方法。发生抢占时返回被抢占进程的快照。
        /// </summary>
        /// <param name="process">到达的进程。</param>
        protected abstract IProcessControlBlockSnapshot ProcessArrivedHandler(ProcessControlBlock process);

        /// <summary>
        /// 进程调度处理。当处理机处于空闲状态时调用此方法。
        /// </summary>
        protected abstract void ProcessSchedulingHandler();

        /// <summary>
        /// 活动进程 <see cref="ActiveProcess"/> 进行步进 <see cref="ProcessControlBlock.Step"/> 之前调用此方法。
        /// </summary>
        protected abstract void ActiveProcessSteppingHandler();

        /// <summary>
        /// 活动进程 <see cref="ActiveProcess"/> 进行步进 <see cref="ProcessControlBlock.Step"/> 之后调用此方法。
        /// </summary>
        /// <returns>处理结束后的 <see cref="ActiveProcess"/> 快照。</returns>
        protected abstract IProcessControlBlockSnapshot ActiveProcessSteppedHandler();

        /// <summary>
        /// 开始处理调度过程。
        /// </summary>
        public void Start()
        {
            if (Processes.Count > 0)
            {
                nextArrivedProcess = Processes.Dequeue();

/*                if(nextArrivedProcess.ArrivedTime == 0)
                {
                    ProcessArrivedHandler(nextArrivedProcess);
                    ProcessSchedulingHandler();
                }*/
            }

            while (true)
            {
                Thread.Sleep(Interval);

                systemTime++;

                if (ActiveProcess == EmptyProcess)
                {
                    ProcessSchedulingHandler();
                    if (systemTime >= MaxSystemTime)
                    {
                        // 调度结束后到达最大系统时间
                        // 处理机停止
                        return;
                    }
                    else if (ActiveProcess != EmptyProcess)
                    {
                        /*
                          此处有两种可能：
                            1.调度结束后有新进程占用处理机，执行新进程
                            2.调度结束后没有新进程占用处理机，继续执行空闲进程
                         */


                        // 暂停空闲进程，并创建快照
                        if (EmptyProcess.Status == ProcessStatus.Running)
                        {
                            EmptyProcess.Pause();
                            IProcessControlBlockSnapshot emptyProcessSnapshot = ProcessControlBlockSnapshot.GetSnapshot(EmptyProcess);
                            processedSnapshots.Add(emptyProcessSnapshot);
                            LastActiveProcessSnapshot = emptyProcessSnapshot;
                        }

                        // 调度结束后有新进程占用处理机，执行新进程
                        ActiveProcess.Start();
                    }
                    else
                    {
                        freeTime++;

                        // 调度结束后没有新进程占用处理机，继续执行空闲进程
                        if (EmptyProcess.Status != ProcessStatus.Running)
                        {
                            EmptyProcess.Start();
                        }
                    }
                }

                if(ActiveProcess == null)
                {
                    ActiveProcess = EmptyProcess;

                    continue;
                }

                if (ActiveProcess.Status != ProcessStatus.Running)
                {
                    // 非正常调度抢占处理机的进程，运行到此处时仍旧处于就绪状态
                    // 开始执行进程
                    ActiveProcess.Start();
                }

                ActiveProcessSteppingHandler();
                ActiveProcess.Step();

                foreach (ProcessControlBlock[] readyList in ReadyLists)
                {
                    foreach (ProcessControlBlock process in readyList)
                    {
                        // 当前进程执行时，为就绪队列中的进程增加等待时间
                        process.WaitedTime++;
                    }
                }

                if (nextArrivedProcess != null && systemTime == nextArrivedProcess.ArrivedTime)
                {
                    IProcessControlBlockSnapshot arrivedSnapshot = ProcessArrivedHandler(nextArrivedProcess);

                    if (arrivedSnapshot != null)
                    {
                        // 为被抢占的进程创建快照
                        if (arrivedSnapshot.Status == ProcessStatus.Ended || arrivedSnapshot.Status == ProcessStatus.Paused)
                        {
                            processedSnapshots.Add(arrivedSnapshot);
                            LastActiveProcessSnapshot = arrivedSnapshot;
                        }
                    }

                    nextArrivedProcess = null;

                    if (Processes.Count > 0)
                    {
                        nextArrivedProcess = Processes.Dequeue();
                    }
                }

                IProcessControlBlockSnapshot activeSnapshot = ActiveProcessSteppedHandler();
                OnActiveProcessStepped(activeSnapshot);
                if (activeSnapshot != null)
                {
                    // 进程暂停或结束时，创建快照。将处理机设置为空闲状态
                    if (activeSnapshot.Status == ProcessStatus.Ended || activeSnapshot.Status == ProcessStatus.Paused)
                    {
                        processedSnapshots.Add(activeSnapshot);
                        LastActiveProcessSnapshot = activeSnapshot;
                        ActiveProcess = EmptyProcess;
                    }
                }
            }
        }
        #endregion
    }
}
