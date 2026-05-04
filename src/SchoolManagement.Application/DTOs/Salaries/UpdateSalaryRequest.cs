namespace SchoolManagement.Application.DTOs.Salaries;

public class UpdateSalaryRequest
{
    public decimal Amount { get; set; }
    public int PeriodYear { get; set; }
    public int PeriodMonth { get; set; }
    public DateTime PaidOnUtc { get; set; }
    public string? Reference { get; set; }
}
