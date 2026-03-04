using ProcessorScheduling.Scheduling;
using ProcessorScheduling.Scheduling.Processors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ProcessorScheduling
{
    internal class Program
    {
        private static readonly int defaultInterval = 1000;
        public static Processor Processor { get; set; }

        private static void Main(string[] args)
        {

            //args = new string[] { "mfq", "mfq.csv", "1", "2", "4" };

            Console.Write(">");
            args = Console.ReadLine().Split(' ');

            if (args.Length > 0 && args[0].ToLower() == "help")
            {
                // TODO: print help info.
                return;
            }

            if (args.Length < 2)
            {
                Console.WriteLine("无效命令。输入“HELP”查看命令帮助。");
                return;
            }

            // 从文件读取进程
            Queue<ProcessControlBlock> processes = new Queue<ProcessControlBlock>();
            string filePath = args[1];
            if (File.Exists(filePath))
            {
                int processIdCount = 1100;
                using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    // 忽略第一行表头
                    string line = reader.ReadLine();

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] values = line.Split(',');

                        ProcessControlBlock pcb = new ProcessControlBlock()
                        {
                            ProcessId = processIdCount++,
                            ProcessName = values[0],
                            ArrivedTime = int.Parse(values[1]),
                            RequestTime = int.Parse(values[2]),
                            Priority = int.Parse(values[3]),
                        };

                        processes.Enqueue(pcb);
                    }
                }
            }


            if (Enum.TryParse(args[0].ToUpper(), out ProcessorType processorType))
            {
                Processor = ProcessorFactory.Create(processorType, defaultInterval);

                Processor.Processes = processes;
                Processor.ActiveProcessStepped += Processor_ActiveProcessStepped;

                if (Processor.ProcessorType == ProcessorType.MFQ)
                {
                    if (args.Length < 3)
                    {
                        Console.WriteLine("无效命令。输入“HELP”查看命令帮助。");
                        return;
                    }

                    for (int i = 2; i < args.Length; i++)
                    {
                        MFQProcessor processor = (MFQProcessor)Processor;
                        processor.CreateQueue(int.Parse(args[i]), i - 2);
                    }
                }

                if (Processor.ProcessorType == ProcessorType.RR)
                {
                    if (args.Length < 3)
                    {
                        Console.WriteLine("无效命令。输入“HELP”查看命令帮助。");
                        return;
                    }

                    RRProcessor processor = (RRProcessor)Processor;
                    processor.TimeSliceSize = int.Parse(args[2]);
                }


                Console.Title = Processor.ProcessorType.ToString();
                Processor.Start();
            }

            Console.Clear();
            ConsoleWriter.WriteProcessedSnapshotsBlock();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            ConsoleWriter.WriteProcessorAnalysisTable(Processor.ProcessedSnapshots);
            // Console.WriteLine($"FreeTime: {Processor.FreeTime}");
            Console.Read();
        }

        private static void Processor_ActiveProcessStepped(object sender, ProcessSchedulingEventArgs e)
        {
            Console.Clear();

            ConsoleWriter.WriteProcessedSnapshotsBlock();
            ConsoleWriter.WriteProcessSnapshotBlock(Processor.ActiveProcess);

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();

            Console.BackgroundColor = ConsoleWriter.DefaultBackgroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(string.Format("System Time(s): {0,-5} Free Time(s): {1,-5}", Processor.SystemTime, Processor.FreeTime));
            Console.BackgroundColor = ConsoleWriter.DefaultBackgroundColor;
            Console.ForegroundColor = ConsoleWriter.DefaultForegroundColor;

            Console.WriteLine();

            ConsoleWriter.WriteProcessInfoTable(new IProcessControlBlockSnapshot[] { Processor.ActiveProcess }, "Running List");

            Console.WriteLine();
            Console.WriteLine();
            for (int i = 0; i < Processor.ReadyLists.Length; i++)
            {
                IProcessControlBlockSnapshot[] snapshots = Processor.ReadyLists[i];
                ConsoleWriter.WriteProcessInfoTable(snapshots, $"Ready List {i}");
                Console.WriteLine();
                Console.WriteLine();
            }
        }

        private static class ConsoleWriter
        {
            #region Fields
            public static readonly int DefaultBlockSize = 3;
            #endregion

            #region Constructor
            static ConsoleWriter()
            {
                Colors = ((ConsoleColor[])Enum.GetValues(typeof(ConsoleColor))).Skip(9).Take(14).ToArray();
                DefaultBackgroundColor = Console.BackgroundColor;
                DefaultForegroundColor = Console.ForegroundColor;
            }
            #endregion

            #region Properties
            public static ConsoleColor[] Colors { get; }
            public static ConsoleColor DefaultBackgroundColor { get; set; }
            public static ConsoleColor DefaultForegroundColor { get; set; }
            #endregion

            #region Methods
            public static ConsoleColor GetColor(int seed)
            {
                return Colors[seed % (Colors.Length)];
            }

            public static void WriteText(ConsoleColor foregroundColor, string text)
            {
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = foregroundColor;
                Console.Write(text);
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;
            }

            public static void WriteBackgroundText(ConsoleColor backgroundColor, string text)
            {

                Console.BackgroundColor = backgroundColor;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Write(text);
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;

            }

            public static void WriteBlock(ConsoleColor backgroundColor, int blockSize, string text = null)
            {
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;
                Console.Write(" ");
                if (text != null)
                {
                    WriteBackgroundText(backgroundColor, string.Format($"{{0,-{blockSize}}}", text));
                }
                else
                {
                    for (int i = 0; i < blockSize; i++)
                    {
                        WriteBackgroundText(backgroundColor, " "); // or use █

                    }
                }
            }

            public static void WriteProcessedSnapshotsBlock()
            {
                int endedTimeTag = 0;
                WriteTimeTag(endedTimeTag);
                foreach (IProcessControlBlockSnapshot snapshot in Processor.ProcessedSnapshots)
                {
                    WriteProcessSnapshotBlock(snapshot);
                    endedTimeTag += snapshot.ElapsedTime;
                    if (snapshot.LastPausedSnapshot != null)
                    {
                        endedTimeTag -= snapshot.LastPausedSnapshot.ElapsedTime;
                    }
                    WriteTimeTag(endedTimeTag);
                }
            }

            public static void WriteProcessSnapshotBlock(IProcessControlBlockSnapshot snapshot)
            {
                int blockCount = snapshot.ElapsedTime;

                if (snapshot.LastPausedSnapshot != null)
                {
                    blockCount -= snapshot.LastPausedSnapshot.ElapsedTime;
                }

                for (int i = 0; i < blockCount; i++)
                {
                    ConsoleColor backgroundColor = GetColor(snapshot.ProcessId);
                    if (snapshot.ProcessId == 0)
                    {
                        // 系统空闲进程特殊显示
                        backgroundColor = ConsoleColor.DarkGray;
                        WriteBlock(backgroundColor, DefaultBlockSize, "EMP");
                    }
                    else
                    {
                        WriteBlock(backgroundColor, DefaultBlockSize, i == 0 ? snapshot.ProcessName : null);
                    }
                }
            }

            public static void WriteTimeTag(int timeTag)
            {
                int originalCursorLeft = Console.CursorLeft;
                int originalCursorTop = Console.CursorTop;

                Console.SetCursorPosition(originalCursorLeft, originalCursorTop + 1);
                Console.Write(timeTag);
                Console.SetCursorPosition(originalCursorLeft, originalCursorTop);
            }

            public static void WriteProcessInfoTable(IProcessControlBlockSnapshot[] processes, string title)
            {
                if (processes != null)
                {
                    Console.WriteLine(title);
                }

                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15}",
                                                "PID", "ProcessName", "ArrivedTime", "RemainingTime", "Priority", "WaitedTime", "ResponseRatio"));
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;


                foreach (IProcessControlBlockSnapshot process in processes)
                {
                    ConsoleColor lineColor = GetColor(process.ProcessId);
                    string lineText = string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}{5,-15}{6,-15:F2}\n",
                       process.ProcessId, process.ProcessName, process.ArrivedTime,
                       process.RemainingTime, process.Priority, process.WaitedTime,
                       process.ResponseRatio);
                    WriteText(lineColor, lineText);
                }
            }

            public static void WriteProcessorAnalysisTable(IProcessControlBlockSnapshot[] processes)
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-20}{5,-20}{6,-15}",
                                                "PID", "ProcessName", "ArrivedTime", "RequestTime", "TurnaroundTime", "TurnaroundTime(W)", "WaitedTime"));
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;

                int doneTime = 0;
                double turnaroundTimeSum = 0;
                double turnaroundTimeWSum = 0;
                double waitedTimeSum = 0;

                foreach (IProcessControlBlockSnapshot process in processes)
                {
                    doneTime += process.ElapsedTime;
                    if (process.LastPausedSnapshot != null)
                    {
                        doneTime -= process.LastPausedSnapshot.ElapsedTime;
                    }

                    //ConsoleColor lineColor = DefaultForegroundColor;
                    ConsoleColor lineColor = GetColor(process.ProcessId);
                    double turnaroundTime = doneTime - process.ArrivedTime;
                    double turnaroundTimeW = turnaroundTime / process.RequestTime;
                    double waitedTime = turnaroundTime - process.RequestTime;

                    turnaroundTimeSum += turnaroundTime;
                    turnaroundTimeWSum += turnaroundTimeW;
                    waitedTimeSum += waitedTime;

                    string lineText = string.Format("{0,-15}{1,-15}{2,-15}{3,-15}{4,-20:F2}{5,-20:F2}{6,-15:F2}\n",
                       process.ProcessId, process.ProcessName, process.ArrivedTime,
                       process.RequestTime, turnaroundTime, turnaroundTimeW,
                       waitedTime);
                    WriteText(lineColor, lineText);
                }

                int processCount = processes.Length;
                string endLineText = string.Format("{0,60}{1,-20:F2}{2,-20:F2}{3,-15:F2}\n",
                   string.Empty,
                   turnaroundTimeSum / processCount,
                   turnaroundTimeWSum / processCount,
                   waitedTimeSum / processCount);

                Console.BackgroundColor = ConsoleColor.DarkGray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(endLineText);
                Console.BackgroundColor = DefaultBackgroundColor;
                Console.ForegroundColor = DefaultForegroundColor;
            }
            #endregion
        }
    }
}
