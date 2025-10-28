using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_5;

//Employee adlı abstract class


//Property-lər:

//string Name;
//string Position;
//decimal BaseSalary;



//Abstrakt metodlar:

//public abstract decimal CalculateSalary();
//public abstract void DisplayInfo();
//Normal metod:  
//public void GiveBonus(decimal amount)
//  İşçiyə bonus əlavə edir və yeni maaşı hesablayır.
namespace Task_5
{
    public abstract class Employee
    {
        public string Name { get; set; }
        public string Position {  get; set; }
        public decimal BaseSalary { get; set; }

        public abstract decimal CalculateSalary();
        public abstract void DisplayInfo();
        public void GiveBonus(decimal amount){ }
    }
}
