namespace Precious.Domain.Entities;

public sealed class CourseCatalogItem
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public string CourseFullName { get; set; } = string.Empty;
    public int? Price { get; set; }
    public string? Semester { get; set; }
    public int? NoOfMonths { get; set; }
}

public sealed class StudentVerificationRecord
{
    public long StudentId { get; set; }
    public string FormNo { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string PeriodFromTo { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
    public bool IsShow { get; set; }
    public bool IsAdmit { get; set; }
    public bool IsProjectShow { get; set; }
}

public sealed class PublicResultRecord
{
    public long ResultId { get; set; }
    public long StudentId { get; set; }
    public string RollNo { get; set; } = string.Empty;
    public string CandidateName { get; set; } = string.Empty;
    public string FatherName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string PeriodFromTo { get; set; } = string.Empty;
    public int? Total { get; set; }
    public decimal? Percentage { get; set; }
    public string? Divisions { get; set; }
    public int? PublishFlag { get; set; } // legacy m2 == 1
    public bool IsProjectShow { get; set; }
}

public sealed class HardwareStatusRecord
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Hid { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string ProductItemName { get; set; } = string.Empty;
    public string Problem { get; set; } = string.Empty;
    public decimal AmountCharged { get; set; }
    public decimal AmountReceived { get; set; }
    public decimal DueAmount { get; set; }
    public string ProductStatus { get; set; } = string.Empty;
    public string WarrantyStatus { get; set; } = string.Empty;
    public DateTime? DeliveryDate { get; set; }
    public string? Remark { get; set; }
}

public sealed class StudentEnquiryRecord
{
    public int Sid { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string DateEnquire { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string ParentOccupa { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public string Media { get; set; } = string.Empty;
    public string Remark { get; set; } = string.Empty;
    public string? Follow1 { get; set; }
    public string? Date1 { get; set; }
    public string? Follow2 { get; set; }
    public string? Date2 { get; set; }
    public string? Follow3 { get; set; }
    public string? Date3 { get; set; }
}

public sealed class MetaTagRecord
{
    public int Id { get; set; }
    public string Page { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Descriptions { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Copyright { get; set; } = string.Empty;
    public string Robots { get; set; } = string.Empty;
    public string GoogleSiteVerification { get; set; } = string.Empty;
    public string MsValidate { get; set; } = string.Empty;
}
