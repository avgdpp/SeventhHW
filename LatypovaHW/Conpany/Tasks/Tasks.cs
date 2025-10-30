using LatypovaHW.Conpany.Workers;
namespace LatypovaHW.Conpany.Tasks
{
    internal class Tasks
    {
        private JobTitle _from;
        private string _description;
        private DateTime _start;
        private DateTime _end;
        private Status _status;

        public JobTitle From { get { return _from; } set { _from = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public DateTime Start { get { return _start; } set { _start = value; } }
        public DateTime End { get { return _end; } set { _end = value; } }
        public Status Status { get { return _status; } set { _status = value; } }
        public Tasks(JobTitle from, string description, DateTime start, DateTime end)
        {
            From = from;
            Description = description;
            Start = start;
            End = end;
            Status = Status.Waiting;
        }

        private static List<JobTitle> ToCalculator(JobTitle from)
        {
            Dictionary<JobTitle, List<JobTitle>> fromTo = new Dictionary<JobTitle, List<JobTitle>>
            {
                [JobTitle.CEO] = new List<JobTitle> { JobTitle.financialDirector, JobTitle.automationDirector },
                [JobTitle.financialDirector] = new List<JobTitle> { JobTitle.generelAccountant },
                [JobTitle.automationDirector] = new List<JobTitle> { JobTitle.generalIT, JobTitle.deputyGIT },
                [JobTitle.generelAccountant] = new List<JobTitle> { JobTitle.accountant },
                [JobTitle.generalIT] = new List<JobTitle> { JobTitle.generalNet, JobTitle.generalDev },
                [JobTitle.deputyGIT] = new List<JobTitle> { JobTitle.generalNet, JobTitle.generalDev },
                [JobTitle.generalNet] = new List<JobTitle> { JobTitle.net },
                [JobTitle.deputyGD] = new List<JobTitle> { JobTitle.develop },
                [JobTitle.deputyGN] = new List<JobTitle> { JobTitle.net },
                [JobTitle.generalDev] = new List<JobTitle> { JobTitle.develop }
            };
            return fromTo[from];
        }
        public void Task(Worker[] workersList)
        {
            List<JobTitle> to = ToCalculator(From);
            foreach (var worker in workersList)
            {
                if (to.Contains(worker.JobTitle) && (worker.Busy <= Start || worker.Busy is null))
                {
                    worker.Busy = End;
                    worker.From = From;
                    Status = Status.InProcess;
                    break;
                }
            }
            
        }
    }
}
