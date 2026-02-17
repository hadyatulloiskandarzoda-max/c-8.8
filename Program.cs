using Domain;
using Domain.Models;
using Infrastructor;
using Infrastructor.Services;


EmployeeServices employeeServices = new();

Employee employee = new Employee()
{
    Firstname = "Abdullo",
    Lastname = "Abduloyev",
    BirthDate = 20,
    Salary = 10000,
};

Employee employee1 = new Employee()
{
    Firstname = "Salomzoda",
    Lastname = "Abdusalom",
    BirthDate = 30,
    Salary = 95959,
};

Employee employee2 = new Employee()
{
    Firstname = "Iskandarzoda",
    Lastname = "Hadyatullo",
    BirthDate = 18,
    Salary = 9999998999999,
};



DepatmentServices departmentServices = new();

Department department = new Department()
{
  Name = "Said",
  Description = "Doctor",  
};

Department departmen1 = new Department()
{
  Name = "Asad",
  Description = "menenmger",  
};

Department departmen2 = new Department()
{
  Name = "Yqubov",
  Description = "policeofficer",  
};


departmentServices.AddDepartments(department);
departmentServices.AddDepartments(departmen1);
departmentServices.AddDepartments(departmen2);
Console.WriteLine(departmentServices.CountDepartments(department));
List<Department> departments = departmentServices.GetDepartments();
foreach (var obwiydepartment in departments)
{
    Console.WriteLine($"{obwiydepartment.Name}\t {obwiydepartment.Description}");
}


employeeServices.AddEmployee(employee);
employeeServices.AddEmployee(employee1);
employeeServices.AddEmployee(employee2);
Console.WriteLine(employeeServices.CountEmployees(employee));
List<Employee> employees = employeeServices.GetEmployees();
foreach (var obwiyemployee in employees)
{
    Console.WriteLine($"{obwiyemployee.Firstname}\t {obwiyemployee.Lastname}\t {obwiyemployee.BirthDate}\t {obwiyemployee.Salary}");
}
