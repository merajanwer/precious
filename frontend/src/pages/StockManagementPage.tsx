import type { ColumnDef } from '@tanstack/react-table';
import { ArrowDownToLine, ArrowUpFromLine, BookCopy, Plus } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { StockBookItem, StockIssueItem, StockReceiveItem, StudentSummary } from '../types/api';

export const StockManagementPage: React.FC = () => {
  const [books, setBooks] = useState<StockBookItem[]>([]);
  const [issues, setIssues] = useState<StockIssueItem[]>([]);
  const [receives, setReceives] = useState<StockReceiveItem[]>([]);
  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [msg, setMsg] = useState<string | null>(null);
  const [err, setErr] = useState<string | null>(null);

  const [bookName, setBookName] = useState('');
  const [desc, setDesc] = useState('');
  const [initBal, setInitBal] = useState('25');

  const [selectedBookId, setSelectedBookId] = useState<number>(1);
  const [qty, setQty] = useState('1');
  const [studentId, setStudentId] = useState<number>(0);
  const [remark, setRemark] = useState('');

  const load = useCallback(async () => {
    const [bRes, iRes, rRes, sRes] = await Promise.all([
      http.get<StockBookItem[]>('/stock/books'),
      http.get<StockIssueItem[]>('/stock/issues'),
      http.get<StockReceiveItem[]>('/stock/receives'),
      http.get<StudentSummary[]>('/students'),
    ]);
    setBooks(bRes.data);
    setIssues(iRes.data);
    setReceives(rRes.data);
    setStudents(sRes.data);
    if (bRes.data.length > 0 && selectedBookId === 1) setSelectedBookId(bRes.data[0].id);
    if (sRes.data.length > 0 && studentId === 0) setStudentId(sRes.data[0].studentId);
  }, [selectedBookId, studentId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const addBook = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/stock/books', { bookName, description1: desc, initialBalance: Number(initBal) });
    setBookName('');
    setDesc('');
    setMsg('Stock book item added.');
    await load();
  };

  const handleStockMove = async (mode: 'receive' | 'issue') => {
    setErr(null);
    setMsg(null);
    try {
      if (mode === 'receive') {
        await http.post('/stock/receive', { bookId: selectedBookId, receivedQty: Number(qty), remarkAny: remark });
        setMsg('Stock received and balance increased.');
      } else {
        await http.post('/stock/issue', { bookId: selectedBookId, studentId: studentId || null, issuedQty: Number(qty), remarkIfAny: remark });
        setMsg('Stock issued and balance deducted.');
      }
      setRemark('');
      await load();
    } catch (e: unknown) {
      setErr((e as { response?: { data?: { message?: string } } })?.response?.data?.message || 'Stock operation failed.');
    }
  };

  const bookCols = useMemo<ColumnDef<StockBookItem, unknown>[]>(
    () => [
      { accessorKey: 'id', header: 'ID' },
      { accessorKey: 'bookName', header: 'Book / Material' },
      { accessorKey: 'description1', header: 'Description' },
      { accessorKey: 'balance', header: 'Available Balance' },
    ],
    [],
  );

  const issueCols = useMemo<ColumnDef<StockIssueItem, unknown>[]>(
    () => [
      { accessorKey: 'bookName', header: 'Book' },
      { accessorKey: 'studentName', header: 'Issued To' },
      { accessorKey: 'issuedQty', header: 'Qty' },
      { accessorKey: 'remarkIfAny', header: 'Remark' },
      { accessorKey: 'date1', header: 'Date', cell: ({ getValue }) => getValue<string | null>()?.slice(0, 10) ?? '—' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Stock & Study Material Inventory</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/StockBook.aspx, StockReceive, and StockIssue stored procedures.</p>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}
      {err && <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-2 text-xs font-medium text-red-700">{err}</div>}

      <div className="grid gap-4 lg:grid-cols-2">
        <form onSubmit={addBook} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center gap-2 text-sm font-bold text-slate-900">
            <BookCopy className="h-4 w-4 text-blue-600" />
            <span>Add Stock Item</span>
          </div>
          <div className="grid gap-2 sm:grid-cols-3">
            <input required placeholder="Book / Kit Name" value={bookName} onChange={(e) => setBookName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm sm:col-span-2" />
            <input type="number" min={0} placeholder="Opening Qty" value={initBal} onChange={(e) => setInitBal(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
          </div>
          <input placeholder="Description" value={desc} onChange={(e) => setDesc(e.target.value)} className="w-full rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
          <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> Save Stock Item
          </button>
        </form>

        <div className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-sm font-bold text-slate-900">Receive or Issue Stock</div>
          <div className="grid gap-2 sm:grid-cols-2">
            <select value={selectedBookId} onChange={(e) => setSelectedBookId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              {books.map((b) => <option key={b.id} value={b.id}>{b.bookName} (Bal: {b.balance})</option>)}
            </select>
            <input type="number" min={1} placeholder="Quantity" value={qty} onChange={(e) => setQty(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <select value={studentId} onChange={(e) => setStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              <option value={0}>General Issue / No Student</option>
              {students.map((s) => <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>)}
            </select>
            <input placeholder="Remark" value={remark} onChange={(e) => setRemark(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
          </div>
          <div className="flex gap-2">
            <button type="button" onClick={() => handleStockMove('receive')} className="inline-flex items-center gap-1.5 rounded-lg bg-emerald-600 px-4 py-2 text-xs font-semibold text-white">
              <ArrowDownToLine className="h-3.5 w-3.5" /> Receive (+)
            </button>
            <button type="button" onClick={() => handleStockMove('issue')} className="inline-flex items-center gap-1.5 rounded-lg bg-amber-600 px-4 py-2 text-xs font-semibold text-white">
              <ArrowUpFromLine className="h-3.5 w-3.5" /> Issue (-)
            </button>
          </div>
        </div>
      </div>

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Current Stock Balances ({receives.length} receipts logged)</h2>
        <DataTable data={books} columns={bookCols} searchPlaceholder="Search stock item..." />
      </div>

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Recent Stock Issues</h2>
        <DataTable data={issues} columns={issueCols} searchPlaceholder="Search issued book or student..." />
      </div>
    </div>
  );
};
