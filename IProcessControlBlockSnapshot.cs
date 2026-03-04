using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProcessorScheduling
{
    /// <summary>
    /// 进程控制块快照，保存某一时刻的进程控制信息。
    /// </summary>
    internal interface IProcessControlBlockSnapshot
    {
        int ProcessId { get; }
        string ProcessName { get; }
        int Priority { get; }
        ProcessStatus Status { get; }
        int ArrivedTime { get; }
        int RequestTime { get; }
        int ElapsedTime { get; }
        int WaitedTime { get; }
        int RemainingTime { get; }
        double ResponseRatio { get; }
        int TimeSliceCount { get; }
        IProcessControlBlockSnapshot LastPausedSnapshot { get; }
    }
}
