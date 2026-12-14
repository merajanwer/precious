-- Post-Migration Sequence Sync Script
-- Run this IMMEDIATELY after importing legacy SQL Server rows into PostgreSQL
-- so all IDENTITY primary key sequences advance past the maximum imported IDs.

BEGIN;

SELECT setval(pg_get_serial_sequence('dbprecious.state', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.state), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.city', 'cid'), COALESCE((SELECT MAX(cid) FROM dbprecious.city), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.village', 'vid'), COALESCE((SELECT MAX(vid) FROM dbprecious.village), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.metatags', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.metatags), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.franch', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.franch), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.course', 'courseid'), COALESCE((SELECT MAX(courseid) FROM dbprecious.course), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.paper', 'pid'), COALESCE((SELECT MAX(pid) FROM dbprecious.paper), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.mapcourse', 'mid'), COALESCE((SELECT MAX(mid) FROM dbprecious.mapcourse), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.batchschedule', 'batchid'), COALESCE((SELECT MAX(batchid) FROM dbprecious.batchschedule), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.student_form', 'studentid'), COALESCE((SELECT MAX(studentid) FROM dbprecious.student_form), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.studentcccpractice', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.studentcccpractice), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.examfeemodulewise', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.examfeemodulewise), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.examform', 'examid'), COALESCE((SELECT MAX(examid) FROM dbprecious.examform), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.admitcard', 'eid'), COALESCE((SELECT MAX(eid) FROM dbprecious.admitcard), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.attendexam', 'attid'), COALESCE((SELECT MAX(attid) FROM dbprecious.attendexam), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.onlineexam', 'eid'), COALESCE((SELECT MAX(eid) FROM dbprecious.onlineexam), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.questionpaper', 'questid'), COALESCE((SELECT MAX(questid) FROM dbprecious.questionpaper), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.onlineresult', 'resultid'), COALESCE((SELECT MAX(resultid) FROM dbprecious.onlineresult), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.result', 'resultid'), COALESCE((SELECT MAX(resultid) FROM dbprecious.result), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.certificaterequestform', 'sid'), COALESCE((SELECT MAX(sid) FROM dbprecious.certificaterequestform), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.accounthead', 'account_id'), COALESCE((SELECT MAX(account_id) FROM dbprecious.accounthead), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.debitvoucher', 'voucherno'), COALESCE((SELECT MAX(voucherno) FROM dbprecious.debitvoucher), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.expencevoucher', 'voucherno'), COALESCE((SELECT MAX(voucherno) FROM dbprecious.expencevoucher), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.feefine', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.feefine), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.feereceiptcollection', 'feereceiptid'), COALESCE((SELECT MAX(feereceiptid) FROM dbprecious.feereceiptcollection), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.feespaymentplaned', 'ffpid'), COALESCE((SELECT MAX(ffpid) FROM dbprecious.feespaymentplaned), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.wallet', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.wallet), 1));
SELECT setval(pg_get_serial_sequence('public.deduct_result_amount_for_franchisee', 'id'), COALESCE((SELECT MAX(id) FROM public.deduct_result_amount_for_franchisee), 1));
SELECT setval(pg_get_serial_sequence('public.set_course_amount_for_franchisee', 'id'), COALESCE((SELECT MAX(id) FROM public.set_course_amount_for_franchisee), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.stockbook', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.stockbook), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.stockissue', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.stockissue), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.stockreceive', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.stockreceive), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.employeeregistration', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.employeeregistration), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.employeesalary', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.employeesalary), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.enquiry', 'enquireid'), COALESCE((SELECT MAX(enquireid) FROM dbprecious.enquiry), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.stuenquire', 'sid'), COALESCE((SELECT MAX(sid) FROM dbprecious.stuenquire), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.tellecalling', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.tellecalling), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.seminar', 'seminarid'), COALESCE((SELECT MAX(seminarid) FROM dbprecious.seminar), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.earc', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.earc), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.hardwareservice', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.hardwareservice), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.institutedata', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.institutedata), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.learnwithearn', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.learnwithearn), 1));
SELECT setval(pg_get_serial_sequence('dbprecious.placement', 'id'), COALESCE((SELECT MAX(id) FROM dbprecious.placement), 1));
SELECT setval(pg_get_serial_sequence('public.complain_query_job', 'id'), COALESCE((SELECT MAX(id) FROM public.complain_query_job), 1));

-- Ensure Head Office account is marked Admin (update username filter as needed)
UPDATE dbprecious.franch
SET role = 'Admin'
WHERE LOWER(username) = 'admin';

COMMIT;
