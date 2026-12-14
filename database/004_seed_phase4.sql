-- Phase 4 Sample Seed Data (Papers, Course-Paper Mapping, Question Bank, Batch Schedule, Exam Fee Config)

BEGIN;

INSERT INTO dbprecious.paper (pid, papername, time, noofquestion, orders, examdate, examtime)
VALUES
    (1, 'Computer Fundamentals & MS Office', 30, 5, 1, CURRENT_DATE + 7, '10:00 AM'),
    (2, 'Internet, Tally & Web Designing', 30, 5, 2, CURRENT_DATE + 9, '10:00 AM')
ON CONFLICT (pid) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.paper', 'pid'), COALESCE((SELECT MAX(pid) FROM dbprecious.paper), 1));

INSERT INTO dbprecious.mapcourse (courseid, pid)
SELECT 1, 1 WHERE NOT EXISTS (SELECT 1 FROM dbprecious.mapcourse WHERE courseid = 1 AND pid = 1);
INSERT INTO dbprecious.mapcourse (courseid, pid)
SELECT 1, 2 WHERE NOT EXISTS (SELECT 1 FROM dbprecious.mapcourse WHERE courseid = 1 AND pid = 2);

INSERT INTO dbprecious.batchschedule (batchid, batch, examcentrecode, examcenteraddress, reportingtime, examduratiom, examstartdate, enddate, isactive)
VALUES
    (1, 'JAN-2026-SEM1', 'LKO-C01', 'Precious Exam Center, Alambagh, Lucknow', '09:30 AM', '2 Hours', CURRENT_DATE, CURRENT_DATE + 30, TRUE)
ON CONFLICT (batchid) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.batchschedule', 'batchid'), COALESCE((SELECT MAX(batchid) FROM dbprecious.batchschedule), 1));

INSERT INTO dbprecious.examfeemodulewise (id, modulewisefee, practicalmodulefee, examformprocessingfees, latefeesfine, isdeleted)
VALUES
    (1, 350, 200, 100, 50, FALSE)
ON CONFLICT (id) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.examfeemodulewise', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.examfeemodulewise), 1));

INSERT INTO dbprecious.questionpaper (question, op1, op2, op3, op4, rightans, is_deleted, courseid, pid, paperoption)
SELECT 'Which shortcut key is used to save a document in MS Word?', 'Ctrl + S', 'Ctrl + P', 'Ctrl + C', 'Ctrl + V', 'Ctrl + S', FALSE, 1, 1, '4'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.questionpaper WHERE pid = 1 AND question LIKE '%save a document%');

INSERT INTO dbprecious.questionpaper (question, op1, op2, op3, op4, rightans, is_deleted, courseid, pid, paperoption)
SELECT 'What does CPU stand for?', 'Central Processing Unit', 'Central Program Utility', 'Control Processing Unit', 'Core Process Unit', 'Central Processing Unit', FALSE, 1, 1, '4'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.questionpaper WHERE pid = 1 AND question LIKE '%CPU stand for%');

INSERT INTO dbprecious.questionpaper (question, op1, op2, op3, op4, rightans, is_deleted, courseid, pid, paperoption)
SELECT 'RAM is a volatile memory.', 'True', 'False', NULL, NULL, 'True', FALSE, 1, 1, '2'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.questionpaper WHERE pid = 1 AND question LIKE '%volatile memory%');

INSERT INTO dbprecious.questionpaper (question, op1, op2, op3, op4, rightans, is_deleted, courseid, pid, paperoption)
SELECT 'Which protocol is used for secure web browsing?', 'HTTPS', 'FTP', 'Telnet', 'POP3', 'HTTPS', FALSE, 1, 2, '4'
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.questionpaper WHERE pid = 2 AND question LIKE '%secure web browsing%');

COMMIT;
