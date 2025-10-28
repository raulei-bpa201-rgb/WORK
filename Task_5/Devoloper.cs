using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    public class Devoloper : Employee, IWorkable, IReportable
    {
        public int ProjectCount {  get; set; }

        public void BonusSalary(decimal salary)
        {

        }
        public void GenerateReport() 
        {
            Console.WriteLine($"{Name} generated a report:");
            ShowReport();
        }
        public void ShowReport() 
        {
            Console.WriteLine("Completed 3 new modules");
        }

        public void Work() 
        {
            Console.WriteLine($"{Name} is working"); 
        }


        public override decimal CalculateSalary()
        {
            return BaseSalary + ProjectCount * 200;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Devoloper {Name} started working on {ProjectCount} projects."); 
        }
    }
}
