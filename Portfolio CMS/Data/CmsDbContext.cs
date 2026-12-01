using Microsoft.EntityFrameworkCore;
using PortfolioCms.Models;

namespace PortfolioCms.Data;

public class CmsDbContext(DbContextOptions<CmsDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMetric> ProjectMetrics => Set<ProjectMetric>();
    public DbSet<ProjectStep> ProjectSteps => Set<ProjectStep>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<ServiceMetric> ServiceMetrics => Set<ServiceMetric>();
    public DbSet<ServiceIncluded> ServiceIncluded => Set<ServiceIncluded>();
    public DbSet<ServiceStep> ServiceSteps => Set<ServiceStep>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostBlock> PostBlocks => Set<PostBlock>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<SocialLink> SocialLinks => Set<SocialLink>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<Submission> Submissions => Set<Submission>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<CalendarList> CalendarLists => Set<CalendarList>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<OutgoingMail> OutgoingMails => Set<OutgoingMail>();
    public DbSet<MailSettings> MailSettings => Set<MailSettings>();
    public DbSet<MailAttachment> MailAttachments => Set<MailAttachment>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<SalaryPayment> SalaryPayments => Set<SalaryPayment>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<MealEntry> MealEntries => Set<MealEntry>();
    public DbSet<EmployeeLetter> EmployeeLetters => Set<EmployeeLetter>();
    public DbSet<WorkTask> WorkTasks => Set<WorkTask>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<TaskChecklistItem> TaskChecklistItems => Set<TaskChecklistItem>();
    public DbSet<TaskAttachment> TaskAttachments => Set<TaskAttachment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Project>().HasIndex(p => p.Slug).IsUnique().HasFilter("[Slug] IS NOT NULL");
        b.Entity<Service>().HasIndex(s => s.Slug).IsUnique().HasFilter("[Slug] IS NOT NULL");
        b.Entity<Post>().HasIndex(p => p.Slug).IsUnique().HasFilter("[Slug] IS NOT NULL");
        b.Entity<AdminUser>().HasIndex(u => u.UserName).IsUnique();
        b.Entity<Submission>().HasIndex(s => s.CreatedAt);
        b.Entity<CalendarEvent>().HasIndex(e => new { e.Start, e.End });
        b.Entity<OutgoingMail>().HasIndex(m => m.SentAt);
        b.Entity<MailAttachment>().HasOne(a => a.Mail).WithMany(m => m.Attachments).HasForeignKey(a => a.OutgoingMailId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OutgoingMail>().HasOne(m => m.Submission).WithMany().HasForeignKey(m => m.SubmissionId).OnDelete(DeleteBehavior.SetNull);
        // HR: deleting an employee removes their salary, leave, meal and letter records.
        b.Entity<SalaryPayment>().HasIndex(x => new { x.EmployeeId, x.Month }).IsUnique();
        b.Entity<SalaryPayment>().HasOne(x => x.Employee).WithMany(e => e.Salaries).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<LeaveRequest>().HasOne(x => x.Employee).WithMany(e => e.Leaves).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<LeaveRequest>().HasIndex(x => new { x.Status, x.From });
        // Tasks: deleting an employee keeps their tasks, just unassigned.
        b.Entity<WorkTask>().HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<WorkTask>().HasIndex(x => new { x.Status, x.DueDate });
        b.Entity<WorkTask>().HasIndex(x => x.EmployeeId);
        b.Entity<TaskComment>().HasOne(x => x.Task).WithMany(t => t.Comments).HasForeignKey(x => x.WorkTaskId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TaskChecklistItem>().HasOne(x => x.Task).WithMany(t => t.Checklist).HasForeignKey(x => x.WorkTaskId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<TaskAttachment>().HasOne(x => x.Task).WithMany(t => t.Attachments).HasForeignKey(x => x.WorkTaskId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<MealEntry>().HasIndex(x => new { x.EmployeeId, x.Date }).IsUnique();
        b.Entity<MealEntry>().HasOne(x => x.Employee).WithMany(e => e.Meals).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<EmployeeLetter>().HasOne(x => x.Employee).WithMany(e => e.Letters).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<CalendarEvent>().HasOne(e => e.Calendar).WithMany(c => c.Events).HasForeignKey(e => e.CalendarListId).OnDelete(DeleteBehavior.Cascade);
    }
}
