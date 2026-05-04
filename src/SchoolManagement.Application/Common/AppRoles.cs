namespace SchoolManagement.Application.Common;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Teacher = "Teacher";
    public const string Student = "Student";

    public static IReadOnlyList<string> All { get; } = new[] { Admin, Teacher, Student };
}
