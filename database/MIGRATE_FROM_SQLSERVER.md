# SQL Server to PostgreSQL Production Data Migration Guide

## Overview
All 44 tables from legacy SQL Server (`DB_A6CB18_Precious` / `SQLQuery1.sql`) have matching PostgreSQL schemas and tables in `database/001_schema_postgres.sql`.

## Step 1: Initialize Target Schema on PostgreSQL
```bash
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/001_schema_postgres.sql
```

## Step 2: Migrate Data via `pgloader` (Recommended)
Install `pgloader` on Ubuntu (`sudo apt install -y pgloader`) and create `precious.load`:
```lisp
LOAD DATABASE
     FROM mssql://SQLSERVER_USER:SQLSERVER_PASSWORD@SQLSERVER_HOST:1433/DB_A6CB18_Precious
     INTO postgresql://precious_app:PG_PASSWORD@127.0.0.1:5432/precious_db

WITH data only, create no tables, create no indexes, reset no sequences,
     downcase identifiers

EXCLUDING TABLE NAMES MATCHING 'sysdiagrams'

SET work_mem to '32MB', maintenance_work_mem to '128MB';
```
*(For `dbo.DeductResultAmountforFranchisee`, `dbo.SetCourseAmountforFranchisee`, and `dbo.ComplainQueryJOB`, map them to `public.deduct_result_amount_for_franchisee`, `public.set_course_amount_for_franchisee`, and `public.complain_query_job`, or export those 3 tables via CSV / `\copy`.)*

## Step 3: Reset All Identity Sequences & Assign Admin Role
```bash
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/007_post_migration_reset_sequences.sql
```

## Step 4: Legacy Password Auto-Upgrade
- Legacy `franch.password`, `student_form.delevery`, and `studentcccpractice.password` values do **not** need manual pre-hashing.
- On each user's first successful login in ASP.NET Core 8 (`AuthService.cs`), their password is automatically BCrypt-hashed into `password_hash` and the legacy plaintext column is cleared.
- Immediately change the legacy `admin` password via `POST /api/auth/change-password` after first production sign-in.
