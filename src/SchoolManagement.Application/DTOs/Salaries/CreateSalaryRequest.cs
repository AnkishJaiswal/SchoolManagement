namespace SchoolManagement.Application.DTOs.Salaries;

public class CreateSalaryRequest
{
    public int TeacherId { get; set; }
    public decimal Amount { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public DateTime PaidOnUtc { get; set; }
    public string? Reference { get; set; }
}
