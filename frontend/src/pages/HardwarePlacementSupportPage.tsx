import type { ColumnDef } from '@tanstack/react-table';
import { Briefcase, Cpu, MessageSquareWarning, Plus } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { ComplainQueryItem, HardwareStatus, PlacementItem, StudentSummary } from '../types/api';

type Tab = 'hardware' | 'placements' | 'complaints';

export const HardwarePlacementSupportPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';
  const isStudent = user?.role === 'Student' || user?.role === 'ExamCandidate';

  const [tab, setTab] = useState<Tab>(isStudent ? 'complaints' : isStaff ? 'hardware' : 'placements');
  const [hardware, setHardware] = useState<HardwareStatus[]>([]);
  const [placements, setPlacements] = useState<PlacementItem[]>([]);
  const [complaints, setComplaints] = useState<ComplainQueryItem[]>([]);
  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [msg, setMsg] = useState<string | null>(null);

  // Hardware form
  const [custName, setCustName] = useState('');
  const [custMob, setCustMob] = useState('');
  const [itemName, setItemName] = useState('');
  const [problem, setProblem] = useState('');
  const [charged, setCharged] = useState('1500');
  const [received, setReceived] = useState('500');

  // Placement form
  const [studentId, setStudentId] = useState<number>(0);
  const [company, setCompany] = useState('');
  const [post, setPost] = useState('');
  const [salary, setSalary] = useState('240000');

  // Complaint form
  const [compType, setCompType] = useState('Complaint');
  const [compText, setCompText] = useState('');

  const load = useCallback(async () => {
    const cRes = await http.get<ComplainQueryItem[]>('/support/complaints');
    setComplaints(cRes.data);

    if (!isStudent) {
      const [pRes, sRes] = await Promise.all([
        http.get<PlacementItem[]>('/support/placements'),
        http.get<StudentSummary[]>('/students'),
      ]);
      setPlacements(pRes.data);
      setStudents(sRes.data);
      if (sRes.data.length > 0 && studentId === 0) setStudentId(sRes.data[0].studentId);
    }

    if (isStaff) {
      const hRes = await http.get<HardwareStatus[]>('/support/hardware');
      setHardware(hRes.data);
    }
  }, [isStaff, isStudent, studentId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const addHardware = async (e: React.FormEvent) => {
    e.preventDefault();
    const { data } = await http.post<{ hid: string }>('/support/hardware', {
      customerName: custName,
      mobileNo: custMob,
      productItemName: itemName,
      problem,
      amountCharged: Number(charged) || 0,
      amountReceived: Number(received) || 0,
      productStatus: 'In Progress',
      warrantyStatus: 'Out of Warranty',
    });
    setCustName('');
    setCustMob('');
    setItemName('');
    setProblem('');
    setMsg(`Hardware ticket logged: ${data.hid}`);
    await load();
  };

  const addPlacement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!studentId) return;
    await http.post('/support/placements', {
      studentId,
      companyName: company,
      workedInPost: post,
      salaryAnnum: Number(salary) || 0,
    });
    setCompany('');
    setPost('');
    setMsg('Student placement recorded.');
    await load();
  };

  const addComplaint = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/support/complaints', { complainType: compType, complainQueryName: compText });
    setCompText('');
    setMsg('Query / Grievance submitted.');
    await load();
  };

  const hwCols = useMemo<ColumnDef<HardwareStatus, unknown>[]>(
    () => [
      { accessorKey: 'id', header: 'ID' },
      { accessorKey: 'hid', header: 'Ticket' },
      { accessorKey: 'customerName', header: 'Customer' },
      { accessorKey: 'productItemName', header: 'Item' },
      { accessorKey: 'productStatus', header: 'Status' },
      { accessorKey: 'dueAmount', header: 'Due (Rs.)' },
    ],
    [],
  );

  const placeCols = useMemo<ColumnDef<PlacementItem, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Student' },
      { accessorKey: 'companyName', header: 'Company' },
      { accessorKey: 'workedInPost', header: 'Role' },
      { accessorKey: 'salaryAnnum', header: 'Annual Salary' },
    ],
    [],
  );

  const compCols = useMemo<ColumnDef<ComplainQueryItem, unknown>[]>(
    () => [
      { accessorKey: 'id', header: '#' },
      { accessorKey: 'complainType', header: 'Type' },
      { accessorKey: 'complainQueryName', header: 'Description' },
      { accessorKey: 'studentName', header: 'Student' },
      { accessorKey: 'franchiseName', header: 'Franchisee' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Hardware Service, Placements & Grievances</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/RegForm.aspx, placement.aspx, and ComplainQueryJOBSug.aspx.</p>
      </div>

      <div className="flex flex-wrap gap-2">
        {isStaff && (
          <button type="button" onClick={() => setTab('hardware')} className={`inline-flex items-center gap-1.5 rounded-lg px-3.5 py-2 text-xs font-semibold ${tab === 'hardware' ? 'bg-slate-900 text-white' : 'bg-white border border-slate-200 text-slate-700'}`}>
            <Cpu className="h-3.5 w-3.5" /> Hardware Service
          </button>
        )}
        {!isStudent && (
          <button type="button" onClick={() => setTab('placements')} className={`inline-flex items-center gap-1.5 rounded-lg px-3.5 py-2 text-xs font-semibold ${tab === 'placements' ? 'bg-slate-900 text-white' : 'bg-white border border-slate-200 text-slate-700'}`}>
            <Briefcase className="h-3.5 w-3.5" /> Placements
          </button>
        )}
        <button type="button" onClick={() => setTab('complaints')} className={`inline-flex items-center gap-1.5 rounded-lg px-3.5 py-2 text-xs font-semibold ${tab === 'complaints' ? 'bg-slate-900 text-white' : 'bg-white border border-slate-200 text-slate-700'}`}>
          <MessageSquareWarning className="h-3.5 w-3.5" /> Complaints & Job Queries
        </button>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      {tab === 'hardware' && isStaff && (
        <div className="space-y-4">
          <form onSubmit={addHardware} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-3">
            <input required placeholder="Customer Name" value={custName} onChange={(e) => setCustName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Mobile No" value={custMob} onChange={(e) => setCustMob(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Product / Item" value={itemName} onChange={(e) => setItemName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Problem Description" value={problem} onChange={(e) => setProblem(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input type="number" placeholder="Charged Rs." value={charged} onChange={(e) => setCharged(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input type="number" placeholder="Received Rs." value={received} onChange={(e) => setReceived(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Log Service Ticket
              </button>
            </div>
          </form>
          <DataTable data={hardware} columns={hwCols} searchPlaceholder="Search HID, customer, item..." />
        </div>
      )}

      {tab === 'placements' && !isStudent && (
        <div className="space-y-4">
          <form onSubmit={addPlacement} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-4">
            <select value={studentId} onChange={(e) => setStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              {students.map((s) => <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>)}
            </select>
            <input required placeholder="Company Name" value={company} onChange={(e) => setCompany(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Job Post / Role" value={post} onChange={(e) => setPost(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input type="number" placeholder="Salary / Annum" value={salary} onChange={(e) => setSalary(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Record Placement
              </button>
            </div>
          </form>
          <DataTable data={placements} columns={placeCols} searchPlaceholder="Search student or company..." />
        </div>
      )}

      {tab === 'complaints' && (
        <div className="space-y-4">
          <form onSubmit={addComplaint} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-4">
            <select value={compType} onChange={(e) => setCompType(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              <option value="Complaint">Complaint</option>
              <option value="Suggestion">Suggestion</option>
              <option value="JOB">Job Query</option>
            </select>
            <input required placeholder="Describe your query, suggestion, or grievance..." value={compText} onChange={(e) => setCompText(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm sm:col-span-2" />
            <button type="submit" className="inline-flex items-center justify-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
              <Plus className="h-3.5 w-3.5" /> Submit
            </button>
          </form>
          <DataTable data={complaints} columns={compCols} searchPlaceholder="Search complaints or queries..." />
        </div>
      )}
    </div>
  );
};
