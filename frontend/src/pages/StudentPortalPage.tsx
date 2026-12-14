import { GraduationCap, IndianRupee, Printer } from 'lucide-react';
import React, { useEffect, useState } from 'react';
import { http } from '../api/http';
import type { StudentDetail, StudentFeeSummary } from '../types/api';

export const StudentPortalPage: React.FC = () => {
  const [student, setStudent] = useState<StudentDetail | null>(null);
  const [feeSummary, setFeeSummary] = useState<StudentFeeSummary | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    http
      .get<StudentDetail>('/students/me')
      .then((r) => {
        setStudent(r.data);
        return http.get<StudentFeeSummary>(`/fees/student/${r.data.studentId}/summary`).then((f) => setFeeSummary(f.data)).catch(() => {});
      })
      .catch(() => setError('Unable to load student profile.'));
  }, []);

  if (error) return <div className="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-700">{error}</div>;
  if (!student) return <div className="p-6 text-sm text-slate-500">Loading student profile...</div>;

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Student Academic Profile & Bio-Data</h1>
          <p className="text-xs text-slate-500">Migrated from student/home.aspx, studentdetails.aspx, and StudentBioData.aspx.</p>
        </div>
        <button
          type="button"
          onClick={() => window.print()}
          className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white print:hidden"
        >
          <Printer className="h-3.5 w-3.5" /> Print Bio-Data / I-Card
        </button>
      </div>

      <div className="grid gap-4 md:grid-cols-3">
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs text-slate-500">Roll Number</div>
          <div className="mt-1 text-lg font-bold text-slate-900">{student.rollNo}</div>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs text-slate-500">Enrolled Course</div>
          <div className="mt-1 text-lg font-bold text-slate-900">{student.courseEnrolled}</div>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs text-slate-500">Verification & Admit Status</div>
          <div className="mt-1 text-sm font-semibold text-emerald-700">
            {student.isShow ? 'Verified' : 'Pending'} | Admit Card: {student.isAdmit ? 'Enabled' : 'Not Issued'}
          </div>
        </div>
      </div>

      <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="mb-4 flex items-center gap-2 text-sm font-bold text-slate-900">
          <GraduationCap className="h-4 w-4 text-blue-600" />
          <span>Candidate Bio-Data</span>
        </div>
        <dl className="grid gap-4 text-sm sm:grid-cols-2">
          <div><dt className="text-xs text-slate-500">Candidate Name</dt><dd className="font-semibold">{student.candidateName}</dd></div>
          <div><dt className="text-xs text-slate-500">Father Name</dt><dd className="font-semibold">{student.fatherName}</dd></div>
          <div><dt className="text-xs text-slate-500">Date of Birth</dt><dd>{student.dateOfBirth}</dd></div>
          <div><dt className="text-xs text-slate-500">Session Period</dt><dd>{student.periodFromTo}</dd></div>
          <div><dt className="text-xs text-slate-500">Mobile</dt><dd>{student.studentHomeNo}</dd></div>
          <div><dt className="text-xs text-slate-500">Center</dt><dd>{student.centerName ?? 'Head Office'}</dd></div>
          <div className="sm:col-span-2"><dt className="text-xs text-slate-500">Postal Address</dt><dd>{student.postalAddress || '—'}</dd></div>
        </dl>
      </div>

      {feeSummary && (
        <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="mb-3 flex items-center gap-2 text-sm font-bold text-slate-900">
            <IndianRupee className="h-4 w-4 text-emerald-600" />
            <span>Fee Ledger Summary</span>
          </div>
          <div className="grid gap-3 text-xs sm:grid-cols-4">
            <div className="rounded-lg bg-slate-50 p-3">Total Fee: <strong>Rs. {feeSummary.totalCourseFee}</strong></div>
            <div className="rounded-lg bg-slate-50 p-3">Down Payment: <strong>Rs. {feeSummary.downPaymentPaid}</strong></div>
            <div className="rounded-lg bg-emerald-50 p-3 text-emerald-900">Receipts Paid: <strong>Rs. {feeSummary.totalReceiptsPaid}</strong></div>
            <div className="rounded-lg bg-amber-50 p-3 text-amber-900">Balance Due: <strong>Rs. {feeSummary.dueAmount}</strong></div>
          </div>
        </div>
      )}
    </div>
  );
};
