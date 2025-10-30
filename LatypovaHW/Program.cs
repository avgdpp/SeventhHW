using LatypovaHW.Conpany.Workers;
using LatypovaHW.Conpany.Tasks;
namespace HomeWork
{
    class Program
    {
        public static void Main()
        {
            Worker[] workers = new Worker[]
            {
                new Worker("Тимур", JobTitle.CEO),
                new Worker("Рашид", JobTitle.financialDirector),
                new Worker("О Ильхам", JobTitle.automationDirector),
                new Worker("Лукас", JobTitle.generelAccountant),
                new Worker("Оркадий", JobTitle.generalIT),
                new Worker("Володя", JobTitle.deputyGIT),
                new Worker("Ильшат", JobTitle.generalNet),
                new Worker("Иваныч", JobTitle.deputyGN),
                new Worker("Илья", JobTitle.net),
                new Worker("Витя", JobTitle.net),
                new Worker("Женя", JobTitle.net),
                new Worker("Сергей", JobTitle.generalDev),
                new Worker("Ляйсан", JobTitle.deputyGD),
                new Worker("Марат", JobTitle.develop),
                new Worker("Дина", JobTitle.develop),
                new Worker("Ильдар", JobTitle.develop),
                new Worker("Антон", JobTitle.develop)
            };
            Tasks task1 = new Tasks(JobTitle.CEO, "бла бла бла бла нужно больше денег",DateTime.Now, DateTime.Now.AddDays(180));
            Tasks task2 = new Tasks(JobTitle.automationDirector, "директор ругаетс, нужно больше работать", DateTime.Now, DateTime.Now.AddDays(120));
            Tasks task3 = new Tasks(JobTitle.financialDirector, "опять работа", DateTime.Now, DateTime.Now.AddDays(70));
            Tasks task4 = new Tasks(JobTitle.generalIT, "работай больше и лучше или тебя уваолят", DateTime.Now, DateTime.Now.AddDays(30));
            Tasks task5 = new Tasks(JobTitle.generalDev, "следующая неделя без сна", DateTime.Now, DateTime.Now.AddDays(10));
            Tasks task6 = new Tasks(JobTitle.deputyGD, "хотя бы кнопки покрась", DateTime.Now, DateTime.Now.AddDays(10));
            Tasks[] taskList = new Tasks[] {task1, task2, task3, task4, task5, task6};
            foreach (var task in taskList)
            {
                task.Task(workers);
            }
            foreach (var worker in workers)
            {
                worker.Write();
            }
            
        }
    }
}