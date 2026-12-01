using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PortfolioCms.Models;

/// <summary>Shared fields for anything that can be ordered and hidden from the website.</summary>
public abstract class Orderable
{
    public int Id { get; set; }
    [Display(Name = "Sort order")] public int SortOrder { get; set; }
    [Display(Name = "Publish")] public bool IsPublished { get; set; } = true;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ───────────── Work / projects ─────────────

public class Project : Orderable
{
    [Required, StringLength(150)] public string Title { get; set; } = "";
    [StringLength(160), Display(Name = "Slug (URL)")] public string? Slug { get; set; }
    [Required, StringLength(10)] public string Type { get; set; } = "web";
    [Required, StringLength(60)] public string Category { get; set; } = "Website";
    [Required, StringLength(10)] public string Year { get; set; } = DateTime.Now.Year.ToString();
    [StringLength(80), Display(Name = "Highlight pill")] public string Highlight { get; set; } = "";
    [StringLength(300)] public string Summary { get; set; } = "";
    [StringLength(500), Display(Name = "Dribbble / live link")] public string Url { get; set; } = "";
    [StringLength(20), Display(Name = "Colour 1")] public string Color1 { get; set; } = "#7f7bff";
    [StringLength(20), Display(Name = "Colour 2")] public string Color2 { get; set; } = "#3b2bd6";
    [StringLength(40)] public string? Badge { get; set; }
    [StringLength(500), Display(Name = "Card image")] public string? ImageUrl { get; set; }
    [StringLength(500), Display(Name = "Cover image")] public string? CoverUrl { get; set; }

    // Case study
    [StringLength(150)] public string? Client { get; set; }
    [StringLength(150)] public string? Role { get; set; }
    [StringLength(80)] public string? Duration { get; set; }
    [StringLength(200)] public string? Tools { get; set; }
    [StringLength(200)] public string? Team { get; set; }
    /// <summary>Shown as the "Result" row in the project page's details panel (under Services).</summary>
    [StringLength(1000)] public string? Result { get; set; }

    public List<ProjectMetric> Metrics { get; set; } = new();
    public List<ProjectStep> Steps { get; set; } = new();
    public List<ProjectImage> Gallery { get; set; } = new();
}

public class ProjectMetric
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(60)] public string Label { get; set; } = "";
    [StringLength(60)] public string Value { get; set; } = "";
    [StringLength(200)] public string Caption { get; set; } = "";
    [StringLength(30)] public string Icon { get; set; } = "star";
}

public class ProjectStep
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(100)] public string Title { get; set; } = "";
    /// <summary>Paragraphs separated by a blank line.</summary>
    public string Body { get; set; } = "";
}

public class ProjectImage
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(500)] public string Url { get; set; } = "";
}

// ───────────── Services ─────────────

public class Service : Orderable
{
    [Required, StringLength(120)] public string Title { get; set; } = "";
    [StringLength(140), Display(Name = "Slug (URL)")] public string? Slug { get; set; }
    [Required, StringLength(400), Display(Name = "Card text")] public string Summary { get; set; } = "";
    [StringLength(300), Display(Name = "Tags (comma separated)")] public string Tags { get; set; } = "";
    [Display(Name = "Icon (SVG inner markup)")] public string Icon { get; set; } = "";
    [StringLength(60), Display(Name = "Price (e.g. From $300)")] public string? Price { get; set; }

    // Detail page
    [StringLength(10), Display(Name = "Related work type")] public string? DetailType { get; set; }
    [StringLength(1000), Display(Name = "Detail page summary")] public string? DetailSummary { get; set; }

    public List<ServiceMetric> Metrics { get; set; } = new();
    public List<ServiceIncluded> Included { get; set; } = new();
    public List<ServiceStep> Steps { get; set; } = new();
}

public class ServiceMetric
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(60)] public string Label { get; set; } = "";
    [StringLength(80)] public string Value { get; set; } = "";
    [StringLength(30)] public string Icon { get; set; } = "clock";
}

public class ServiceIncluded
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(30)] public string Icon { get; set; } = "check";
    [StringLength(100)] public string Title { get; set; } = "";
    [StringLength(400)] public string Text { get; set; } = "";
}

public class ServiceStep
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int SortOrder { get; set; }
    [StringLength(100)] public string Title { get; set; } = "";
    [StringLength(400)] public string Text { get; set; } = "";
}

// ───────────── Blog ─────────────

