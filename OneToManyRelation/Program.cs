
using OneToManyRelation.Models;

using AppDbContext context = new AppDbContext();
List<Employee> employees = new List<Employee>()
{
    new Employee(){Name = "Mehrshad", Family = "Khaki"},
    new Employee(){Name = "Reza", Family = "Absi"},
    new Employee() {Name = "ahmad", Family = "Heidari"}
};
var manager = new Employee() { Name = "Hossein", Family = "Khaki", Subordinates = employees };
context.Employees.Add(manager);
context.SaveChanges();


Console.ReadKey();