import type { ColumnDef } from '@tanstack/react-table';
import { PhoneCall, Plus, Presentation, Sparkles } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { LearnWithEarnItem, SeminarItem, TelecallingItem } from '../types/api';

type Tab = 'telecalling' | 'seminars' | 'lwes';

export const CrmAndSeminarsPage: React.FC = () => {
  const [tab, setTab] = useState<Tab>('telecalling');
  const [telecalling, setTelecalling] = useState<TelecallingItem[]>([]);
  const [seminars, setSeminars] = useState<SeminarItem[]>([]);
  const [lwes, setLwes] = useState<LearnWithEarnItem[]>([]);
  const [msg, setMsg] = useState<string | null>(null);

  // Telecalling form
  const [tName, setTName] = useState('');
  const [tContact, setTContact] = useState('');
  const [tCourse, setTCourse] = useState('ADCA');
  const [tResponse, setTResponse] = useState('');

  // Seminar form
  const [sSchool, setSSchool] = useState('');
  const [sCandidate, setSCandidate] = useState('');
  const [sContact, setSContact] = useState('');
  const [sInterest, setSInterest] = useState('CCC');

  // LWES form
  const [lName, setLName] = useState('');
  const [lMobile, setLMobile] = useState('');
  const [lState, setLState] = useState('Uttar Pradesh');

  const load = useCallback(async () => {
    const [tRes, sRes, lRes] = await Promise.all([
      http.get<TelecallingItem[]>('/crm/telecalling'),
      http.get<SeminarItem[]>('/crm/seminars'),
      http.get<LearnWithEarnItem[]>('/crm/lwes'),
    ]);
    setTelecalling(tRes.data);
    setSeminars(sRes.data);
    setLwes(lRes.data);
  }, []);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const addTele = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/crm/telecalling', {
      candidateName: tName,
      contactNo: tContact,
      courseOffered: tCourse,
      callingDate1: new Date().toISOString().slice(0, 10),
      response1: tResponse,
    });
    setTName('');
    setTContact('');
    setTResponse('');
    setMsg('Telecalling record saved.');
    await load();
  };

  const addSeminar = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/crm/seminars', {
      seminarDate: new Date().toISOString().slice(0, 10),
      schoolName: sSchool,
      candidateName: sCandidate,
      contactNo: sContact,
      interestedIn: sInterest,
    });
    setSSchool('');
    setSCandidate('');
    setSContact('');
    setMsg('Seminar participant logged.');
    await load();
  };

  const addLwes = async (e: React.FormEvent) => {
    e.preventDefault();
    const { data } = await http.post<{ employeeCode: string }>('/crm/lwes', {
      nameOfCandidate: lName,
      mobileNumber: lMobile,
      state: lState,
    });
    setLName('');
    setLMobile('');
    setMsg(`LWES member registered with ID: ${data.employeeCode}`);
    await load();
  };

  const teleCols = useMemo<ColumnDef<TelecallingItem, unknown>[]>(
    () => [
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'contactNo', header: 'Mobile' },
      { accessorKey: 'courseOffered', header: 'Course' },
      { accessorKey: 'callingDate1', header: 'Call 1 Date' },
      { accessorKey: 'response1', header: 'Response 1' },
    ],
    [],
  );

  const semCols = useMemo<ColumnDef<SeminarItem, unknown>[]>(
    () => [
      { accessorKey: 'seminarDate', header: 'Date' },
      { accessorKey: 'schoolName', header: 'School / College' },
      { accessorKey: 'candidateName', header: 'Student' },
      { accessorKey: 'contactNo', header: 'Contact' },
      { accessorKey: 'interestedIn', header: 'Interest' },
    ],
    [],
  );

  const lwesCols = useMemo<ColumnDef<LearnWithEarnItem, unknown>[]>(
    () => [
      { accessorKey: 'employeeId', header: 'LWES Code' },
      { accessorKey: 'nameOfCandidate', header: 'Candidate' },
      { accessorKey: 'mobileNumber', header: 'Mobile' },
      { accessorKey: 'state', header: 'State' },
      { accessorKey: 'remarks', header: 'Remarks' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Telecalling, Seminars & Learn With Earn (LWES)</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/tellecalling.aspx, SeminarDataSource.aspx, and LWESRegistrationForm.aspx.</p>
      </div>

      <div className="grid max-w-xl grid-cols-3 gap-2 rounded-xl bg-slate-200/70 p-1">
        <button type="button" onClick={() => setTab('telecalling')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'telecalling' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <PhoneCall className="h-3.5 w-3.5" /> Telecalling
        </button>
        <button type="button" onClick={() => setTab('seminars')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'seminars' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <Presentation className="h-3.5 w-3.5" /> Seminars
        </button>
        <button type="button" onClick={() => setTab('lwes')} className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${tab === 'lwes' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'}`}>
          <Sparkles className="h-3.5 w-3.5" /> LWES Program
        </button>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      {tab === 'telecalling' && (
        <div className="space-y-4">
          <form onSubmit={addTele} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-4">
            <input required placeholder="Candidate Name" value={tName} onChange={(e) => setTName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Contact No" value={tContact} onChange={(e) => setTContact(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input placeholder="Course Offered" value={tCourse} onChange={(e) => setTCourse(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input placeholder="Call Response" value={tResponse} onChange={(e) => setTResponse(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Add Call Log
              </button>
            </div>
          </form>
          <DataTable data={telecalling} columns={teleCols} searchPlaceholder="Search telecalling lead..." />
        </div>
      )}

      {tab === 'seminars' && (
        <div className="space-y-4">
          <form onSubmit={addSeminar} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-4">
            <input required placeholder="School / College" value={sSchool} onChange={(e) => setSSchool(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Candidate Name" value={sCandidate} onChange={(e) => setSCandidate(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Contact No" value={sContact} onChange={(e) => setSContact(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input placeholder="Interested Course" value={sInterest} onChange={(e) => setSInterest(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Save Seminar Entry
              </button>
            </div>
          </form>
          <DataTable data={seminars} columns={semCols} searchPlaceholder="Search school or student..." />
        </div>
      )}

      {tab === 'lwes' && (
        <div className="space-y-4">
          <form onSubmit={addLwes} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-3">
            <input required placeholder="Candidate Name" value={lName} onChange={(e) => setLName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Mobile Number" value={lMobile} onChange={(e) => setLMobile(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input placeholder="State" value={lState} onChange={(e) => setLState(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <div>
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Plus className="h-3.5 w-3.5" /> Register LWES Member
              </button>
            </div>
          </form>
          <DataTable data={lwes} columns={lwesCols} searchPlaceholder="Search LWES code or name..." />
        </div>
      )}
    </div>
  );
};
