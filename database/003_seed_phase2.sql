-- Phase 2 Sample Seed Data (Courses, Sample Result, Hardware Service, SEO MetaTags, Sample Enquiry)

BEGIN;

INSERT INTO dbprecious.course (courseid, coursename, coursefullname, price, semester, noofmonths)
VALUES
    (1, 'ADCA', 'Advance Diploma in Computer Applications', 12000, '2 Semesters', 12),
    (2, 'DCA', 'Diploma in Computer Applications', 6500, '1 Semester', 6),
    (3, 'CCC', 'Course on Computer Concepts (NIELIT)', 3500, '3 Months', 3),
    (4, 'Tally Prime', 'Accounting with Tally Prime & GST', 5500, '3 Months', 3)
ON CONFLICT (courseid) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.course', 'courseid'), COALESCE((SELECT MAX(courseid) FROM dbprecious.course), 1));

UPDATE dbprecious.student_form
SET courseid = 1, periodfromto = 'JAN-2026-DEC-2026', form_no = 'FRM-2026-001'
WHERE rollno = 'PC/UP/LKO/2026/001' AND courseid IS NULL;

INSERT INTO dbprecious.result (studentid, rollno, coursename, m1, m2, total, percentage, divisions)
SELECT studentid, rollno, 'ADCA', 82, 1, 412, 82.40, 'First Division (Honours)'
FROM dbprecious.student_form
WHERE rollno = 'PC/UP/LKO/2026/001'
  AND NOT EXISTS (SELECT 1 FROM dbprecious.result WHERE rollno = 'PC/UP/LKO/2026/001');

INSERT INTO dbprecious.hardwareservice (
    id, date, hid, customername, mobileno, productitemname, problem,
    amountcharged, amountreceived, dueamount, productstatus, warrantystatus, deliverydate, remark
)
VALUES
    (1, CURRENT_DATE, 'HW-2026-001', 'Rohan Sharma', '9999900010', 'Dell Latitude 5420 Laptop',
     'SSD Upgrade & OS Recovery', 3500, 2000, 1500, 'Ready for Pickup', 'Out of Warranty', CURRENT_DATE, 'Tested OK')
ON CONFLICT (id) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.hardwareservice', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.hardwareservice), 1));

INSERT INTO dbprecious.metatags (page, title, descriptions, keywords, author, copyright, robots)
SELECT 'default.aspx', 'Precious Computer - Skill & IT Training Institute',
       'Authorized computer education, accounting, hardware, and franchisee network.',
       'ADCA, DCA, CCC, Tally Prime, Computer Institute', 'Precious Computer', 'Precious Computer Pvt. Ltd.', 'index,follow'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.metatags WHERE LOWER(page) = 'default.aspx');

INSERT INTO dbprecious.stuenquire (candidatename, dateenquire, fulladdress, contact, qualification, parentoccupa, course, media, remark)
SELECT 'Priya Singh', TO_CHAR(NOW(), 'YYYY-MM-DD'), 'Gomti Nagar, Lucknow', '9999900020', 'Graduate', 'Business', 'ADCA', 'Website', 'Interested in morning batch'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.stuenquire WHERE contact = '9999900020');

COMMIT;
