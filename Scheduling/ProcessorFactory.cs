using ProcessorScheduling.Scheduling.Processors;

namespace ProcessorScheduling.Scheduling
{
    internal static class ProcessorFactory
    {
        public static Processor Create(ProcessorType schedulingType, int interval = 1000)
        {
            switch (schedulingType)
            {
                default:
                case ProcessorType.FCFS:
                    return new FCFSProcessor(interval);
                case ProcessorType.SJF:
                    return new SJFProcessor(interval);
                case ProcessorType.RR:
                    return new RRProcessor(interval);
                case ProcessorType.PSA:
                    return new PSAProcessor(interval);
                case ProcessorType.HRRN:
                    return new HRRNProcessor(interval);
                case ProcessorType.MFQ:
                    return new MFQProcessor(interval);
                case ProcessorType.SRTN:
                    return new SRTNProcessor(interval);
            }
        }
    }
}
