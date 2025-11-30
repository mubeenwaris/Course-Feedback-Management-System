# Course Feedback Management System

Full-stack ABP (ASP.NET Core + Angular) module that enables multi-tenant course and feedback management with file uploads, tenant-level settings, Hangfire background jobs, and role-based permissions.

## Capabilities

- **Course CRUD** with instructor information, active flag, unique-per-tenant validation, and permission `Pages.Courses`.
- **Feedback CRUD** with ratings, comments, proof file upload (PDF/JPG/PNG), pagination/filtering, and permission `Pages.Feedbacks`.
- **File uploads** stored under `wwwroot/uploads/feedback` with download links inside the feedback table.
- **Tenant setting** `App.Feedback.MaxFeedbackPerCourse` exposed through the Settings dialog; enforced server-side.
- **Hangfire recurring job** logs courses that haven’t received feedback in the last 10 days (and can be extended to send notifications).
- **Angular UI** built with PrimeNG tables, dynamic dialogs, filtering, and dashboard widgets that show:
  - Total feedback count
  - Top 5 courses by average rating
- **Documentation**: `PRD.md` (project requirements) captures the scope that was implemented.

## Tech stack

- ASP.NET Core 9 / ABP 10.2.0
- Entity Framework Core + SQL Server
- Hangfire for background jobs
- Angular 19 + PrimeNG + AdminLTE styling

## Prerequisites

| Tool | Version |
| --- | --- |
| [.NET SDK](https://dotnet.microsoft.com/download) | 9.0.100 (installed via `dotnet-install.sh` in this workspace) |
| Node.js | 20.x |
| NPM | 10.x |
| SQL Server | 2019+ (local or remote) |

Add `~/.dotnet` and `~/.dotnet/tools` to your `PATH` (already done in this environment when running commands with `DOTNET_ROOT=/home/been/.dotnet`).

## Getting started

1. **Database**
   ```bash
   cd /home/been/Documents/Course-Feedback-Management-System/10.2.0
   export DOTNET_ROOT=/home/been/.dotnet
   export PATH=$DOTNET_ROOT:$PATH:/home/been/.dotnet/tools
   dotnet ef database update --project src/Coursefeedback.EntityFrameworkCore/Coursefeedback.EntityFrameworkCore.csproj --startup-project src/Coursefeedback.Web.Host/Coursefeedback.Web.Host.csproj
   ```
   Update the connection string inside `src/Coursefeedback.Web.Host/appsettings.json` before running the migration if needed.

2. **Run backend API**
   ```bash
   dotnet run --project src/Coursefeedback.Web.Host/Coursefeedback.Web.Host.csproj
   ```
   The API listens on `https://localhost:44311` by default.

3. **Run Angular UI**
   ```bash
   cd src/Coursefeedback.Web.Host
   npm install --legacy-peer-deps
   npm start   # launches https://localhost:4200 linked to the API above
   ```

## Default credentials

- Tenant: `Default`
- Username: `admin`
- Password: `123qwe`

## Notes & tips

- **File uploads**: stored under `src/Coursefeedback.Web.Host/wwwroot/uploads/feedback`. Clean up as needed.
- **Hangfire dashboard**: reachable at `/hangfire` after you sign in as an admin user.
- **NSwag**: regenerate service proxies with `npx nswag run nswag/service.config.nswag` while the backend is running.
- **PRD**: see `PRD.md` for the detailed requirements that guided this implementation.
- **AI tooling disclosure**: Cursor/ChatGPT were used to draft the PRD, scaffold DTOs/services/components, and troubleshoot build issues as requested.

## License

[MIT](LICENSE)
