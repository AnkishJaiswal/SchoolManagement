namespace SchoolManagement.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EnrollmentDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