public class Post : Orderable
{
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [StringLength(220), Display(Name = "Slug (URL)")] public string? Slug { get; set; }
    [Required, StringLength(40)] public string Category { get; set; } = "UI/UX";
    [DataType(DataType.Date), Display(Name = "Publish date")] public DateTime PublishedOn { get; set; } = DateTime.Today;
    [StringLength(20), Display(Name = "Read time (e.g. 6 min)")] public string ReadTime { get; set; } = "5 min";
    [StringLength(20), Display(Name = "Colour 1")] public string Color1 { get; set; } = "#7f7bff";
    [StringLength(20), Display(Name = "Colour 2")] public string Color2 { get; set; } = "#3b2bd6";
    [StringLength(10), Display(Name = "Placeholder art")] public string? Type { get; set; } = "web";
    [StringLength(500), Display(Name = "Cover image")] public string? ImageUrl { get; set; }
    [StringLength(500), Display(Name = "Outside link (Medium, LinkedIn…)")] public string? ExternalUrl { get; set; }
    [StringLength(400), Display(Name = "Article summary")] public string? ArticleSummary { get; set; }

    public List<PostBlock> Blocks { get; set; } = new();
}

public class PostBlock
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public int SortOrder { get; set; }
    /// <summary>p, h2, h3, quote or list</summary>
    [StringLength(10)] public string Kind { get; set; } = "p";
    /// <summary>For "list", one item per line.</summary>
    public string Text { get; set; } = "";
}

// ───────────── Small content ─────────────

public class Review : Orderable
{
    [Required, StringLength(600)] public string Quote { get; set; } = "";
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [StringLength(80)] public string Role { get; set; } = "";
    [StringLength(80)] public string Company { get; set; } = "";
    [StringLength(20), Display(Name = "Avatar colour 1")] public string ColorA { get; set; } = "#7f7bff";
    [StringLength(20), Display(Name = "Avatar colour 2")] public string ColorB { get; set; } = "#3b2bd6";
}

public class Faq : Orderable
{
    [Required, StringLength(40)] public string Pill { get; set; } = "";
    [Required, StringLength(200)] public string Question { get; set; } = "";
    [Required, StringLength(1000)] public string Answer { get; set; } = "";
}

/// <summary>One row of the Experience timeline on the About page.</summary>
public class Experience : Orderable
{
    [Required, StringLength(40), Display(Name = "Dates (e.g. 2024 — Now)")] public string When { get; set; } = "";
    [Required, StringLength(120), Display(Name = "Job title")] public string Title { get; set; } = "";
    [StringLength(200), Display(Name = "Company / details")] public string Subtitle { get; set; } = "";
    [StringLength(80), Display(Name = "Location (e.g. Remote)")] public string Location { get; set; } = "";
    [Display(Name = "Current job (shows the “Current” tag)")] public bool IsCurrent { get; set; }
}

/// <summary>A "Connect" link (Dribbble, GitHub, LinkedIn…) shown in the website's sidebar and/or footer.</summary>
public class SocialLink : Orderable
{
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, StringLength(500), Display(Name = "Link (https://… or mailto:…)")] public string Url { get; set; } = "";
    [StringLength(20), Display(Name = "Built-in icon")] public string Icon { get; set; } = "link";
    [StringLength(500), Display(Name = "Or upload your own icon")] public string? IconUrl { get; set; }
    [Display(Name = "Show in the sidebar (Connect)")] public bool ShowInSidebar { get; set; } = true;
    [Display(Name = "Show in the footer")] public bool ShowInFooter { get; set; } = true;
}

public class Tool : Orderable
{
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [StringLength(500), Display(Name = "Logo / image")] public string? ImageUrl { get; set; }
}

public class SiteSetting
{
    [Key, StringLength(60)] public string Key { get; set; } = "";
    [StringLength(1000)] public string Value { get; set; } = "";
    [StringLength(120)] public string Label { get; set; } = "";
}

