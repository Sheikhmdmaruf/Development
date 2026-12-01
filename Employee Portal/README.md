# Employee Portal

The website where **employees** log in to see their tasks, salary, leave, lunch and letters, and keep their own details up to date.
Built with **ASP.NET Core 8 MVC** + **Entity Framework Core 8**.

It is a separate app from the [Portfolio CMS](../Portfolio%20CMS/) (the admin dashboard), but uses the **same SQL Server database**:
what an employee does here shows up in the CMS straight away, and the other way round.

| | Address | Who uses it |
|---|---|---|
| Portfolio CMS | http://localhost:5180 | You (admin) |
| **Employee Portal** | **http://localhost:5181** | Employees |

## Run it

Start the **CMS first** (it creates and updates the database tables), then the portal:

```
cd "Employee Portal"
dotnet run          # opens http://localhost:5181
```

**Visual Studio:** open `EmployeePortal.csproj` and press **F5**.

## Give an employee access

In the CMS: **Employees → open the profile → Employee platform → Give access**. A temporary password is shown once — give it to the
employee together with this portal's address. They log in with their **Employee ID or email** and must choose their own password first.
**Reset password** makes a new temporary one; **Turn off access** (or setting the employee to *Former*) logs them out of the portal at once.

## What employees can do

| Page | What the employee can do |
|---|---|
| Home `/` | Greeting, leave left this year, last salary, lunch this month, new letters, open tasks; book or skip today's lunch |
| My tasks `/tasks` | Their tasks as a board. Open one to change its status, tick off checklist items, **upload, view and download files** (click a file to see it in the page — photos, PDF, Word, Excel, PowerPoint; up to 25 MB each; they can remove only files they uploaded) and comment / ask questions. Only their own tasks — a task given to someone else disappears at once. New comments or changes from the office show a count in the menu |
| My profile `/profile` | Add, change or remove their photo — any photo from a phone or computer: it is previewed at once, cropped to a square and shrunk to 640 × 640 in the browser before upload (about 100–200 KB); update mobile, email, date of birth, blood group, address, emergency contact. Job, salary and bank / bKash account are read-only (the office changes those) |
| Leave `/leave` | See the yearly balance, apply for leave (overlapping applications are refused), cancel an application that is still waiting, see the office's decision and note |
| Salary `/salary` | Every month's salary with bonus and deductions, paid / not paid, and their payslip (Print → Save as PDF) |
| Lunch `/lunch` | Month calendar: book or skip lunch for future days; today until the booking time set on the CMS Lunch meals page (default 11:00) |
| Letters `/letters` | Read letters from the office (the CMS shows *Read by employee*) and print them |
| Settings `/settings` | Change password, turn office lunch on / off, light / dark mode, log out on other devices |

## Security

- Its own login cookie, separate from the CMS: an employee login never opens the CMS, and the CMS login never opens the portal.
- Employees only ever see their **own** tasks, payslips, letters and leave (anything else answers *Not found*).
- Every page checks that the employee is still active with access on and that their password wasn't reset — otherwise they are logged out.
- Passwords are hashed (ASP.NET Core Identity's password hasher). Login is rate-limited (10 tries per 5 minutes per IP).
- Photo uploads check the real file type (JPG / PNG / WebP), not just the file name. The browser shrinks photos first (`wwwroot/js/photo.js`); without JavaScript the server still accepts originals up to 15 MB.

## How it shares code and files with the CMS

- **Code:** `EmployeePortal.csproj` *links* (doesn't copy) the database model and company rules from the CMS folder —
  `Models/Entities.cs`, `Data/CmsDbContext.cs`, `Infrastructure/Hr.cs`, `Tasks.cs`, `TaskFiles.cs`, `FilePreview.cs`, `EmployeeAccounts.cs`, `Palettes.cs`, `FormTagHelpers.cs`.
- **Task files:** saved privately in the CMS's `App_Data/task-files` folder (setting `Portal:CmsDataRoot`, default `../Portfolio CMS/App_Data`), so a file uploaded in either app downloads from both. It is never a public folder.
  There is one copy of each, so both apps always agree. Database changes (migrations) are made only in the CMS.
- **Files:** styles (`css/admin.css`, `hr.css`, `tasks.css`) and uploaded photos are served from the CMS's `wwwroot`
  (setting `Portal:CmsWebRoot` in `appsettings.json`, default `../Portfolio CMS/wwwroot`). A photo uploaded here is saved in
  `Portfolio CMS/wwwroot/uploads/staff/`, so it shows in both apps.
- **Database:** connection string `ConnectionStrings:Cms` — the same as the CMS.

## Folders

```
Controllers/     PortalController (every page)
Infrastructure/  PortalSite (login cookie, shared files, photo upload)
Views/Portal/    the pages · Views/Shared/ avatar, task card, task page, letter
wwwroot/css/     portal.css (everything else comes from the CMS)
```
