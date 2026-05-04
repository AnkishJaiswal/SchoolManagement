namespace SchoolManagement.Domain.Entities;

public class Salary
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public decimal Amount { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public DateTime PaidOnUtc { get; set; }
    public string? Reference { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
