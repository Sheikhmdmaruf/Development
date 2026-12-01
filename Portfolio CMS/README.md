# Portfolio CMS

Admin dashboard for the **Portfolio Website**, built with **ASP.NET Core 8 MVC** (LTS) and **Entity Framework Core 8**,
using **SQL Server** (database `PortfolioCms` on `.\SQLEXPRESS`).

From the dashboard you manage everything on the website:

| Dashboard page | What it changes on the website |
|---|---|
| Work | Projects (cards, Work page, home page) and their case studies: metrics, story steps, gallery |
| Services | Service cards and the service detail pages: metrics, what's included, how it works |
| Blog | Blog posts and the full article text (paragraphs, headings, quotes, lists) |
| Reviews | Client reviews |
| FAQ | Questions and answers |
| Tools | Tools and skills list |
| Media | Upload images and use them anywhere |
| Site settings | Contact email, availability text, reply time, location, Fiverr, Dribbble, GitHub and LinkedIn links |
| Inbox | Outlook-style inbox (folders, message list, reading pane) for website contact-form messages. Tick several messages (checkboxes, Shift+click for a range, or Select all) and delete them together (Delete key works too). Reply, forward and send new email with attachments (JPG, PNG, GIF, Word, Excel, ZIP, RAR, video; up to 30 MB per email, stored privately in App_Data) through your SMTP account (Inbox → Mail settings; password stored encrypted) |
| Calendar | Google-Calendar-style planner (small month calendar on the Dashboard: hover a date for its events, click one for full details): Day / Week / Month / Schedule views, colour-coded calendars, events with subtitle + image, repeating events, drag to create / move / resize, search, keyboard shortcuts (C, T, J/K, D/W/M/A, /) |

### Company (staff management — private, never shown on the website)

| Page | What it does |
|---|---|
| Tasks | Give work to employees: title, description, assignee, priority (low → urgent), due date, label (client / project) and a checklist. **Board** (To do · In progress · Ready for review · Done — drag cards between columns) or **List** with filters (person, priority, label, search). Each task has a page with status buttons, checklist, comments and a history of every change. Overdue tasks are red; tasks with news from the employee get a green outline and a count in the menu |
| Employees | Employee profiles: photo, ID, designation, department, contact, joining date, basic salary + allowance, paid-leave days per year, bank/bKash account, private notes. Active / Former filter and search. The profile page shows salary history, leave balance for the year, this month's lunch meals and all letters |
| Salary | Monthly payroll sheet. **Prepare payroll** adds every active employee (basic + allowance, lunch cost from the lunch sheet). Edit bonus / deductions per row, mark paid (bank, bKash, Nagad, cash, cheque) one by one or all at once, and print a payslip (Print → Save as PDF). Net = basic + allowance + bonus − deduction − lunch |
| Leave | Record leave applications (casual, sick, annual, maternity/paternity, unpaid), approve or reject them with a note. Shows days used vs allowed per year. Pending count shows in the menu |
| Lunch meals | Spreadsheet-style month sheet (employees × days, arrow keys move). Fridays and days on leave are shaded. **Mark everyone for today** in one click. Set the price per meal the employee pays (0 = free lunch) — it is taken from salary |
| Letters | Appreciation, congratulations, promotion, salary increment, warning, show-cause and disciplinary-action letters from ready templates (`{name}`, `{designation}`, `{company}`, `{date}`… fill in automatically). Printable letter with your letterhead, and email it to the employee through Inbox → Mail settings (a copy goes to Sent) |

### Employee platform — `/portal` (e.g. http://localhost:5180/portal)

Employees log in with their **Employee ID or email** and a password. It is a separate login: employees can never open the admin dashboard, and only ever see their own records.

**Give someone access:** Employees → open the profile → *Employee platform* → **Give access**. A temporary password is shown once; give it to the employee. They must choose their own password at first login. **Reset password** makes a new temporary one; **Turn off access** (or setting the employee to *Former*) logs them out at once.

