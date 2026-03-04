/*using ProcessorScheduling.Scheduling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Diagnostics;
using System.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace ProcessorScheduling
{
    internal class ProcessorSimulator
    {
        #region Fields
        private int sysTick = -1;
        private int nextArrivedTime = 0;
        private int nextProcessIndex = 0;
        private List<IProcessControlBlockSnapshot> endedProcessSnapshots = new List<IProcessControlBlockSnapshot>();
        #endregion

        #region Constructor
        public ProcessorSimulator(Processor processScheduler, ProcessControlBlock[] processes)
        {
            ProcessScheduler = processScheduler;
            processScheduler.ActiveProcessChanging += ProcessScheduler_CurrentProcessChanging;
            ProcessScheduler.ActiveProcessChanged += ProcessScheduler_CurrentProcessChanged;

            Processes = processes;
            if (Processes.Length < 0)
            {
                throw new ArgumentException("模拟进程的数量不能为0。");
            }
        }
        #endregion

        #region Properties

        public double Tick { get => sysTick; }
        public Processor ProcessScheduler { get; }
        public ProcessControlBlock[] Processes { get; }
        #endregion

        #region Methods
        /// <summary>
        /// 开始模拟处理机调度过程。
        /// </summary>
        /// <param name="interval">设置系统时间间隔（以毫秒为单位）。</param>
        public void Start(int interval)
        {
            nextArrivedTime = Processes[nextProcessIndex].ArrivedTime;

            while (true)
            {
                sysTick++;
                if (sysTick == nextArrivedTime)
                {
                    ProcessControlBlock nextProcess = Processes[nextProcessIndex++];
                    if (nextProcessIndex < Processes.Length)
                    {
                        nextArrivedTime = Processes[nextProcessIndex].ArrivedTime;
                    }
                    ProcessScheduler.CreateProcess(nextProcess);
                    ProcessScheduler.Scheduling();
                }
                break;
                //Thread.Sleep(interval);
            }

            Console.Clear();
            PrintSnapshot();


            Console.ReadKey();
        }

        private void PrintSnapshot()
        {
            int tag = 0;
            foreach (IProcessControlBlockSnapshot snapshot in endedProcessSnapshots)
            {
                int count = 0;
                if (snapshot.Status == ProcessStatus.Paused)
                {
                    count = snapshot.ElapsedTime;
                }
                else if (snapshot.Status == ProcessStatus.Ended)
                {
                    count = snapshot.ElapsedTime;
                }

                if (snapshot.LastPausedSnapshot != null)
                {
                    count -= snapshot.LastPausedSnapshot.ElapsedTime;
                }

                for (int i = 0; i < count; i++)
                {
                    if (i == 0)
                    {
                        int cursorLeft = Console.CursorLeft;
                        Console.SetCursorPosition(cursorLeft, 1);
                        Console.Write(tag);
                        tag += snapshot.ElapsedTime;
                        Console.SetCursorPosition(cursorLeft, 0);
                    }
                    Graphics.DrawBlock(snapshot, i == 0);
                }


            }
            Console.SetCursorPosition(Console.CursorLeft, 1);
            Console.Write(tag);
        }

        private void PrintReadyList()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-Running");
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15}", "PID", "ProcessName", "ArrivedTime", "RemainingTime", "Priority", "WaitedTime", "ResponseRatio"));
            Console.BackgroundColor = Graphics.DefaultBackgroundColor;
            Console.ForegroundColor = Graphics.DefaultForegroundColor;
            ProcessControlBlock runningProcess = ProcessScheduler.ActiveProcess;
            string line = string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15:F2}\n",
                runningProcess.ProcessId, runningProcess.ProcessName, runningProcess.ArrivedTime, runningProcess.RemainingTime, runningProcess.Priority, runningProcess.WaitedTime, runningProcess.ResponseRatio);
            Graphics.DrawText(runningProcess, line);


            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-Ready");
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15}", "PID", "ProcessName", "ArrivedTime", "RemainingTime", "Priority", "WaitedTime", "ResponseRatio"));
            Console.BackgroundColor = Graphics.DefaultBackgroundColor;
            Console.ForegroundColor = Graphics.DefaultForegroundColor;
            foreach (ProcessControlBlock process in ProcessScheduler.ReadyList)
            {
                line = string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15:F2}\n",
                   process.ProcessId, process.ProcessName, process.ArrivedTime, process.RemainingTime, process.Priority, process.WaitedTime, process.ResponseRatio);
                Graphics.DrawText(process, line);
            }
        }

        private void ProcessScheduler_CurrentProcessChanging(object sender, ProcessSchedulingEventArgs e)
        {
            if (sender != null)
            {
                Processor scheduler = (Processor)sender;
                if (scheduler.ActiveProcess != null)
                {
                    scheduler.ActiveProcess.ProcessStatusChanged -= CurrentProcess_ProcessStatusChanged;
                    scheduler.ActiveProcess.ProcessProgressChanged -= CurrentProcess_ProcessProgressChanged;
                }
            }
        }

        private void CurrentProcess_ProcessProgressChanged(object sender, ProcessSchedulingEventArgs e)
        {
            sysTick++;
            if (sysTick == nextArrivedTime)
            {
                ProcessControlBlock nextProcess = Processes[nextProcessIndex++];
                if (nextProcessIndex < Processes.Length)
                {
                    nextArrivedTime = Processes[nextProcessIndex].ArrivedTime;
                }
                ProcessScheduler.CreateProcess(nextProcess);
                ProcessScheduler.Scheduling();
            }

            Console.Clear();

            PrintSnapshot();

            if (ProcessScheduler.ActiveProcess != null)
            {
                ProcessControlBlockSnapshot snapshot = ProcessControlBlockSnapshot.GetSnapshot(ProcessScheduler.ActiveProcess);

                int count = snapshot.ElapsedTime;
                if (snapshot.LastPausedSnapshot != null)
                {
                    count -= snapshot.LastPausedSnapshot.ElapsedTime;
                }

                for (int i = 0; i < count; i++)
                {
                    Graphics.DrawBlock(snapshot, i == 0);
                }
            }

            PrintReadyList();
        }

        private void ProcessScheduler_CurrentProcessChanged(object sender, ProcessSchedulingEventArgs e)
        {
            if (sender != null)
            {
                Processor scheduler = (Processor)sender;
                if (scheduler.ActiveProcess != null)
                {
                    scheduler.ActiveProcess.ProcessStatusChanged += CurrentProcess_ProcessStatusChanged;
                    scheduler.ActiveProcess.ProcessProgressChanged += CurrentProcess_ProcessProgressChanged;
                }
            }
        }

        private void CurrentProcess_ProcessStatusChanged(object sender, ProcessSchedulingEventArgs e)
        {
            if (e.ProcessSnapshot.Status == ProcessStatus.Ended || e.ProcessSnapshot.Status == ProcessStatus.Paused)
            {
                endedProcessSnapshots.Add(e.ProcessSnapshot);
            }
        }
        #endregion

        private static class Graphics
        {
            private static readonly object lockObject = new object();

            static Graphics()
            {
                BlockSize = 3;
                Colors = ((ConsoleColor[])Enum.GetValues(typeof(ConsoleColor))).Skip(1).Take(14).ToArray();
                DefaultBackgroundColor = Console.BackgroundColor;
                DefaultForegroundColor = Console.ForegroundColor;
            }

            public static int BlockSize { get; set; }
            public static ConsoleColor[] Colors { get; }
            public static ConsoleColor DefaultBackgroundColor { get; set; }
            public static ConsoleColor DefaultForegroundColor { get; set; }

            public static void DrawText(IProcessControlBlockSnapshot process, string text)
            {
                lock (lockObject)
                {
                    Console.BackgroundColor = DefaultBackgroundColor;
                    Console.ForegroundColor = Colors[process.ProcessId % (Colors.Length)];
                    Console.Write(text);// or use █
                    Console.BackgroundColor = DefaultBackgroundColor;
                    Console.ForegroundColor = DefaultForegroundColor;
                }
            }

            public static void DrawBlockText(IProcessControlBlockSnapshot process, string text)
            {
                lock (lockObject)
                {
                    Console.BackgroundColor = Colors[process.ProcessId % (Colors.Length)];
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write(text);// or use █
                    Console.BackgroundColor = DefaultBackgroundColor;
                    Console.ForegroundColor = DefaultForegroundColor;
                }
            }

            public static void DrawBlock(IProcessControlBlockSnapshot process, bool isDrawText = false)
            {
                lock (lockObject)
                {
                    Console.Write(" ");
                    if (isDrawText)
                    {
                        DrawBlockText(process, string.Format($"{{0,-{BlockSize}}}", process.ProcessName));
                    }
                    else
                    {
                        for (int i = 0; i < BlockSize; i++)
                        {
                            DrawBlockText(process, " ");// or use █

                        }
                    }

                }
            }
        }
    }
}
*/