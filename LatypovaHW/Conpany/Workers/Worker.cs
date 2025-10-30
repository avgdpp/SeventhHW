using System.Runtime;

namespace LatypovaHW.Conpany.Workers
{
    internal class Worker
    {
        private string _name;
        private JobTitle _jobTitle;
        private DateTime? _busy;
        private JobTitle? _from;
        public string Name { get { return _name; } set { _name = value; } }
        public JobTitle JobTitle { get { return _jobTitle; } set { _jobTitle = value; } }
        public DateTime? Busy { get { return _busy; } set { _busy = value; } }
        public JobTitle? From { get { return _from; } set { _from = value; } }

        public Worker(string name, JobTitle jobTitle)
        {
            Name = name;
            JobTitle = jobTitle;
            Busy = null;
            From = null;
        }
        public void Write()
        {
            Console.WriteLine($"{Name}, {JobTitle}, {(Busy is null? "халявит": $"занят до {Busy}")}, {(From is null? "радуется жинзни": $"ненавидит сотрудника с должносью {From}")}");
        }
    }
}