| Employee page | What the employee can do |
|---|---|
| Home | Greeting, leave left this year, last salary, lunch this month, new letters, open tasks; book or skip today's lunch |
| My tasks | Their tasks as a board. Open one to change its status, tick off checklist items and comment / ask questions. Only their own tasks — a task given to someone else disappears at once. New comments or changes from the office show a count in the menu |
| My profile | Upload / remove their photo (JPG, PNG, WebP up to 5 MB); update mobile, email, date of birth, blood group, address, emergency contact. Job, salary and bank / bKash account are read-only (the office changes those) |
| Leave | See the yearly balance, apply for leave (overlapping applications are refused), cancel an application that is still waiting, see the office's decision and note |
| Salary | Every month's salary with bonus and deductions, paid / not paid, and their payslip (Print → Save as PDF) |
| Lunch | Month calendar: book or skip lunch for future days; today until the booking time set on the admin Lunch meals page (default 11:00) |
| Letters | Read letters from the office (you see *Read by employee* on the admin side) and print them |
| Settings | Change password, turn office lunch on / off, light / dark mode, log out on other devices |

The admin side shows **Applied online** on leave applications, **Details last updated by …** on the profile, and **Read** on letters.

You can hide or publish items, and change their order. Changes appear on the website the next time a page loads.

## Run it

**Visual Studio:** double-click `PortfolioCms.sln`, then press **F5** (or **Ctrl+F5**).

**Command line:**

You need the [.NET 8 SDK or newer](https://dotnet.microsoft.com/download) (with the .NET 8 runtime) and SQL Server (Express is fine).

```bash
dotnet run          # opens http://localhost:5180
```

On first start it:
1. creates the `PortfolioCms` database in SQL Server (EF Core migrations), and
2. fills it with the content from the website's `src/data` folder (`Data/seed.json`).

The first time you open the dashboard, it asks you to **create your admin account**.

## Connect the website

In the dashboard go to **Site settings → Connect your website**, then copy the two lines into
`Portfolio Website/.env.local` and restart the website (`npm run dev`):

```
VITE_ADMIN_API_URL=http://localhost:5180
VITE_SITE_KEY=pk_live_...
```

If the dashboard is not running, the website still works and shows its built-in content.

## API (used by the website)

| Method | URL | |
|---|---|---|
| GET | `/api/v1/content?key=<site key>` | All published content as JSON |
| POST | `/api/v1/submissions` (header `X-Site-Key`) | Contact form message → Inbox |

Only the websites listed in `appsettings.json` → `Cms:AllowedOrigins` can call the API from a browser.
When you put the website online, add its address there (for example `https://maruf.design`).

## Database

Open **SQL Server Management Studio**, connect to `.\SQLEXPRESS` (Windows Authentication) and open
the `PortfolioCms` database. Main tables: `Projects`, `ProjectMetrics`, `ProjectSteps`, `ProjectImages`,
`Services`, `ServiceMetrics`, `ServiceIncluded`, `ServiceSteps`, `Posts`, `PostBlocks`, `Reviews`, `Faqs`,
`Tools`, `SiteSettings`, `Submissions`, `AdminUsers`, `CalendarLists`, `CalendarEvents`.

The connection string is in `appsettings.json` → `ConnectionStrings:Cms`.

After changing a model in `Models/Entities.cs`:

```bash
dotnet ef migrations add <Name> -o Data/Migrations
dotnet ef database update
```

## Project structure

```
Controllers/   ApiController (website API), content CRUD, account, inbox, media, settings, CalendarController, HrControllers (employees, salary, leave, lunch, letters)
Data/          CmsDbContext, Seeder, migrations, seed.json
Models/        Entity classes (database tables)
Infrastructure/ form helpers for the edit pages
Views/         Razor pages of the dashboard
wwwroot/       CSS, JS, uploaded images (wwwroot/uploads)
```
