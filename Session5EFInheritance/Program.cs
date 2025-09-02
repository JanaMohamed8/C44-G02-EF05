using Session5EFInheritance.Models;

namespace Session5EFInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using InheritanceDbContext dbContext = new InheritanceDbContext();
            #region Create (TPC)
            // FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            // {
            //     Name = "Jana",
            //     Age = 21,
            //     Address = "Cairo",
            //     Salary = 10_000,
            //     StartDate = DateTime.Now,
            // };

            // dbContext.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            // {
            //     Name = "hoda",
            //     Age = 21,
            //     Address = "Cairo",
            //     HourRate = 222,
            //     CountOfHours = 20,
            // };

            // dbContext.Add(partTimeEmployee);

            // dbContext.SaveChanges();
            #endregion
            #region Read (TPC)
            //var Employee =  (from FT in dbContext.FullTimeEmployees
            //                 where FT.Id == 1
            //                 select FT).FirstOrDefault();
            //if (Employee is not null)
            //{
            //    Console.WriteLine($"Name : {Employee.Name} :: Salary : {Employee.Salary}");
            //}
            //var EmployeePt = (from FT in dbContext.PartTimeEmployees
            //                where FT.Id == 1
            //                select FT).FirstOrDefault();
            //if (EmployeePt is not null)
            //{
            //    Console.WriteLine($"Name : {EmployeePt.Name} :: HourRate : {EmployeePt.HourRate}");
            //}
            #endregion
            #region Create (TPH)
            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "Jana",
            //    Age = 21,
            //    Address = "Cairo",
            //    Salary = 10_000,
            //    StartDate = DateTime.Now,
            //};

            //dbContext.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "hoda",
            //    Age = 21,
            //    Address = "Cairo",
            //    HourRate = 222,
            //    CountOfHours = 20,
            //};

            //dbContext.Add(partTimeEmployee);

            //dbContext.SaveChanges();
            #endregion
            #region Read (TPH)
            //var Employees = from FT in dbContext.Employees
            //                select FT;

            //foreach (var item in Employees.OfType<FullTimeEmployee>())
            //{
            //    Console.WriteLine($"Name : {item.Name}");
            //}

            #endregion
            #region Create (TPH)
            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "Jana",
            //    Age = 21,
            //    Address = "Cairo",
            //    Salary = 10_000,
            //    StartDate = DateTime.Now,
            //};

            //dbContext.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "hoda",
            //    Age = 21,
            //    Address = "Cairo",
            //    HourRate = 222,
            //    CountOfHours = 20,
            //};

            //dbContext.Add(partTimeEmployee);

            //dbContext.SaveChanges();
            #endregion
            #region Local Key Word
            //var Employee = dbContext.Employees.FirstOrDefault();
            //if (Employee is not null)
            //{
            //    Console.WriteLine(Employee.Age);
            //    Employee.Age = 0; //Local
            //}
            //var Result = dbContext.Employees.Local.Any(e=>e.Age == 0);
            //Console.WriteLine(Result);
            // Result = dbContext.Employees.Any(e => e.Age == 0);
            //Console.WriteLine(Result);
            #endregion
        }
    }
}
