namespace Precious.Domain.Enums;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string ClientOperator = "ClientOperator";
    public const string Franchisee = "Franchisee";
    public const string Student = "Student";
    public const string ExamCandidate = "ExamCandidate";
}

public enum LoginPortal
{
    Admin = 1,
    Franchisee = 2,
    Student = 3,
    OnlineExam = 4
}
