import type { ColumnDef } from '@tanstack/react-table';
import { Calendar, IndianRupee, Plus, Printer, Receipt, X } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type {
  AccountHeadItem,
  ExpenseVoucherItem,
  FeePaymentPlanItem,
  FeeReceiptItem,
  StudentFeeSummary,
  StudentSummary,
} from '../types/api';

type Tab = 'receipts' | 'plans' | 'vouchers';

export const FeesAndVouchersPage: React.FC = () => {
  const [tab, setTab] = useState<Tab>('receipts');
  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [selectedStudentId, setSelectedStudentId] = useState<number>(0);
  const [summary, setSummary] = useState<StudentFeeSummary | null>(null);
  const [receipts, setReceipts] = useState<FeeReceiptItem[]>([]);
  const [plans, setPlans] = useState<FeePaymentPlanItem[]>([]);
  const [heads, setHeads] = useState<AccountHeadItem[]>([]);
  const [vouchers, setVouchers] = useState<ExpenseVoucherItem[]>([]);
  const [printReceipt, setPrintReceipt] = useState<FeeReceiptItem | null>(null);
  const [msg, setMsg] = useState<string | null>(null);

  // Fee Receipt form
  const [cashCheque, setCashCheque] = useState('Cash');
  const [installmentAmount, setInstallmentAmount] = useState('1500');
  const [lateFee, setLateFee] = useState('0');
  const [remark, setRemark] = useState('');

  // Fee Plan form
  const [planAmount, setPlanAmount] = useState('1500');
  const [planDate, setPlanDate] = useState(new Date().toISOString().slice(0, 10));

  // Voucher & Head form
  const [headName, setHeadName] = useState('');
  const [selectedHeadId, setSelectedHeadId] = useState<number>(0);
  const [paidRs, setPaidRs] = useState('');
  const [payBy, setPayBy] = useState('Cash');
  const [rsInword, setRsInword] = useState('');
  const [narration, setNarration] = useState('');

  const loadAll = useCallback(async () => {
    const [sRes, rRes, pRes, hRes, vRes] = await Promise.all([
      http.get<StudentSummary[]>('/students'),
      http.get<FeeReceiptItem[]>('/fees/receipts'),
      http.get<FeePaymentPlanItem[]>('/fees/plans'),
      http.get<AccountHeadItem[]>('/accounts/heads'),
      http.get<ExpenseVoucherItem[]>('/accounts/vouchers'),
    ]);
    setStudents(sRes.data);
    setReceipts(rRes.data);
    setPlans(pRes.data);
    setHeads(hRes.data);
    setVouchers(vRes.data);
    if (sRes.data.length > 0 && selectedStudentId === 0) setSelectedStudentId(sRes.data[0].studentId);
    if (hRes.data.length > 0 && selectedHeadId === 0) setSelectedHeadId(hRes.data[0].accountId);
  }, [selectedHeadId, selectedStudentId]);

  useEffect(() => {
    loadAll().catch(() => {});
  }, [loadAll]);

  useEffect(() => {
    if (!selectedStudentId) return;
    http
      .get<StudentFeeSummary>(`/fees/student/${selectedStudentId}/summary`)
      .then((r) => setSummary(r.data))
      .catch(() => setSummary(null));
  }, [selectedStudentId, receipts.length]);

  const submitReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudentId) return;
    await http.post('/fees/receipts', {
      studentId: selectedStudentId,
      cashCheque,
      installmentNo: Number(installmentAmount) || 0,
      lateFee: Number(lateFee) || 0,
      saleTax: 0,
      remark,
    });
    setRemark('');
    setMsg('Fee receipt collected successfully.');
    await loadAll();
  };

  const submitPlan = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudentId) return;
    await http.post('/fees/plans', {
      studentId: selectedStudentId,
      feeInstallment: planAmount,
      feeDate: new Date(planDate).toISOString(),
    });
    setMsg('Fee installment plan saved.');
    await loadAll();
  };

  const submitHead = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/accounts/heads', { name: headName });
    setHeadName('');
    setMsg('Account head added.');
    await loadAll();
  };

  const submitVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedHeadId) return;
    await http.post('/accounts/vouchers', {
      accountHeadId: selectedHeadId,
      paidRs: Number(paidRs),
      payBy,
      rsInword,
      narration,
    });
    setPaidRs('');
    setRsInword('');
    setNarration('');
    setMsg('Expense voucher saved.');
    await loadAll();
  };

  const receiptCols = useMemo<ColumnDef<FeeReceiptItem, unknown>[]>(
    () => [
      { accessorKey: 'feeReceiptId', header: 'Receipt #' },
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'cashCheque', header: 'Mode' },
      { accessorKey: 'total', header: 'Total (Rs.)' },
      { accessorKey: 'remark', header: 'Remark' },
      {
        id: 'print',
        header: 'Print',
        cell: ({ row }) => (
          <button
            type="button"
            onClick={() => setPrintReceipt(row.original)}
            className="inline-flex items-center gap-1 text-xs font-medium text-blue-600"
          >
            <Printer className="h-3.5 w-3.5" /> Receipt
          </button>
        ),
      },
    ],
    [],
  );

  const planCols = useMemo<ColumnDef<FeePaymentPlanItem, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'feeInstallment', header: 'Installment (Rs.)' },
      {
        accessorKey: 'feeDate',
        header: 'Due Date',
        cell: ({ getValue }) => getValue<string | null>()?.slice(0, 10) ?? '—',
      },
    ],
    [],
  );

  const voucherCols = useMemo<ColumnDef<ExpenseVoucherItem, unknown>[]>(
    () => [
      { accessorKey: 'voucherNo', header: 'Voucher #' },
      { accessorKey: 'accountHeadName', header: 'Account Head' },
      { accessorKey: 'paidRs', header: 'Paid (Rs.)' },
      { accessorKey: 'payBy', header: 'Mode' },
      { accessorKey: 'narration', header: 'Narration' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Fee Collection, Payment Plans & Expense Vouchers</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/FeeReciptcollection.aspx, FeesPaymentPlan.aspx, AccountHead.aspx, and ExpensesVoucher.aspx.</p>
      </div>

      <div className="grid max-w-xl grid-cols-3 gap-2 rounded-xl bg-slate-200/70 p-1">
        <button type="button" onClick={() => setTab('receipts')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'receipts' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <IndianRupee className="h-3.5 w-3.5" /> Fee Receipts
        </button>
        <button type="button" onClick={() => setTab('plans')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'plans' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <Calendar className="h-3.5 w-3.5" /> Payment Plans
        </button>
        <button type="button" onClick={() => setTab('vouchers')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'vouchers' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <Receipt className="h-3.5 w-3.5" /> Vouchers & Heads
        </button>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      {tab === 'receipts' && (
        <div className="space-y-6">
          <div className="grid gap-4 lg:grid-cols-2">
            <form onSubmit={submitReceipt} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
              <h2 className="text-sm font-bold text-slate-900">Collect Student Fee</h2>
              <select value={selectedStudentId} onChange={(e) => setSelectedStudentId(Number(e.target.value))} className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm">
                {students.map((s) => (
                  <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>
                ))}
              </select>
              <div className="grid gap-2 sm:grid-cols-3">
                <select value={cashCheque} onChange={(e) => setCashCheque(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
                  <option value="Cash">Cash</option>
                  <option value="UPI">UPI</option>
                  <option value="Cheque">Cheque</option>
                  <option value="Online">Online</option>
                </select>
                <input type="number" required placeholder="Installment Rs." value={installmentAmount} onChange={(e) => setInstallmentAmount(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
                <input type="number" placeholder="Late Fine Rs." value={lateFee} onChange={(e) => setLateFee(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              </div>
              <input placeholder="Remark" value={remark} onChange={(e) => setRemark(e.target.value)} className="w-full rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Save Fee Receipt
              </button>
            </form>

            {summary && (
              <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                <h2 className="text-sm font-bold text-slate-900">Student Fee Ledger Summary ({summary.rollNo})</h2>
                <div className="mt-3 grid grid-cols-2 gap-3 text-xs">
                  <div className="rounded-lg bg-slate-50 p-3">Total Course Fee: <strong>Rs. {summary.totalCourseFee}</strong></div>
                  <div className="rounded-lg bg-slate-50 p-3">Down Payment: <strong>Rs. {summary.downPaymentPaid}</strong></div>
                  <div className="rounded-lg bg-emerald-50 p-3 text-emerald-900">Receipts Paid: <strong>Rs. {summary.totalReceiptsPaid}</strong></div>
                  <div className="rounded-lg bg-amber-50 p-3 text-amber-900">Balance Due: <strong>Rs. {summary.dueAmount}</strong></div>
                </div>
                <div className="mt-3 text-xs text-slate-600">
                  Estimated Current-Month Late Fine: <strong>Rs. {summary.estimatedCurrentMonthFine}</strong>
                </div>
              </div>
            )}
          </div>

          <DataTable data={receipts} columns={receiptCols} searchPlaceholder="Search roll no, candidate, receipt..." />
        </div>
      )}

      {tab === 'plans' && (
        <div className="space-y-6">
          <form onSubmit={submitPlan} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-4">
            <select value={selectedStudentId} onChange={(e) => setSelectedStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm sm:col-span-2">
              {students.map((s) => (
                <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>
              ))}
            </select>
            <input required placeholder="Installment Rs." value={planAmount} onChange={(e) => setPlanAmount(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            <input type="date" required value={planDate} onChange={(e) => setPlanDate(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Add Installment Plan
              </button>
            </div>
          </form>

          <DataTable data={plans} columns={planCols} searchPlaceholder="Search student or roll no..." />
        </div>
      )}

      {tab === 'vouchers' && (
        <div className="space-y-6">
          <div className="grid gap-4 lg:grid-cols-2">
            <form onSubmit={submitHead} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
              <h2 className="text-sm font-bold text-slate-900">Create Account Head</h2>
              <div className="flex gap-2">
                <input required placeholder="Account Head Name" value={headName} onChange={(e) => setHeadName(e.target.value)} className="flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm" />
                <button type="submit" className="rounded-lg bg-slate-900 px-4 py-2 text-xs font-semibold text-white">Add Head</button>
              </div>
              <div className="text-xs text-slate-500">Heads: {heads.map((h) => h.name).join(', ') || 'None'}</div>
            </form>

            <form onSubmit={submitVoucher} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
              <h2 className="text-sm font-bold text-slate-900">Create Expense Voucher</h2>
              <div className="grid gap-2 sm:grid-cols-2">
                <select value={selectedHeadId} onChange={(e) => setSelectedHeadId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
                  {heads.map((h) => (
                    <option key={h.accountId} value={h.accountId}>{h.name}</option>
                  ))}
                </select>
                <input type="number" required placeholder="Amount Paid Rs." value={paidRs} onChange={(e) => setPaidRs(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
                <input required placeholder="Paid By (e.g. Cash)" value={payBy} onChange={(e) => setPayBy(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
                <input required placeholder="Amount in Words" value={rsInword} onChange={(e) => setRsInword(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              </div>
              <input required placeholder="Narration" value={narration} onChange={(e) => setNarration(e.target.value)} className="w-full rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Save Voucher
              </button>
            </form>
          </div>

          <DataTable data={vouchers} columns={voucherCols} searchPlaceholder="Search voucher narration or account head..." />
        </div>
      )}

      {printReceipt && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <div className="w-full max-w-md rounded-xl bg-white p-6 shadow-xl">
            <div className="mb-3 flex items-center justify-between print:hidden">
              <h2 className="text-sm font-bold text-slate-900">Fee Receipt #{printReceipt.feeReceiptId}</h2>
              <button type="button" onClick={() => setPrintReceipt(null)}><X className="h-4 w-4" /></button>
            </div>
            <div className="rounded-xl border-2 border-slate-900 p-5 text-xs">
              <div className="border-b border-slate-300 pb-2 text-center">
                <div className="text-sm font-bold">PRECIOUS COMPUTER PVT. LTD.</div>
                <div className="text-[11px] text-slate-500">OFFICIAL FEE RECEIPT</div>
              </div>
              <div className="mt-3 space-y-1.5">
                <div>Receipt No: <strong>#{printReceipt.feeReceiptId}</strong></div>
                <div>Candidate: <strong>{printReceipt.candidateName}</strong> ({printReceipt.rollNo})</div>
                <div>Course: {printReceipt.courseName}</div>
                <div>Payment Mode: {printReceipt.cashCheque}</div>
                <div>Total Paid: <strong>Rs. {printReceipt.total}</strong></div>
                <div>Remark: {printReceipt.remark || '—'}</div>
              </div>
            </div>
            <div className="mt-4 flex justify-end print:hidden">
              <button type="button" onClick={() => window.print()} className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Printer className="h-3.5 w-3.5" /> Print Receipt
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
