# Precious Computer ERP (Modernized)

Complete migration of the legacy `.NET Framework 4.0` ASP.NET WebForms + SQL Server application (`204` `.aspx` pages, `7` `.master` files, `44` tables, `33` stored procedures) into a fast, secure, Linux VPS-ready stack:

- **Backend (`backend/`)**: ASP.NET Core 8 Web API + Dapper + PostgreSQL (`Npgsql`) + JWT Bearer Auth + BCrypt password hashing (`linux-x64` ready)
- **Frontend (`frontend/`)**: React 19 + TypeScript + Vite 6 (lazy route code-splitting) + Tailwind CSS + Axios + TanStack Table (`@tanstack/react-table`)
- **Database (`database/`)**: Full PostgreSQL schema (`001_schema_postgres.sql`), modular demo seeds (`002`–`006`), SQL Server migration guide & sequence sync (`007_post_migration_reset_sequences.sql`)
- **Deployment (`deployment/`)**: Nginx reverse proxy, `systemd` unit, SSL/Certbot instructions, and automated `deploy_vps.sh`

## Implemented Modules (Phases 1–7 Complete)
1. **Auth & Geography (Phase 1)**: Multi-portal JWT login (`Admin`, `Franchisee`, `Student`, `OnlineExam` / CCC), automatic legacy plaintext-to-BCrypt upgrade, rate-limited `/api/auth/login`, State/City/Center CRUD.
2. **Public Portal & Verification (Phase 2)**: Public Course Catalog, Student Registration & Result & Hardware Repair Verification, Course Enquiries & Counselor Follow-ups, Franchisee Partner Applications, SEO MetaTags.
3. **Student Lifecycle & Academics (Phase 3)**: Courses, Papers & Timetable mapping, role-isolated Student Registration (`RollNo`/`FormNo`/`SerialNo` generation), Verification toggle, Printable Student I-Card, Student Self-Service Portal.
4. **Examinations, Results & Certificates (Phase 4)**: MCQ Question Bank, Timed Online Exam Runner with server-side grading, Batch Schedules, Exam Forms & Admit Cards, Result Grading (`S/A/B/C/D/Fail`), Printable Marksheet & Certificate, Certificate Requests.
5. **Fees, Accounting & Wallet (Phase 5)**: Fee Collection with live Due & monthly Rs.50/day fine calculation, Printable Fee Receipts, Installment Plans, Account Heads & Expense Vouchers, Franchisee Ledger & Wallet Recharge/Deduction, environment-configured Razorpay HMAC & PhonePe SHA-256 verification.
6. **Inventory, HR, CRM & Support (Phase 6)**: Stock Book / Receive / Issue with negative-balance guard, Employee Registration & Payroll Gross Pay calculation, Telecalling, Seminars, LWES (`EarnPC` code generation), Hardware Service Tickets, Placements, and Complaints/Job Queries.
7. **Verification & Production Rollout (Phase 7)**: Route-level code splitting, ASP.NET Core integration & RBAC security tests, SQL Server-to-PostgreSQL migration scripts, and Linux VPS Nginx deployment automation.
