-- Phase 1 Initial Seed Data for Local/Staging Verification (Safe Non-Production Data)
-- Password for all seeded sample accounts below is: Precious@123
-- (BCrypt hash generated via BCrypt.Net-Next, work factor 11)

BEGIN;

INSERT INTO dbprecious.state (id, state)
VALUES
    (1, 'Uttar Pradesh'),
    (2, 'Delhi')
ON CONFLICT (id) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.state', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.state), 1));

INSERT INTO dbprecious.city (cid, cityname, id)
VALUES
    (1, 'Lucknow', 1),
    (2, 'Ballia', 1),
    (3, 'New Delhi', 2)
ON CONFLICT (cid) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.city', 'cid'), COALESCE((SELECT MAX(cid) FROM dbprecious.city), 1));

INSERT INTO dbprecious.village (vid, villagename, cid)
VALUES
    (1, 'Alambagh HQ', 1),
    (2, 'Ballia Center-1', 2),
    (3, 'Rohini Sector-25', 3)
ON CONFLICT (vid) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.village', 'vid'), COALESCE((SELECT MAX(vid) FROM dbprecious.village), 1));

-- Sample Admin & Franchisee Accounts (replace / rotate before production!)
INSERT INTO dbprecious.franch (
    franchiseecode, franchisename, institutename, address, mobileno,
    sid, cid, vid, username, password_hash, role, isactive
)
SELECT
    'PC/HQ/001', 'Head Office Admin', 'Precious Computer HQ', 'New Delhi', '9999900001',
    2, 3, 3, 'admin', '$2a$11$Ggagcy90hp8NJbdisWZMMuJCT6RN1EqGH4F/PgNiOF4tMrl2dGaFS', 'Admin', TRUE
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.franch WHERE LOWER(username) = 'admin');

INSERT INTO dbprecious.franch (
    franchiseecode, franchisename, institutename, address, mobileno,
    sid, cid, vid, username, password_hash, role, isactive
)
SELECT
    'PC/UP/LKO-01', 'Demo Franchisee Lucknow', 'Precious Computer Lucknow', 'Alambagh, Lucknow', '9999900002',
    1, 1, 1, 'franchisee_demo', '$2a$11$Ggagcy90hp8NJbdisWZMMuJCT6RN1EqGH4F/PgNiOF4tMrl2dGaFS', 'Franchisee', TRUE
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.franch WHERE LOWER(username) = 'franchisee_demo');

-- Sample Student & Online Exam Candidate
INSERT INTO dbprecious.student_form (
    form_no, candidate_name, father_name, date_of_birth, rollno,
    course_enrolled, id, cid, vid, fid, fcid, fvid, password_hash, isshow, isadmit
)
SELECT
    'FRM-2026-001', 'Aarav Verma', 'Rajesh Verma', '2003-05-14', 'PC/UP/LKO/2026/001',
    'ADCA', 1, 1, 1, 1, 1, 1, '$2a$11$Ggagcy90hp8NJbdisWZMMuJCT6RN1EqGH4F/PgNiOF4tMrl2dGaFS', TRUE, TRUE
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.student_form WHERE rollno = 'PC/UP/LKO/2026/001');

INSERT INTO dbprecious.studentcccpractice (
    studentname, email, mobile, password_hash, isactive
)
SELECT
    'CCC Demo Candidate', 'ccc.demo@example.com', '9999900003',
    '$2a$11$Ggagcy90hp8NJbdisWZMMuJCT6RN1EqGH4F/PgNiOF4tMrl2dGaFS', TRUE
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.studentcccpractice WHERE LOWER(email) = 'ccc.demo@example.com');

COMMIT;
