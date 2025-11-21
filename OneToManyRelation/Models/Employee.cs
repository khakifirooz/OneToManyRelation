namespace OneToManyRelation.Models;


// self refrencing
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Family { get; set; }
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public List<Employee>? Subordinates { get; set; }
}
