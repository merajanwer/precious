# Precious Computer ERP (Modernized)

Migration of the legacy `.NET Framework 4.0` ASP.NET WebForms + SQL Server application into:
- **Backend (`backend/`)**: ASP.NET Core 8 Web API + Dapper + PostgreSQL (`Npgsql`) + JWT Bearer Authentication + BCrypt password hashing (`linux-x64` ready)
- **Frontend (`frontend/`)**: React + Vite + TypeScript + Tailwind CSS + Axios + TanStack Table (`@tanstack/react-table`)
- **Database (`database/`)**: PostgreSQL schema (`001_schema_postgres.sql`) covering all 44 legacy tables + auth-hardening columns
- **Deployment (`deployment/`)**: Nginx reverse proxy & systemd service configuration for Linux VPS

## Phase 1 Implemented Scope
- Multi-portal JWT login (`Admin`, `Franchisee`, `Student`, `OnlineExam` / CCC Practice) with seamless legacy plaintext password auto-upgrade to BCrypt on first login
- Protected `/api/auth/me` and `/api/auth/change-password` endpoints + rate-limited `/api/auth/login`
- Geography Master API (`/api/geo/states`, `/api/geo/cities`, `/api/geo/villages`) powered by Dapper + PostgreSQL
- Responsive React + Tailwind dashboard with reusable TanStack `DataTable` replacing legacy `GridView` controls
