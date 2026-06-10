using System.Collections.Generic;

namespace cheese_factory.Models;

public class Person
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
