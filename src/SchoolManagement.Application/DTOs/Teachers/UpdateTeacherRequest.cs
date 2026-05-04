namespace SchoolManagement.Application.DTOs.Teachers;

public class UpdateTeacherRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime HireDateUtc { get; set; }
}
