//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;

//namespace LevelOne.DataSeeding
//{
//    public class DataSeeding
//    {
//        public static bool DataSeed(EslamFrontDbContext dbContext)
//        {
//            bool seeded = false;

//            if (!dbContext.Employees.Any())
//            {
//                var employeesData = File.ReadAllText(
//                    @"C:\Users\ascom\source\repos\LevelOne\LevelOne\Seeding\employees.json"
//                );

//                var employees = JsonSerializer.Deserialize<List<Employee>>(employeesData);

//                if (employees?.Count > 0)
//                {
//                    dbContext.AddRange(employees);
//                    dbContext.SaveChanges();
//                    seeded = true;
//                }
//            }

//            if (!dbContext.Departments.Any())
//            {
//                var departmentsData = File.ReadAllText(
//                   "C:\\Users\\ascom\\source\\repos\\LevelOne\\LevelOne\\Seeding\\departments.json"
//                );

//                var departments = JsonSerializer.Deserialize<List<Department>>(departmentsData);

//                if (departments?.Count > 0)
//                {
//                    dbContext.AddRange(departments);
//                    dbContext.SaveChanges();
//                    seeded = true;
//                }
//            }

//            return seeded;
//        }
//    }
//}
