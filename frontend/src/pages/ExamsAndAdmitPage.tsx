import type { ColumnDef } from '@tanstack/react-table';
import { CalendarClock, FileCheck, Plus, Printer, Ticket, X } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { AdmitCardItem, BatchSchedule, ExamFormItem, PaperItem, StudentSummary } from '../types/api';

export const ExamsAndAdmitPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';
  const isStudent = user?.role === 'Student' || user?.role === 'ExamCandidate';

  const [batches, setBatches] = useState<BatchSchedule[]>([]);
  const [forms, setForms] = useState<ExamFormItem[]>([]);
  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [papers, setPapers] = useState<PaperItem[]>([]);
  const [admitCards, setAdmitCards] = useState<AdmitCardItem[]>([]);
  const [admitModalStudent, setAdmitModalStudent] = useState<string>('');
  const [msg, setMsg] = useState<string | null>(null);

  // Batch create
  const [batchName, setBatchName] = useState('');
  const [centreCode, setCentreCode] = useState('LKO-C01');
  const [centreAddress, setCentreAddress] = useState('Lucknow Exam Center');
  const [reportingTime, setReportingTime] = useState('09:30 AM');

  // Exam form submit
  const [selectedStudentId, setSelectedStudentId] = useState<number>(0);
  const [examName, setExamName] = useState('Semester Examination');
  const [medium, setMedium] = useState('English');
  const [center1, setCenter1] = useState('Lucknow');
  const [modules, setModules] = useState('All Modules');

  // Issue Admit Card
  const [issueBatchId, setIssueBatchId] = useState<number>(1);
  const [issuePaperIds, setIssuePaperIds] = useState<number[]>([]);

  const load = useCallback(async () => {
    const [bRes, fRes, pRes] = await Promise.all([
      http.get<BatchSchedule[]>('/exams/batches'),
      http.get<ExamFormItem[]>('/exams/forms'),
      http.get<PaperItem[]>('/courses/papers'),
    ]);
    setBatches(bRes.data);
    setForms(fRes.data);
    setPapers(pRes.data);
    if (bRes.data.length > 0) setIssueBatchId(bRes.data[0].batchId);
    if (pRes.data.length > 0 && issuePaperIds.length === 0) setIssuePaperIds(pRes.data.map((p) => p.pid));

    if (!isStudent) {
      const sRes = await http.get<StudentSummary[]>('/students');
      setStudents(sRes.data);
      if (sRes.data.length > 0 && selectedStudentId === 0) setSelectedStudentId(sRes.data[0].studentId);
    } else if (user?.studentId) {
      const aRes = await http.get<AdmitCardItem[]>(`/exams/admit-cards/student/${user.studentId}`);
      setAdmitCards(aRes.data);
    }
  }, [isStudent, issuePaperIds.length, selectedStudentId, user?.studentId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const createBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/exams/batches', {
      batch: batchName,
      examCentreCode: centreCode,
      examCenterAddress: centreAddress,
      reportingTime,
      examDuration: '2 Hours',
      examStartDate: new Date().toISOString(),
      endDate: new Date(Date.now() + 30 * 86400000).toISOString(),
      isActive: true,
    });
    setBatchName('');
    setMsg('Batch schedule created.');
    await load();
  };

  const submitExamForm = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/exams/forms', {
      studentId: isStudent ? user?.studentId : selectedStudentId,
      nameOfExamApplyFor: examName,
      mediumOfExam: medium,
      examCentreFirstChoice: center1,
      examCentreSecondChoice: center1,
      modulesToAppearInExam: modules,
      feeDetails: 'Standard Module Fee',
    });
    setMsg('Examination form submitted.');
    await load();
  };

  const issueAdmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudentId || issuePaperIds.length === 0) return;
    await http.post('/exams/admit-cards', {
      studentId: selectedStudentId,
      batchId: issueBatchId,
      examCenter: centreAddress,
      examTime: '10:00 AM',
      paperIds: issuePaperIds,
    });
    setMsg('Admit card issued successfully.');
    const { data } = await http.get<AdmitCardItem[]>(`/exams/admit-cards/student/${selectedStudentId}`);
    setAdmitCards(data);
    const st = students.find((s) => s.studentId === selectedStudentId);
    setAdmitModalStudent(st ? `${st.candidateName} (${st.rollNo})` : 'Student');
  };

  const viewAdmitForStudent = useCallback(async (studentId: number, label: string) => {
    const { data } = await http.get<AdmitCardItem[]>(`/exams/admit-cards/student/${studentId}`);
    setAdmitCards(data);
    setAdmitModalStudent(label);
  }, []);

  const formColumns = useMemo<ColumnDef<ExamFormItem, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'nameOfExamApplyFor', header: 'Exam' },
      { accessorKey: 'mediumOfExam', header: 'Medium' },
      { accessorKey: 'examCentreFirstChoice', header: 'Center Choice' },
      {
        id: 'actions',
        header: 'Admit Card',
        cell: ({ row }) => (
          <button
            type="button"
            onClick={() => viewAdmitForStudent(row.original.studentId, `${row.original.candidateName} (${row.original.rollNo})`)}
            className="inline-flex items-center gap-1 text-xs font-medium text-blue-600"
          >
            <Ticket className="h-3.5 w-3.5" /> View Admit
          </button>
        ),
      },
    ],
    [viewAdmitForStudent],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Exam Schedules, Forms & Admit Cards</h1>
        <p className="text-xs text-slate-500">Migrated from student/examform.aspx, Admin/examform.aspx, and Admin/AdmitCard.aspx.</p>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      <div className="grid gap-4 lg:grid-cols-2">
        {isStaff && (
          <form onSubmit={createBatch} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
              <CalendarClock className="h-4 w-4 text-blue-600" />
              <span>Create Exam Batch Schedule</span>
            </div>
            <div className="grid gap-2 sm:grid-cols-2">
              <input required placeholder="Batch Name (e.g. JUL-2026)" value={batchName} onChange={(e) => setBatchName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Centre Code" value={centreCode} onChange={(e) => setCentreCode(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Center Address" value={centreAddress} onChange={(e) => setCentreAddress(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Reporting Time" value={reportingTime} onChange={(e) => setReportingTime(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            </div>
            <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
              <Plus className="h-3.5 w-3.5" /> Add Batch
            </button>
            <div className="text-xs text-slate-500">Active Batches: {batches.filter((b) => b.isActive).map((b) => b.batch).join(', ') || 'None'}</div>
          </form>
        )}

        <form onSubmit={submitExamForm} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
            <FileCheck className="h-4 w-4 text-emerald-600" />
            <span>Submit Examination Form</span>
          </div>
          <div className="grid gap-2 sm:grid-cols-2">
            {!isStudent && (
              <select value={selectedStudentId} onChange={(e) => setSelectedStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm sm:col-span-2">
                {students.map((s) => (
                  <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>
                ))}
              </select>
            )}
            <input required placeholder="Exam Name" value={examName} onChange={(e) => setExamName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <select value={medium} onChange={(e) => setMedium(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              <option value="English">English</option>
              <option value="Hindi">Hindi</option>
            </select>
            <input required placeholder="Exam Center Choice" value={center1} onChange={(e) => setCenter1(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Modules" value={modules} onChange={(e) => setModules(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
          </div>
          <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-emerald-600 px-4 py-1.5 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> Submit Exam Form
          </button>
        </form>
      </div>

      {isStaff && (
        <form onSubmit={issueAdmit} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
            <Ticket className="h-4 w-4 text-indigo-600" />
            <span>Issue Admit Card</span>
          </div>
          <div className="grid gap-3 sm:grid-cols-2">
            <select value={selectedStudentId} onChange={(e) => setSelectedStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
              {students.map((s) => (
                <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>
              ))}
            </select>
            <select value={issueBatchId} onChange={(e) => setIssueBatchId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
              {batches.map((b) => (
                <option key={b.batchId} value={b.batchId}>{b.batch} — {b.examCentreCode}</option>
              ))}
            </select>
          </div>
          <div className="flex flex-wrap gap-3">
            {papers.map((p) => (
              <label key={p.pid} className="flex items-center gap-1.5 text-xs">
                <input
                  type="checkbox"
                  checked={issuePaperIds.includes(p.pid)}
                  onChange={() =>
                    setIssuePaperIds((prev) => (prev.includes(p.pid) ? prev.filter((x) => x !== p.pid) : [...prev, p.pid]))
                  }
                />
                <span>{p.paperName}</span>
              </label>
            ))}
          </div>
          <button type="submit" className="inline-flex items-center gap-1.5 rounded-lg bg-indigo-600 px-4 py-2 text-xs font-semibold text-white">
            <Ticket className="h-3.5 w-3.5" /> Issue Admit Card
          </button>
        </form>
      )}

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Submitted Examination Forms</h2>
        <DataTable data={forms} columns={formColumns} searchPlaceholder="Search roll no, candidate, center..." />
      </div>

      {admitModalStudent && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <div className="w-full max-w-xl rounded-xl bg-white p-6 shadow-xl">
            <div className="mb-3 flex items-center justify-between print:hidden">
              <h2 className="text-sm font-bold text-slate-900">Admit Card — {admitModalStudent}</h2>
              <button type="button" onClick={() => setAdmitModalStudent('')}><X className="h-4 w-4" /></button>
            </div>
            <div className="rounded-xl border-2 border-slate-900 p-5">
              <div className="border-b border-slate-300 pb-2 text-center">
                <div className="text-base font-bold">PRECIOUS COMPUTER PVT. LTD.</div>
                <div className="text-xs font-semibold text-slate-600">EXAMINATION ADMIT CARD</div>
                <div className="mt-1 text-xs">{admitModalStudent}</div>
              </div>
              {admitCards.length === 0 ? (
                <div className="py-6 text-center text-xs text-slate-500">No admit card papers issued yet for this student.</div>
              ) : (
                <table className="mt-3 w-full text-left text-xs">
                  <thead>
                    <tr className="border-b border-slate-300">
                      <th className="py-1.5">Paper</th>
                      <th className="py-1.5">Center</th>
                      <th className="py-1.5">Time</th>
                    </tr>
                  </thead>
                  <tbody>
                    {admitCards.map((a) => (
                      <tr key={a.eid} className="border-b border-slate-100">
                        <td className="py-1.5 font-medium">{a.paperName}</td>
                        <td className="py-1.5">{a.examCenter}</td>
                        <td className="py-1.5">{a.examTime}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              )}
            </div>
            <div className="mt-4 flex justify-end print:hidden">
              <button type="button" onClick={() => window.print()} className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Printer className="h-3.5 w-3.5" /> Print Admit Card
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
