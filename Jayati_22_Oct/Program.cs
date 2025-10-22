using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jayati_22_Oct
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "A", Department = "HR", Salary = 35000, Age = 30 },
            new Employee { Id = 2, Name = "B", Department = "HR", Salary = 50000, Age = 29 },
            new Employee { Id = 3, Name = "C", Department = "HR", Salary = 45000, Age = 31 },
            
            new Employee { Id = 7, Name = "G", Department = "IT", Salary = 55000, Age = 26 },
            new Employee { Id = 8, Name = "H", Department = "IT", Salary = 60000, Age = 27 },
            new Employee { Id = 9, Name = "I", Department = "IT", Salary = 80000, Age = 33 },
            new Employee { Id = 10, Name = "J", Department = "IT", Salary = 110000, Age = 38 },
            new Employee { Id = 11, Name = "K", Department = "IT", Salary = 85000, Age = 34 },
           
            new Employee { Id = 17, Name = "Q", Department = "Finance", Salary = 40000, Age = 30 },
            new Employee { Id = 18, Name = "R", Department = "Finance", Salary = 45000, Age = 31 },
            new Employee { Id = 19, Name = "S", Department = "Finance", Salary = 50000, Age = 32 },
            new Employee { Id = 20, Name = "T", Department = "Finance", Salary = 60000, Age = 33 },
           };

            // === Company-wide Stats ===
            int totalEmployees = employees.Count();
            decimal totalSalary = employees.Sum(e => e.Salary);
            decimal averageSalary = employees.Average(e => e.Salary);
            int youngestAge = employees.Min(e => e.Age);
            int oldestAge = employees.Max(e => e.Age);

            Console.WriteLine("Company-wide Summary:");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Total Employees       : {totalEmployees}");
            Console.WriteLine($"Total Salary Payout   : ₹{totalSalary:N0}");
            Console.WriteLine($"Average Salary        : ₹{averageSalary:N0}");
            Console.WriteLine($"Youngest Employee Age : {youngestAge}");
            Console.WriteLine($"Oldest Employee Age   : {oldestAge}");
            Console.WriteLine();

            // === Department-wise Summary ===
            Console.WriteLine("Department-wise Summary:");
            Console.WriteLine("--------------------------------------------");

            var departmentSummary = employees
                .GroupBy(e => e.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    MinSalary = g.Min(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary)
                });

            foreach (var dept in departmentSummary)
            {
                Console.WriteLine($"{dept.Department,-10} → Count: {dept.Count},  Avg Salary: ₹{dept.AvgSalary:N0}, Min: ₹{dept.MinSalary:N0}, Max: ₹{dept.MaxSalary:N0}");
            }
        }
    }

}
