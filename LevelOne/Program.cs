using LevelOne;
using Microsoft.EntityFrameworkCore;
//sqlusing LevelOne.DataSeeding;

using (EslamFrontDbContext dbContext = new EslamFrontDbContext())
{
    var Employee01 = dbContext.Employees.FirstOrDefault(E=>E.Id==1);
    if(Employee01 is not null)
    {
        Console.WriteLine($"EmployeeId is :{Employee01.Id}");
        Console.WriteLine($"Employee Name is :{Employee01.Name}");
        Console.WriteLine($"Employee Department Name is :{Employee01.EmpAddress}");
    }
    //EAGER lOADING شغوف بيخلص شغله بدري بدري
    var Employee02 = dbContext.Employees.Include(E => E.Department).FirstOrDefault();
    //
    var Employee03 = dbContext.Employees.Include(E => E.Department)
        .Where(E => E.DepartmentId == 1).ToList();
    //if(Employee03 is not null)
    //foreach(var item in Employee03)
    //    {
    //        Console.WriteLine($"Employee Name is :{Employee03.Id}");
    //    }

}

