import { CheckCircle2, Cpu, FileCheck2, Search } from 'lucide-react';
import React, { useState } from 'react';
import { http } from '../api/http';
import type { HardwareStatus, PublicResult, StudentVerification } from '../types/api';

type VerifyTab = 'student' | 'result' | 'hardware';

export const PublicVerifyPage: React.FC = () => {
  const [tab, setTab] = useState<VerifyTab>('student');

  const [rollNo, setRollNo] = useState('');
  const [candidateName, setCandidateName] = useState('');
  const [dateOfBirth, setDateOfBirth] = useState('');
  const [hardwareId, setHardwareId] = useState('');

  const [studentResult, setStudentResult] = useState<StudentVerification | null>(null);
  const [examResult, setExamResult] = useState<PublicResult | null>(null);
  const [hwResult, setHwResult] = useState<HardwareStatus | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const handleStudentVerify = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setStudentResult(null);
    setLoading(true);
    try {
      const { data } = await http.get<StudentVerification>('/public/verify-student', {
        params: rollNo.trim() ? { rollNo } : { candidateName, dateOfBirth },
      });
      setStudentResult(data);
    } catch (err: unknown) {
      setError((err as { response?: { data?: { message?: string } } })?.response?.data?.message || 'Student not found.');
    } finally {
      setLoading(false);
    }
  };

  const handleResultVerify = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setExamResult(null);
    setLoading(true);
    try {
      const { data } = await http.get<PublicResult>('/public/results', { params: { rollNo } });
      setExamResult(data);
    } catch (err: unknown) {
      setError((err as { response?: { data?: { message?: string } } })?.response?.data?.message || 'Result not found.');
    } finally {
      setLoading(false);
    }
  };

  const handleHardwareVerify = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setHwResult(null);
    setLoading(true);
    try {
      const idNum = Number(hardwareId);
      const { data } = await http.get<HardwareStatus>(`/public/hardware-status/${idNum}`);
      setHwResult(data);
    } catch (err: unknown) {
      setError((err as { response?: { data?: { message?: string } } })?.response?.data?.message || 'Hardware ticket not found.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Online Verification Center</h1>
        <p className="text-sm text-slate-600">Verify student enrollment, published exam results, and hardware repair tickets.</p>
      </div>

      <div className="grid grid-cols-3 gap-2 rounded-xl bg-slate-200/70 p-1">
        <button
          type="button"
          onClick={() => { setTab('student'); setError(null); }}
          className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${
            tab === 'student' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'
          }`}
        >
          <CheckCircle2 className="h-4 w-4" /> Registration Status
        </button>
        <button
          type="button"
          onClick={() => { setTab('result'); setError(null); }}
          className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${
            tab === 'result' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'
          }`}
        >
          <FileCheck2 className="h-4 w-4" /> Exam Result
        </button>
        <button
          type="button"
          onClick={() => { setTab('hardware'); setError(null); }}
          className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${
            tab === 'hardware' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'
          }`}
        >
          <Cpu className="h-4 w-4" /> Hardware Status
        </button>
      </div>

      {error && (
        <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div>
      )}

      {tab === 'student' && (
        <form onSubmit={handleStudentVerify} className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">Roll Number (or leave blank to search by Name + DOB)</label>
            <input
              type="text"
              value={rollNo}
              onChange={(e) => setRollNo(e.target.value)}
              placeholder="e.g. PC/UP/LKO/2026/001"
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div className="grid gap-3 sm:grid-cols-2">
            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">Candidate Name</label>
              <input
                type="text"
                value={candidateName}
                onChange={(e) => setCandidateName(e.target.value)}
                placeholder="Candidate full name"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="mb-1 block text-xs font-semibold text-slate-700">Date of Birth</label>
              <input
                type="text"
                value={dateOfBirth}
                onChange={(e) => setDateOfBirth(e.target.value)}
                placeholder="YYYY-MM-DD or DD/MM/YYYY"
                className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
          </div>
          <button
            type="submit"
            disabled={loading}
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-60"
          >
            <Search className="h-3.5 w-3.5" /> {loading ? 'Checking...' : 'Check Registration'}
          </button>

          {studentResult && (
            <div className="mt-4 rounded-lg border border-emerald-200 bg-emerald-50 p-4 text-sm">
              <div className="font-semibold text-emerald-900">{studentResult.candidateName} ({studentResult.rollNo})</div>
              <div className="mt-1 text-xs text-emerald-800">
                Father: {studentResult.fatherName} | Course: {studentResult.courseName} | Period: {studentResult.periodFromTo}
              </div>
              <div className="mt-2 text-xs font-medium text-emerald-900">{studentResult.statusMessage}</div>
              <div className="mt-1 text-xs text-emerald-800">
                Admit Card Eligible: {studentResult.isAdmitEligible ? 'Yes' : 'No'} | Project Submitted: {studentResult.isProjectSubmitted ? 'Yes' : 'No'}
              </div>
            </div>
          )}
        </form>
      )}

      {tab === 'result' && (
        <form onSubmit={handleResultVerify} className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">Roll Number</label>
            <input
              type="text"
              required
              value={rollNo}
              onChange={(e) => setRollNo(e.target.value)}
              placeholder="e.g. PC/UP/LKO/2026/001"
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <button
            type="submit"
            disabled={loading}
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-60"
          >
            <Search className="h-3.5 w-3.5" /> {loading ? 'Searching...' : 'Verify Result'}
          </button>

          {examResult && (
            <div className="mt-4 rounded-lg border border-blue-200 bg-blue-50 p-4 text-sm">
              <div className="font-semibold text-blue-950">{examResult.candidateName} ({examResult.rollNo})</div>
              <div className="mt-1 text-xs text-blue-900">
                Course: {examResult.courseName} | Father: {examResult.fatherName}
              </div>
              <div className="mt-2 grid grid-cols-3 gap-2 rounded bg-white p-3 text-xs">
                <div><span className="text-slate-500">Total Marks:</span> <strong>{examResult.total ?? '—'}</strong></div>
                <div><span className="text-slate-500">Percentage:</span> <strong>{examResult.percentage ?? '—'}%</strong></div>
                <div><span className="text-slate-500">Division:</span> <strong>{examResult.divisions ?? '—'}</strong></div>
              </div>
            </div>
          )}
        </form>
      )}

      {tab === 'hardware' && (
        <form onSubmit={handleHardwareVerify} className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">Hardware Service Ticket ID (HID)</label>
            <input
              type="number"
              required
              min={1}
              value={hardwareId}
              onChange={(e) => setHardwareId(e.target.value)}
              placeholder="e.g. 1"
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <button
            type="submit"
            disabled={loading}
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-60"
          >
            <Search className="h-3.5 w-3.5" /> {loading ? 'Checking...' : 'Check Hardware Status'}
          </button>

          {hwResult && (
            <div className="mt-4 rounded-lg border border-slate-200 bg-slate-50 p-4 text-sm">
              <div className="font-semibold text-slate-900">
                {hwResult.customerName} — {hwResult.productItemName} ({hwResult.hid})
              </div>
              <div className="mt-1 text-xs text-slate-700">
                Status: <strong>{hwResult.productStatus}</strong> | Warranty: {hwResult.warrantyStatus}
              </div>
              <div className="mt-1 text-xs text-slate-600">
                Charged: Rs. {hwResult.amountCharged} | Received: Rs. {hwResult.amountReceived} | Due: Rs. {hwResult.dueAmount}
              </div>
            </div>
          )}
        </form>
      )}
    </div>
  );
};
