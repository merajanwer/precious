import type { ColumnDef } from '@tanstack/react-table';
import { Award, CheckCircle2, FileText, Plus, Printer, X } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { CertificateRequestItem, MarksheetPrint, PaperItem, ResultItem, StudentSummary } from '../types/api';

export const ResultsAndCertificatesPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';

  const [results, setResults] = useState<ResultItem[]>([]);
  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [papers, setPapers] = useState<PaperItem[]>([]);
  const [certRequests, setCertRequests] = useState<CertificateRequestItem[]>([]);
  const [printMarksheet, setPrintMarksheet] = useState<MarksheetPrint | null>(null);
  const [printMode, setPrintMode] = useState<'marksheet' | 'certificate'>('marksheet');
  const [msg, setMsg] = useState<string | null>(null);

  // Result Entry Form
  const [selectedStudentId, setSelectedStudentId] = useState<number>(0);
  const [paperMarks, setPaperMarks] = useState<{ paperName: string; obtainedMarks: number; maximumMarks: number }[]>([
    { paperName: 'Paper 1 - Fundamentals', obtainedMarks: 82, maximumMarks: 100 },
    { paperName: 'Paper 2 - Practical & Tally', obtainedMarks: 78, maximumMarks: 100 },
  ]);

  const load = useCallback(async () => {
    const [rRes, sRes, pRes] = await Promise.all([
      http.get<ResultItem[]>('/results'),
      http.get<StudentSummary[]>('/students'),
      http.get<PaperItem[]>('/courses/papers'),
    ]);
    setResults(rRes.data);
    setStudents(sRes.data);
    setPapers(pRes.data);
    if (sRes.data.length > 0 && selectedStudentId === 0) setSelectedStudentId(sRes.data[0].studentId);
    if (isStaff) {
      const cRes = await http.get<CertificateRequestItem[]>('/results/certificate-requests');
      setCertRequests(cRes.data);
    }
  }, [isStaff, selectedStudentId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const totalObt = paperMarks.reduce((acc, x) => acc + (Number(x.obtainedMarks) || 0), 0);
  const totalMax = paperMarks.reduce((acc, x) => acc + (Number(x.maximumMarks) || 0), 0);
  const pct = totalMax > 0 ? Math.round((totalObt * 10000) / totalMax) / 100 : 0;
  const previewGrade = pct >= 85 ? 'S' : pct >= 75 ? 'A' : pct >= 65 ? 'B' : pct >= 55 ? 'C' : pct >= 50 ? 'D' : 'Fail';

  const saveResult = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStudentId) return;
    await http.post('/results', {
      studentId: selectedStudentId,
      publishNow: true,
      paperMarks,
    });
    setMsg('Result saved and grade computed.');
    await load();
  };

  const togglePublish = useCallback(
    async (resultId: number, currentlyPublished: boolean) => {
      await http.patch(`/results/${resultId}/publish`, null, { params: { isPublished: !currentlyPublished } });
      await load();
    },
    [load],
  );

  const openPrint = useCallback(async (studentId: number, mode: 'marksheet' | 'certificate') => {
    const { data } = await http.get<MarksheetPrint>(`/results/marksheet/${studentId}`);
    setPrintMode(mode);
    setPrintMarksheet(data);
  }, []);

  const resultCols = useMemo<ColumnDef<ResultItem, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'courseName', header: 'Course' },
      { accessorKey: 'total', header: 'Obtained' },
      { accessorKey: 'percentage', header: '%' },
      { accessorKey: 'divisions', header: 'Grade' },
      {
        accessorKey: 'publishFlag',
        header: 'Visibility',
        cell: ({ getValue }) =>
          getValue<number | null>() === 1 ? (
            <span className="rounded-full bg-emerald-50 px-2 py-0.5 text-xs font-semibold text-emerald-700">Published</span>
          ) : (
            <span className="rounded-full bg-amber-50 px-2 py-0.5 text-xs font-semibold text-amber-700">Hidden</span>
          ),
      },
      {
        id: 'actions',
        header: 'Actions',
        cell: ({ row }) => (
          <div className="flex flex-wrap gap-2">
            <button type="button" onClick={() => openPrint(row.original.studentId, 'marksheet')} className="inline-flex items-center gap-1 text-xs text-blue-600">
              <FileText className="h-3.5 w-3.5" /> Marksheet
            </button>
            <button type="button" onClick={() => openPrint(row.original.studentId, 'certificate')} className="inline-flex items-center gap-1 text-xs text-indigo-600">
              <Award className="h-3.5 w-3.5" /> Certificate
            </button>
            {isStaff && (
              <button
                type="button"
                onClick={() => togglePublish(row.original.resultId, row.original.publishFlag === 1)}
                className="inline-flex items-center gap-1 text-xs text-emerald-600"
              >
                <CheckCircle2 className="h-3.5 w-3.5" /> {row.original.publishFlag === 1 ? 'Unpublish' : 'Publish'}
              </button>
            )}
          </div>
        ),
      },
    ],
    [isStaff, openPrint, togglePublish],
  );

  const certCols = useMemo<ColumnDef<CertificateRequestItem, unknown>[]>(
    () => [
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'course', header: 'Course' },
      { accessorKey: 'mobileNo', header: 'Mobile' },
      { accessorKey: 'certificateStatus', header: 'Cert Status' },
      { accessorKey: 'certificateFeeStatus', header: 'Fee Status' },
      { accessorKey: 'certificateDeliveryStatus', header: 'Delivery' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Results, Marksheets & Certificates</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/CreateResult.cs, ViewMarksheet.aspx, ViewCertificate.cs, and Certificate.aspx.</p>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      {isStaff && (
        <form onSubmit={saveResult} className="space-y-4 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <h2 className="text-sm font-bold text-slate-900">Create / Update Student Result</h2>
            <div className="rounded-lg bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-800">
              Preview: {totalObt}/{totalMax} ({pct}%) — Grade <strong>{previewGrade}</strong>
            </div>
          </div>

          <div className="grid gap-3 sm:grid-cols-2">
            <select value={selectedStudentId} onChange={(e) => setSelectedStudentId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
              {students.map((s) => (
                <option key={s.studentId} value={s.studentId}>{s.candidateName} ({s.rollNo})</option>
              ))}
            </select>
            <button
              type="button"
              onClick={() =>
                setPaperMarks((prev) => [
                  ...prev,
                  { paperName: papers[prev.length]?.paperName ?? `Paper ${prev.length + 1}`, obtainedMarks: 70, maximumMarks: 100 },
                ])
              }
              className="rounded-lg border border-slate-300 px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
            >
              + Add Paper Row
            </button>
          </div>

          <div className="space-y-2">
            {paperMarks.map((row, idx) => (
              <div key={idx} className="grid gap-2 sm:grid-cols-4">
                <input
                  value={row.paperName}
                  onChange={(e) => setPaperMarks((prev) => prev.map((x, i) => (i === idx ? { ...x, paperName: e.target.value } : x)))}
                  placeholder="Paper Name"
                  className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm sm:col-span-2"
                />
                <input
                  type="number"
                  value={row.obtainedMarks}
                  onChange={(e) => setPaperMarks((prev) => prev.map((x, i) => (i === idx ? { ...x, obtainedMarks: Number(e.target.value) } : x)))}
                  placeholder="Obtained"
                  className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
                />
                <input
                  type="number"
                  value={row.maximumMarks}
                  onChange={(e) => setPaperMarks((prev) => prev.map((x, i) => (i === idx ? { ...x, maximumMarks: Number(e.target.value) } : x)))}
                  placeholder="Maximum"
                  className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
                />
              </div>
            ))}
          </div>

          <button type="submit" className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> Save & Publish Result
          </button>
        </form>
      )}

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Student Results Register</h2>
        <DataTable data={results} columns={resultCols} searchPlaceholder="Search roll no, candidate, grade..." />
      </div>

      {isStaff && (
        <div>
          <h2 className="mb-3 text-base font-semibold text-slate-800">Certificate Requests Register</h2>
          <DataTable data={certRequests} columns={certCols} searchPlaceholder="Search candidate or course..." />
        </div>
      )}

      {printMarksheet && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <div className="w-full max-w-2xl rounded-xl bg-white p-6 shadow-xl">
            <div className="mb-3 flex items-center justify-between print:hidden">
              <h2 className="text-sm font-bold text-slate-900">
                {printMode === 'marksheet' ? 'Official Statement of Marks' : 'Course Completion Certificate'}
              </h2>
              <button type="button" onClick={() => setPrintMarksheet(null)}><X className="h-4 w-4" /></button>
            </div>

            {printMode === 'marksheet' ? (
              <div className="rounded-xl border-2 border-slate-900 p-6">
                <div className="border-b border-slate-300 pb-3 text-center">
                  <div className="text-lg font-bold">PRECIOUS COMPUTER PVT. LTD.</div>
                  <div className="text-xs font-semibold text-slate-600">STATEMENT OF MARKS</div>
                </div>
                <div className="mt-3 grid gap-2 text-xs sm:grid-cols-2">
                  <div>Candidate: <strong>{printMarksheet.candidateName}</strong></div>
                  <div>Roll No: <strong>{printMarksheet.rollNo}</strong></div>
                  <div>Father Name: {printMarksheet.fatherName}</div>
                  <div>Course: <strong>{printMarksheet.courseName}</strong></div>
                  <div>Center: {printMarksheet.centerName}</div>
                  <div>Session: {printMarksheet.periodFromTo}</div>
                </div>
                <table className="mt-4 w-full border-collapse text-xs">
                  <thead>
                    <tr className="border-y border-slate-400 bg-slate-50">
                      <th className="py-1.5 text-left">Paper / Module</th>
                      <th className="py-1.5 text-right">Max Marks</th>
                      <th className="py-1.5 text-right">Obtained</th>
                    </tr>
                  </thead>
                  <tbody>
                    {printMarksheet.papers.map((p, idx) => (
                      <tr key={idx} className="border-b border-slate-200">
                        <td className="py-1.5">{p.paperName}</td>
                        <td className="py-1.5 text-right">{p.maximumMarks}</td>
                        <td className="py-1.5 text-right font-semibold">{p.obtainedMarks}</td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot>
                    <tr className="border-t-2 border-slate-900 font-bold">
                      <td className="py-2">Total ({printMarksheet.percentage}% — Grade {printMarksheet.grade})</td>
                      <td className="py-2 text-right">{printMarksheet.totalMaximum}</td>
                      <td className="py-2 text-right">{printMarksheet.totalObtained}</td>
                    </tr>
                  </tfoot>
                </table>
              </div>
            ) : (
              <div className="rounded-xl border-4 border-double border-slate-900 p-8 text-center">
                <div className="text-xs uppercase tracking-widest text-slate-500">Serial No: {printMarksheet.serialNo || '—'}</div>
                <div className="mt-1 text-xl font-bold text-slate-900">PRECIOUS COMPUTER PVT. LTD.</div>
                <div className="mt-1 text-sm font-semibold text-blue-700">CERTIFICATE OF ACHIEVEMENT</div>
                <p className="mt-5 text-sm leading-relaxed text-slate-700">
                  This is to certify that <strong>{printMarksheet.candidateName}</strong> (S/o / D/o{' '}
                  <strong>{printMarksheet.fatherName}</strong>), Roll No. <strong>{printMarksheet.rollNo}</strong>, has
                  successfully completed the <strong>{printMarksheet.courseName}</strong> program during{' '}
                  <strong>{printMarksheet.periodFromTo}</strong> at <strong>{printMarksheet.centerName}</strong> with{' '}
                  <strong>{printMarksheet.percentage}%</strong> (Grade <strong>{printMarksheet.grade}</strong>).
                </p>
                {printMarksheet.papers.length > 0 && (
                  <p className="mt-3 text-xs text-slate-600">
                    Modules Covered: {printMarksheet.papers.map((p) => p.paperName).join(', ')}
                  </p>
                )}
                <div className="mt-8 flex justify-between text-xs text-slate-600">
                  <span>Date: {printMarksheet.dated?.slice(0, 10) ?? '—'}</span>
                  <span>Controller of Examinations</span>
                </div>
              </div>
            )}

            <div className="mt-4 flex justify-end print:hidden">
              <button type="button" onClick={() => window.print()} className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Printer className="h-3.5 w-3.5" /> Print Document
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
