using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    public class Intern : Employee, IWorkable, IReportable
    {
        public void BonusSalary(decimal salary)
        {
            Console.WriteLine("intern doesnt earn bonus");
        }
        public void GenerateReport() 
        {
            Console.WriteLine($"{Name} generated a report:");
            ShowReport();
        }
        public void ShowReport() 
        {
            Console.WriteLine("Learned basics of C#.");
        }

        public void Work() 
        {
            Console.WriteLine($"{Name} is working");
        }


        public override decimal CalculateSalary()
        {
            return BaseSalary;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Intern {Name} is assisting the development team."); 
        }
    }
}
