using System.Text.Json.Serialization;

namespace SchoolManagement.Application.DTOs.Students;

public class StudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EnrollmentDateUtc { get; set; }
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAtUtc { get; set; }
}
