# Module-by-Module Migration Plan: Precious Computer (WebForms -> .NET 8 + PostgreSQL + React)

Source Analyzed: `C:\Users\ADMIN\Desktop\precious` (`204` `.aspx` pages, `7` `.master` pages, `44` SQL Server tables, `33` stored procedures)

## Phase Status

- **Phase 1 (Completed)**: Repo scaffold, PostgreSQL schema (`database/001_schema_postgres.sql`), ASP.NET Core 8 Web API + Dapper + JWT Auth + BCrypt auto-upgrade (`AuthController`, `GeoController`, `HealthController`), React + Vite + TypeScript + Tailwind + Axios + TanStack `DataTable`, Linux VPS Nginx + systemd deployment templates, and unit tests.
- **Phase 2 (Completed)**: Public Portal (`/`, `/verify`, `/apply`), Course Catalog (`/api/public/courses`), Enquiries & Follow-ups (`stuenquire`, `/api/enquiries`), Partner Applications (`/api/public/franchisee-applications`), Public Student Status/Result/Hardware Verification (`/api/public/verify-student`, `/api/public/results`, `/api/public/hardware-status/{id}`), and `MetaTags` SEO API (`/api/metatags`).
- **Phase 3 (Completed)**: Student Lifecycle, Courses & Academics (`CoursesController`, `StudentsController`, `/courses-admin`, `/students`, `/my-profile`, role-isolated student CRUD, RollNo/SerialNo/FormNo generation, Course-to-Paper timetable mapping, printable I-Card & Student Bio-Data).
- **Phase 4 (Completed)**: Examinations, Question Bank (`QuestionBankController`), Timed Online Exam Runner with server-side grading (`OnlineExamController`, `/online-exam`), Batch Schedules, Exam Forms & Admit Cards (`ExamsController`, `/exams-admin`), Result Grading (`S/A/B/C/D/Fail`), Publish toggle, Printable Marksheet & Certificate, and Certificate Requests (`ResultsController`, `/results-admin`).
- **Phase 5 (Completed)**: Fees, Accounting Vouchers & Franchisee Wallet (`FeesController`, `AccountsController`, `FranchiseesController`, `WalletController`, `/fees-admin`, `/wallet-admin`, student fee due & monthly Rs.50/day fine calculation, printable fee receipts, wallet balance ledger, and HMAC/checksum-verified Razorpay & PhonePe callbacks via environment secrets).
- **Phase 6 (Completed)**: Stock/Inventory (`StockController`, `/stock-admin`), HR/Payroll (`EmployeesController`, `/hr-admin`), Telecalling, Seminars & LWES (`OperationsCrmController`, `/crm-admin`), Hardware Service, Placements & Grievances (`ServicesAndSupportController`, `/support-admin`), and cleanup of dead legacy scripts (`php`, `.vb`, `smtptester`).
- **Phase 7**: End-to-end verification, SQL Server-to-PostgreSQL data migration script, and production Linux VPS rollout behind Nginx.
