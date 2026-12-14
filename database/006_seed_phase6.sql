-- Phase 6 Sample Seed Data (Stock, HR/Payroll, Telecalling, Seminar, LWES, Placement, Complaints)

BEGIN;

INSERT INTO dbprecious.stockbook (id, bookname, description1, balance, fid, isactive)
VALUES
    (1, 'ADCA Module-1 Kit', 'Fundamentals & MS Office Printed Book', 50, 1, TRUE),
    (2, 'Tally Prime Workbook', 'Practical GST Exercises Book', 35, 1, TRUE)
ON CONFLICT (id) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.stockbook', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.stockbook), 1));

INSERT INTO dbprecious.employeeregistration (
    employeenumber, employeename, fathersname, contactnumber, emailid,
    designation, salarypermonth, jobtype, isactive, vid
)
SELECT 'EMP-001', 'Anurag Tiwari', 'Dinesh Tiwari', '9999900050', 'anurag@example.com',
       'Senior Faculty', '22000', 'Full-Time', TRUE, 1
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.employeeregistration WHERE employeenumber = 'EMP-001');

INSERT INTO dbprecious.tellecalling (candidatename, qualification, courseoffered, contactno, callingdate1, response1, counslerremark)
SELECT 'Karan Verma', '12th Pass', 'ADCA', '9999900060', TO_CHAR(NOW(), 'YYYY-MM-DD'), 'Requested demo class', 'Follow up Friday'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.tellecalling WHERE contactno = '9999900060');

INSERT INTO dbprecious.seminar (seminardate, schoolname, candidatename, contactno, qualification, interestedin, remark)
SELECT TO_CHAR(NOW(), 'YYYY-MM-DD'), 'City Inter College', 'Nidhi Patel', '9999900070', '12th', 'CCC & Tally', 'Attended orientation'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.seminar WHERE contactno = '9999900070');

INSERT INTO dbprecious.learnwithearn (employeeid, nameofcandidate, fathersname, mobilenumber, emailid, state, isdeleted, remarks)
SELECT 'EarnPC001', 'Deepak Yadav', 'Mahesh Yadav', '9999900080', 'deepak@example.com', 'Uttar Pradesh', FALSE, 'Field Coordinator'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.learnwithearn WHERE employeeid = 'EarnPC001');

COMMIT;
