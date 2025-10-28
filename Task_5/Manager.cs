using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    public class Manager : Employee, IWorkable, IReportable
    {
        public int TeamSize { get; set; }

        public void BonusSalary(decimal salary)
        {
            Console.WriteLine(TeamSize * salary); 
        }
        public void GenerateReport()
        {
            Console.WriteLine($"{Name} generated a report:"); 
            ShowReport();
        }
        public void ShowReport()
        {
            Console.WriteLine("Team performance improved by 20%.");
        }

        public void Work() 
        {
            Console.WriteLine($"{Name} is working");
        }


        public override decimal CalculateSalary()
        {
            return BaseSalary + TeamSize * 200;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Manager {Name} managing {TeamSize} people.");
        }
        
    }
}
