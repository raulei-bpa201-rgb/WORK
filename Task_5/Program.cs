//Abstrakt class və interface-ləri birləşdirərək müxtəlif növ işçilər üçün maaş   hesablanması, performans qiymətləndirməsi və hesabat mexanizmini qurmaq.
//   1.IWorkable interface
// Metod :
// void Work();
//2.IReportable interface


//Metodlar :

//void GenerateReport();
//void ShowReport();
//İşçi öz işinə dair hesabat yarada və göstərə bilsin.
namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Devoloper devoloper = new Devoloper 
            {
                Name = "Namiq",
                Position = "Devoloper",
                BaseSalary = 4000,
                ProjectCount = 3
            };

            Intern intern = new Intern {
                Name = "Ali",
                Position = "Intern",
                BaseSalary = 800
            };

            Manager manager = new Manager {
                Name = "Akif",
                Position = "Manager",
                BaseSalary = 5000,
                TeamSize = 5
            };

            devoloper.DisplayInfo();
            devoloper.Work();
            devoloper.GenerateReport();
            Console.WriteLine(devoloper.CalculateSalary());
            devoloper.GiveBonus(400);

            Console.WriteLine("---------------------------------");
            
            manager.DisplayInfo();
            manager.Work();
            manager.GenerateReport();
            Console.WriteLine(manager.CalculateSalary());
            devoloper.GiveBonus(150);

            Console.WriteLine("---------------------------------");

            intern.DisplayInfo();
            intern.Work();
            intern.GenerateReport();
            Console.WriteLine(intern.CalculateSalary());
        }
    }
}
