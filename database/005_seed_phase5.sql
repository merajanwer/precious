-- Phase 5 Sample Seed Data (Account Heads, Expense Voucher, Fee Plan & Receipt, Wallet Credit)

BEGIN;

INSERT INTO dbprecious.accounthead (account_id, name, fid)
VALUES
    (1, 'Office Stationery & Printing', 1),
    (2, 'Electricity & Internet', 1)
ON CONFLICT (account_id) DO NOTHING;

SELECT setval(pg_get_serial_sequence('dbprecious.accounthead', 'account_id'), COALESCE((SELECT MAX(account_id) FROM dbprecious.accounthead), 1));

INSERT INTO dbprecious.expencevoucher (date1, paidrs, payby, rsinword, narratin, fid, accountheadid)
SELECT NOW(), 1200, 'Cash', 'One Thousand Two Hundred Only', 'Printer Toner Refill', 1, 1
WHERE NOT EXISTS (SELECT 1 FROM dbprecious.expencevoucher WHERE narratin = 'Printer Toner Refill');

UPDATE dbprecious.student_form
SET total_fee = '12000', down_payment_paid = '3000'
WHERE rollno = 'PC/UP/LKO/2026/001';

INSERT INTO dbprecious.feespaymentplaned (studentid, feeinstallment, feedate)
SELECT studentid, '1500', CURRENT_DATE + 10
FROM dbprecious.student_form
WHERE rollno = 'PC/UP/LKO/2026/001'
  AND NOT EXISTS (SELECT 1 FROM dbprecious.feespaymentplaned p WHERE p.studentid = dbprecious.student_form.studentid);

INSERT INTO dbprecious.feereceiptcollection (
    cash_cheque, date1, feesmonth, installmentno, total, amountrs, saletax, grandtotal, remark, studentid
)
SELECT 'UPI', NOW(), NOW(), 1500, 1500, 1500, 0, 1500, 'First Monthly Installment', studentid
FROM dbprecious.student_form
WHERE rollno = 'PC/UP/LKO/2026/001'
  AND NOT EXISTS (SELECT 1 FROM dbprecious.feereceiptcollection f WHERE f.studentid = dbprecious.student_form.studentid);

INSERT INTO public.deduct_result_amount_for_franchisee (franchiseeid, walletamount, addeddate, isactive, remark)
SELECT id, 5000, NOW(), TRUE, 'Initial Demo Wallet Recharge'
FROM dbprecious.franch
WHERE LOWER(username) = 'franchisee_demo'
  AND NOT EXISTS (
      SELECT 1 FROM public.deduct_result_amount_for_franchisee w
      WHERE w.franchiseeid = dbprecious.franch.id
  );

COMMIT;
