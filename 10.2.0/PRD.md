## Course Feedback Management System – PRD

### 1. Objective
Deliver a multitenant Course Feedback Management module on top of the ASP.NET Zero 10.2.0 (ASP.NET Core + Angular) template. The solution must support CRUD for Courses and Feedback, tenant-aware limits, role-based permissions, file uploads, dashboards, and a Hangfire background job.

### 2. Stakeholders & Personas
- **System Admin (Host/Tenant)** – manages tenants, assigns permissions, monitors feedback trends.
- **Instructor / Course Owner** – views course-specific feedback and ratings.
- **Student** – submits feedback with rating and optional proof file.
- **Background Job Monitor** – receives logs/alerts when active courses lack recent feedback.

### 3. Functional Scope
1. **Course Management**
   - Create/update/delete/list courses with `CourseName`, `InstructorName`, `IsActive`.
   - Toggle activity status without losing historical feedback.
   - Tenant-specific ownership; host can manage all tenants.
2. **Feedback Management**
   - Submit feedback tied to a course: `StudentName`, `Comment`, `Rating (1–5)`, `CreatedDate (auto)`, optional upload (`.pdf/.jpg/.png`).
   - Enforce tenant setting `App.Feedback.MaxFeedbackPerCourse`; block creation when limit reached with a descriptive error.
   - Support listing, editing, and deleting feedback with search, filters, pagination, and sorting.
   - Display uploaded file link; store in blob, wwwroot, or database path.
3. **Permissions & Roles**
   - Define `Pages.Courses` and `Pages.Feedbacks`.
   - Expose them in Role Management UI for assignment.
   - Guard backend services and Angular routes/components.
4. **Tenant Setting**
   - Setting name: `App.Feedback.MaxFeedbackPerCourse`.
   - Default value: 100 (host level), overridable per tenant through Settings UI.
   - Application service helper to read setting before feedback creation.
5. **Background Job**
   - Hangfire recurring job (daily) iterates active courses.
   - Detect courses missing feedback in last 10 days; log: `No feedback received for Course [CourseName] in last 10 days`.
   - Optional: send notification email to tenant admin using ABP notification/email infrastructure.
6. **Dashboard Enhancements**
   - Dashboard card showing Top 5 courses by average rating (course name, avg rating, feedback count).
   - Total feedback count card/metric.
7. **Angular UI**
   - PrimeNG tables with pagination, sorting, global search, column filters.
   - PrimeNG dynamic dialogs or modal components for create/update forms (Course + Feedback).
   - Feedback form includes rating selector, textarea, file upload control with validation.
   - Display file download links in tables when a proof was uploaded.

### 4. Non-Functional Requirements
- **Security**: Respect ABP authorization, validate uploads (size/type), sanitize input.
- **Multitenancy**: All entities implement `IMustHaveTenant`. Follow ABP conventions for tenant filters.
- **Performance**: Use paged queries, server-side filtering/sorting, AutoMapper DTO projections.
- **Logging**: Log validation failures and background job status. Use ABP logging abstractions.
- **Maintainability**: Follow ABP layering (Core, Application, EF Core, Angular). Add unit tests for domain/services when feasible.

### 5. Data Model
#### Course
| Field | Type | Notes |
| --- | --- | --- |
| Id | int | Primary Key |
| TenantId | int? | Required for multitenancy |
| CourseName | string (128) | Required, unique per tenant |
| InstructorName | string (128) | Required |
| IsActive | bool | Defaults to true |
| CreationTime, CreatorUserId, etc. | Audited entity fields |

#### Feedback
| Field | Type | Notes |
| --- | --- | --- |
| Id | int | Primary Key |
| TenantId | int? | Required |
| CourseId | int | FK to Course, cascade delete optional |
| StudentName | string (128) | Required |
| Comment | string (1024) | Required |
| Rating | int | 1–5 validation |
| ProofFileName | string | Original name |
| ProofFilePath | string | Storage path/URL |
| CreatedDate | DateTime | Auto-filled |
| CreationTime, CreatorUserId | Audited |

### 6. API & Application Services
- **CourseAppService**
  - `GetAll`, `Get`, `Create`, `Update`, `Delete`.
  - DTOs inherit from `EntityDto<int>` & `PagedResultRequestDto`.
  - Validation attributes & business rules (unique name, required fields).
- **FeedbackAppService**
  - `GetAll` (with filtering by course, rating range, date range).
  - `Create` – checks tenant limit setting and file type; stores file, records metadata.
  - `Update`, `Delete`.
  - `GetTopCoursesWidget` for dashboard metrics.
- **SettingsAppService**
  - Extend to expose `App.Feedback.MaxFeedbackPerCourse`.

### 7. Frontend (Angular) Components
- `courses` module with list + modal components; uses `abp-table-primeng` helpers when possible.
- `feedbacks` module with list + modal; handles file upload using ABP service proxies.
- Shared services for file download URLs.
- Dashboard widget component fetching new API.
- Route guards tied to permissions.

### 8. Background Job Design
- Register Hangfire recurring job in Web.Host module start-up.
- Job class injects `ICourseRepository`, `IFeedbackRepository`, `ILogger`, optional `INotificationPublisher`.
- Query: active courses with `CreationTime` filter comparing last feedback timestamp.

### 9. Acceptance Criteria
- CRUD flows fully functional via UI with validation feedback.
- File uploads succeed for allowed types and appear as clickable links.
- Permissions restrict components/services correctly.
- Tenant setting enforcement tested (exceed limit -> blocked).
- Background job logs expected message for inactive courses in logs/Hangfire dashboard.
- README documents setup, credentials, and AI tools usage.
- PRD and AI chat evidence included.

### 10. Open Questions / Assumptions
- Assume file storage uses local `wwwroot/uploads` for simplicity.
- Default max feedback per course = 100 unless specified.
- Email notifications optional; logging mandatory.
- PrimeNG already included; add packages if missing.

---
This PRD was generated with the assistance of an AI tool (Cursor ChatGPT) and will guide implementation of the Course Feedback Management module.


