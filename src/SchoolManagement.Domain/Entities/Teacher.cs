namespace SchoolManagement.Domain.Entities;

public class Teacher
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime HireDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
}