public class Submission
{
    public int Id { get; set; }
    [StringLength(120)] public string Name { get; set; } = "";
    [StringLength(200)] public string Email { get; set; } = "";
    [StringLength(120)] public string? InquiryType { get; set; }
    [StringLength(200)] public string? Subject { get; set; }
    [StringLength(10000)] public string Message { get; set; } = "";
    [StringLength(500)] public string? PageUrl { get; set; }
    [StringLength(64)] public string? IpAddress { get; set; }
    public bool IsRead { get; set; }
    /// <summary>Outlook-style flag (follow up).</summary>
    public bool IsFlagged { get; set; }
    /// <summary>Moved to the Archive folder.</summary>
    public bool IsArchived { get; set; }
    /// <summary>In the Deleted folder (soft delete). Deleting from there removes it for good.</summary>
    public DateTime? DeletedAt { get; set; }
    /// <summary>When you last replied from the CMS.</summary>
    public DateTime? RepliedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AdminUser
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string UserName { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ───────────── Calendar ─────────────

/// <summary>A colour-coded calendar ("Work", "Personal"…) that events belong to. Like Google's "My calendars".</summary>
public class CalendarList
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, StringLength(9)] public string Color { get; set; } = "#3d7bff";
    public bool IsVisible { get; set; } = true;
    public int SortOrder { get; set; }
    public List<CalendarEvent> Events { get; set; } = [];
}

/// <summary>One event. Times are the admin's local wall-clock time. Repeating events store the first occurrence.</summary>
public class CalendarEvent
{
    public int Id { get; set; }
    public int CalendarListId { get; set; }
    public CalendarList? Calendar { get; set; }
    [Required, StringLength(200)] public string Title { get; set; } = "";
    /// <summary>Short line under the title (e.g. "Kick-off with Acme").</summary>
    [StringLength(200)] public string? Subtitle { get; set; }
    /// <summary>Cover image: an /uploads/… path from the Media library, or an https link.</summary>
    [StringLength(500)] public string? ImageUrl { get; set; }
    [StringLength(4000)] public string? Description { get; set; }
    [StringLength(300)] public string? Location { get; set; }
    public DateTime Start { get; set; }
    /// <summary>Exclusive end. For all-day events this is midnight after the last day.</summary>
    public DateTime End { get; set; }
    public bool AllDay { get; set; }
    /// <summary>Optional colour that overrides the calendar's colour.</summary>
    [StringLength(9)] public string? Color { get; set; }
    /// <summary>none, daily, weekdays, weekly, monthly, yearly.</summary>
    [StringLength(12)] public string Repeat { get; set; } = "none";
    /// <summary>Last day a repeating event may occur on (inclusive). Null = forever.</summary>
    public DateTime? RepeatUntil { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

// ───────────── Email (Inbox replies / new mail) ─────────────

/// <summary>An email sent from the Inbox (a reply to a website message, or a new mail).</summary>
public class OutgoingMail
{
    public int Id { get; set; }
    /// <summary>The website message this replies to (null for a new mail).</summary>
    public int? SubmissionId { get; set; }
    public Submission? Submission { get; set; }
    [Required, StringLength(1000)] public string To { get; set; } = "";
    [StringLength(1000)] public string? Cc { get; set; }
    [Required, StringLength(300)] public string Subject { get; set; } = "";
    [StringLength(50000)] public string Body { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    /// <summary>"sent" or "failed".</summary>
    [StringLength(10)] public string Status { get; set; } = "sent";
    [StringLength(1000)] public string? Error { get; set; }
    public List<MailAttachment> Attachments { get; set; } = [];
}

/// <summary>SMTP account used to send email. One row (Id = 1). The password is encrypted with ASP.NET Data Protection.</summary>
public class MailSettings
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)] public int Id { get; set; } = 1;
    [StringLength(200)] public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    /// <summary>Use STARTTLS (port 587). Almost every provider needs this on.</summary>
    public bool UseTls { get; set; } = true;
    [StringLength(200)] public string UserName { get; set; } = "";
    [StringLength(2000)] public string? PasswordProtected { get; set; }
    [StringLength(200)] public string FromEmail { get; set; } = "";
    [StringLength(120)] public string FromName { get; set; } = "";
    [StringLength(2000)] public string Signature { get; set; } = "";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsReady => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromEmail) && Port > 0;
}

