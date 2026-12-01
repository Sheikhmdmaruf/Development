using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioCms.Data;

namespace PortfolioCms.Controllers;

/// <summary>
/// GET /search?q=… — content search for the Ctrl+K palette: projects, blog posts, services, reviews,
/// FAQ, experience, tools, social links and inbox messages. Returns up to 6 matches per kind.
/// Each result opens its list page with ?find={id}; admin.js scrolls to that item and highlights it.
/// </summary>
public class SearchController(CmsDbContext db) : Controller
{
    public record Hit(string Group, string Label, string Sub, string Href, bool Published);

    [HttpGet]
    public async Task<IActionResult> Index(string? q)
    {
        q = q?.Trim();
        if (string.IsNullOrEmpty(q) || q.Length < 2) return Json(Array.Empty<Hit>());
        const int take = 6;
        var hits = new List<Hit>();

        hits.AddRange(await db.Projects.AsNoTracking()
            .Where(p => p.Title.Contains(q) || p.Category.Contains(q) || p.Summary.Contains(q) || (p.Client ?? "").Contains(q))
            .OrderBy(p => p.SortOrder).Take(take)
            .Select(p => new Hit("Work", p.Title, p.Category + " · " + p.Year, "/projects?find=" + p.Id, p.IsPublished)).ToListAsync());

        hits.AddRange(await db.Posts.AsNoTracking()
            .Where(p => p.Title.Contains(q) || p.Category.Contains(q) || (p.ArticleSummary ?? "").Contains(q))
            .OrderByDescending(p => p.PublishedOn).Take(take)
            .Select(p => new Hit("Blog", p.Title, p.Category, "/posts?find=" + p.Id, p.IsPublished)).ToListAsync());

        hits.AddRange(await db.Services.AsNoTracking()
            .Where(s => s.Title.Contains(q) || s.Summary.Contains(q) || s.Tags.Contains(q))
            .OrderBy(s => s.SortOrder).Take(take)
            .Select(s => new Hit("Services", s.Title, s.Price ?? "", "/services?find=" + s.Id, s.IsPublished)).ToListAsync());

        hits.AddRange(await db.Reviews.AsNoTracking()
            .Where(r => r.Name.Contains(q) || r.Company.Contains(q) || r.Quote.Contains(q))
            .OrderBy(r => r.SortOrder).Take(take)
            .Select(r => new Hit("Reviews", r.Name, r.Company, "/reviews?find=" + r.Id, r.IsPublished)).ToListAsync());

        hits.AddRange(await db.Faqs.AsNoTracking()
            .Where(f => f.Question.Contains(q) || f.Answer.Contains(q))
            .OrderBy(f => f.SortOrder).Take(take)
            .Select(f => new Hit("FAQ", f.Question, f.Pill, "/faq?find=" + f.Id, f.IsPublished)).ToListAsync());

        hits.AddRange(await db.Experiences.AsNoTracking()
            .Where(e => e.Title.Contains(q) || e.Subtitle.Contains(q))
            .OrderBy(e => e.SortOrder).Take(take)
            .Select(e => new Hit("Experience", e.Title, e.When, "/experience?find=" + e.Id, e.IsPublished)).ToListAsync());

        hits.AddRange(await db.Tools.AsNoTracking()
            .Where(t => t.Name.Contains(q)).OrderBy(t => t.SortOrder).Take(take)
            .Select(t => new Hit("Tools", t.Name, "", "/tools?find=" + t.Id, t.IsPublished)).ToListAsync());

        hits.AddRange(await db.SocialLinks.AsNoTracking()
            .Where(s => s.Name.Contains(q) || s.Url.Contains(q)).OrderBy(s => s.SortOrder).Take(take)
            .Select(s => new Hit("Social links", s.Name, s.Url, "/social?find=" + s.Id, s.IsPublished)).ToListAsync());

        hits.AddRange((await db.WorkTasks.AsNoTracking()
            .Where(t => t.Title.Contains(q) || t.Label.Contains(q) || t.Description.Contains(q))
            .OrderBy(t => t.Status == "done").ThenByDescending(t => t.UpdatedAt).Take(take)
            .Select(t => new { t.Id, t.Title, t.Status, Who = t.Employee != null ? t.Employee.FullName : "Unassigned" }).ToListAsync())
            .Select(t => new Hit("Tasks", t.Title, t.Who + " · " + PortfolioCms.Infrastructure.Tasks.StatusName(t.Status), "/tasks/details/" + t.Id, t.Status != "done")));

        hits.AddRange(await db.Employees.AsNoTracking()
            .Where(e => e.FullName.Contains(q) || e.Code.Contains(q) || e.Designation.Contains(q) || e.Phone.Contains(q) || e.Email.Contains(q))
            .OrderBy(e => e.FullName).Take(take)
            .Select(e => new Hit("Employees", e.FullName, e.Designation, "/employees/profile/" + e.Id, e.Status == "active")).ToListAsync());

        hits.AddRange(await db.Submissions.AsNoTracking()
            .Where(m => m.DeletedAt == null && (m.Name.Contains(q) || m.Email.Contains(q) || (m.Subject ?? "").Contains(q) || m.Message.Contains(q)))
            .OrderByDescending(m => m.CreatedAt).Take(take)
            .Select(m => new Hit("Inbox", m.Name, m.Subject ?? m.Email, "/inbox?id=" + m.Id, true)).ToListAsync());

        return Json(hits);
    }
}