/// <summary>A file attached to an email. Stored privately in App_Data/mail-attachments (not on the public website).</summary>
public class MailAttachment
{
    public int Id { get; set; }
    /// <summary>Null while it is only uploaded to a draft; set when the email is sent (or fails).</summary>
    public int? OutgoingMailId { get; set; }
    public OutgoingMail? Mail { get; set; }
    [Required, StringLength(255)] public string FileName { get; set; } = "";
    [Required, StringLength(80)] public string StoredName { get; set; } = "";
    [StringLength(120)] public string ContentType { get; set; } = "application/octet-stream";
    public long Size { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ───────────── Company / HR (employees, salary, leave, lunch, letters) ─────────────

/// <summary>A company employee. Admin-managed profile; salary, leave, lunch meals and letters hang off it.</summary>
public class Employee
{
    public int Id { get; set; }
    [StringLength(20), Display(Name = "Employee ID")] public string Code { get; set; } = "";
    [Required, StringLength(120), Display(Name = "Full name")] public string FullName { get; set; } = "";
    [StringLength(100)] public string Designation { get; set; } = "";
    [StringLength(100)] public string Department { get; set; } = "";
    [StringLength(200)] public string Email { get; set; } = "";
    [StringLength(40)] public string Phone { get; set; } = "";
    [StringLength(500), Display(Name = "Photo")] public string? PhotoUrl { get; set; }
    [DataType(DataType.Date), Display(Name = "Joining date")] public DateTime JoinDate { get; set; } = DateTime.Today;
    [DataType(DataType.Date), Display(Name = "Date of birth")] public DateTime? BirthDate { get; set; }
    [Column(TypeName = "decimal(12,2)"), Display(Name = "Monthly basic salary (৳)")] public decimal BasicSalary { get; set; }
    [Column(TypeName = "decimal(12,2)"), Display(Name = "Monthly allowance (৳)")] public decimal Allowance { get; set; }
    [Display(Name = "Paid leave days per year")] public int LeaveDaysPerYear { get; set; } = 20;
    [Display(Name = "Takes office lunch")] public bool LunchEnabled { get; set; } = true;
    [StringLength(300)] public string Address { get; set; } = "";
    [StringLength(200), Display(Name = "Emergency contact")] public string EmergencyContact { get; set; } = "";
    [StringLength(100), Display(Name = "Bank / bKash account")] public string PaymentAccount { get; set; } = "";
    [StringLength(2000)] public string Notes { get; set; } = "";
    /// <summary>active or left.</summary>
    [StringLength(10)] public string Status { get; set; } = "active";
    [StringLength(5), Display(Name = "Blood group")] public string BloodGroup { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // ── Employee platform (/portal) ── never bound from admin forms; see EmployeesController.Edit.
    /// <summary>The employee may log in to the Employee platform.</summary>
    public bool PortalEnabled { get; set; }
    public string? PortalPasswordHash { get; set; }
    /// <summary>Changes when the password is reset or access is turned off, which logs out every open session.</summary>
    [StringLength(40)] public string? PortalStamp { get; set; }
    /// <summary>True after the admin sets a temporary password: the employee must choose their own first.</summary>
    public bool PortalMustChangePassword { get; set; }
    public DateTime? PortalLastLoginAt { get; set; }
    /// <summary>When the employee last changed their own details on the platform.</summary>
    public DateTime? SelfUpdatedAt { get; set; }

    public List<SalaryPayment> Salaries { get; set; } = [];
    public List<LeaveRequest> Leaves { get; set; } = [];
    public List<MealEntry> Meals { get; set; } = [];
    public List<EmployeeLetter> Letters { get; set; } = [];
}

/// <summary>One month's salary for one employee. Month is the 1st day of that month.</summary>
public class SalaryPayment
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime Month { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal Basic { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal Allowance { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal Bonus { get; set; }
    [Column(TypeName = "decimal(12,2)")] public decimal Deduction { get; set; }
    /// <summary>Lunch meals × the employee's price per meal (Lunch meals page).</summary>
    [Column(TypeName = "decimal(12,2)")] public decimal MealDeduction { get; set; }
    public int MealCount { get; set; }
    [StringLength(300)] public string Note { get; set; } = "";
    /// <summary>unpaid or paid.</summary>
    [StringLength(10)] public string Status { get; set; } = "unpaid";
    public DateTime? PaidOn { get; set; }
    [StringLength(40)] public string Method { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped] public decimal Gross => Basic + Allowance + Bonus;
    [NotMapped] public decimal Net => Gross - Deduction - MealDeduction;
}

public class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    /// <summary>casual, sick, annual, maternity, unpaid, other.</summary>
    [StringLength(20)] public string Type { get; set; } = "casual";
    public DateTime From { get; set; } = DateTime.Today;
    public DateTime To { get; set; } = DateTime.Today;
    [StringLength(1000)] public string Reason { get; set; } = "";
    /// <summary>pending, approved or rejected.</summary>
    [StringLength(10)] public string Status { get; set; } = "pending";
    [StringLength(500)] public string DecisionNote { get; set; } = "";
    /// <summary>Applied by the employee on the Employee platform (not typed in by the admin).</summary>
    public bool AppliedByEmployee { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAt { get; set; }

    [NotMapped] public int Days => Math.Max(1, (To.Date - From.Date).Days + 1);
}

/// <summary>Lunch meals one employee took on one day (usually 0 or 1; guests make it more).</summary>
public class MealEntry
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime Date { get; set; }
    public int Count { get; set; }
}

/// <summary>An official letter to an employee: appreciation, congratulation, warning, show-cause, disciplinary action…</summary>
public class EmployeeLetter
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    [StringLength(20)] public string Kind { get; set; } = "appreciation";
    [Required, StringLength(200)] public string Subject { get; set; } = "";
    [StringLength(20000)] public string Body { get; set; } = "";
    public DateTime IssuedOn { get; set; } = DateTime.Today;
    public DateTime? EmailedAt { get; set; }
    [StringLength(1000)] public string? EmailError { get; set; }
    /// <summary>When the employee first opened it on the Employee platform.</summary>
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// ───────────── Tasks (CMS + Employee platform) ─────────────

/// <summary>A piece of work given to one employee (or not assigned yet). Shown as a board and a list.</summary>
public class WorkTask
{
    public int Id { get; set; }
    [Required, StringLength(200)] public string Title { get; set; } = "";
    [StringLength(8000)] public string Description { get; set; } = "";
    /// <summary>Who does it. Null = not assigned yet.</summary>
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    /// <summary>todo, doing, review or done.</summary>
    [StringLength(10)] public string Status { get; set; } = "todo";
    /// <summary>low, normal, high or urgent.</summary>
    [StringLength(10)] public string Priority { get; set; } = "normal";
    public DateTime? DueDate { get; set; }
    /// <summary>Free label, e.g. a client or project name.</summary>
    [StringLength(60)] public string Label { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    /// <summary>Last change or comment, and who made it ("admin" or "employee"). Drives the "new" badges.</summary>
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    [StringLength(10)] public string LastActivityBy { get; set; } = "admin";
    public DateTime? AdminSeenAt { get; set; }
    public DateTime? EmployeeSeenAt { get; set; }

    public List<TaskComment> Comments { get; set; } = [];
    public List<TaskChecklistItem> Checklist { get; set; } = [];
    public List<TaskAttachment> Attachments { get; set; } = [];

    [NotMapped] public bool IsOverdue => DueDate is DateTime d && Status != "done" && d.Date < DateTime.Today;
    [NotMapped] public bool NewForAdmin => LastActivityBy == "employee" && (AdminSeenAt is null || LastActivityAt > AdminSeenAt);
    [NotMapped] public bool NewForEmployee => LastActivityBy == "admin" && (EmployeeSeenAt is null || LastActivityAt > EmployeeSeenAt);
}

/// <summary>A comment, or a history line ("system") such as a status change.</summary>
public class TaskComment
{
    public int Id { get; set; }
    public int WorkTaskId { get; set; }
    public WorkTask? Task { get; set; }
    /// <summary>admin, employee or system.</summary>
    [StringLength(10)] public string AuthorType { get; set; } = "admin";
    [StringLength(120)] public string AuthorName { get; set; } = "";
    [StringLength(4000)] public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class TaskChecklistItem
{
    public int Id { get; set; }
    public int WorkTaskId { get; set; }
    public WorkTask? Task { get; set; }
    [StringLength(200)] public string Text { get; set; } = "";
    public bool IsDone { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>
/// A file on a task (Word, PDF, photo, PowerPoint, Excel…). Stored privately in the CMS's App_Data/task-files folder
/// (not on the website), and only downloadable by the admin or the employee the task belongs to.
/// </summary>
public class TaskAttachment
{
    public int Id { get; set; }
    public int WorkTaskId { get; set; }
    public WorkTask? Task { get; set; }
    /// <summary>The name shown and used for downloading, e.g. "Pricing page v2.pdf".</summary>
    [Required, StringLength(255)] public string FileName { get; set; } = "";
    /// <summary>Random name on disk, e.g. "9f2c….pdf".</summary>
    [Required, StringLength(80)] public string StoredName { get; set; } = "";
    [StringLength(120)] public string ContentType { get; set; } = "application/octet-stream";
    public long Size { get; set; }
    /// <summary>admin or employee.</summary>
    [StringLength(10)] public string UploadedByType { get; set; } = "admin";
    [StringLength(120)] public string UploadedByName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
