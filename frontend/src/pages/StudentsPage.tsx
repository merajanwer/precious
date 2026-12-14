import type { ColumnDef } from '@tanstack/react-table';
import { BadgeCheck, IdCard, Pencil, Plus, Printer, Trash2, X } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type {
  CityItem,
  CourseCatalogItem,
  CreateStudentResponse,
  StateItem,
  StudentDetail,
  StudentSummary,
  VillageItem,
} from '../types/api';

export const StudentsPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';

  const [students, setStudents] = useState<StudentSummary[]>([]);
  const [courses, setCourses] = useState<CourseCatalogItem[]>([]);
  const [states, setStates] = useState<StateItem[]>([]);
  const [cities, setCities] = useState<CityItem[]>([]);
  const [villages, setVillages] = useState<VillageItem[]>([]);
  const [courseFilter, setCourseFilter] = useState<string>('');
  const [verifiedFilter, setVerifiedFilter] = useState<string>('');

  const [createdBanner, setCreatedBanner] = useState<CreateStudentResponse | null>(null);
  const [modalOpen, setModalOpen] = useState(false);
  const [editId, setEditId] = useState<number | null>(null);
  const [icardStudent, setIcardStudent] = useState<StudentDetail | null>(null);

  // Registration Form Fields
  const [candidateName, setCandidateName] = useState('');
  const [fatherName, setFatherName] = useState('');
  const [motherName, setMotherName] = useState('');
  const [dateOfBirth, setDateOfBirth] = useState('');
  const [studentHomeNo, setStudentHomeNo] = useState('');
  const [email, setEmail] = useState('');
  const [courseId, setCourseId] = useState<number>(1);
  const [periodFromTo, setPeriodFromTo] = useState('JAN-2026-DEC-2026');
  const [totalFee, setTotalFee] = useState('12000');
  const [downPaymentPaid, setDownPaymentPaid] = useState('3000');
  const [postalAddress, setPostalAddress] = useState('');
  const [stateId, setStateId] = useState<number>(1);
  const [cityId, setCityId] = useState<number>(1);
  const [villageId, setVillageId] = useState<number>(1);

  const loadStudents = useCallback(async () => {
    const params: Record<string, string | boolean> = {};
    if (courseFilter) params.courseId = courseFilter;
    if (verifiedFilter !== '') params.isVerified = verifiedFilter === 'true';
    const { data } = await http.get<StudentSummary[]>('/students', { params });
    setStudents(data);
  }, [courseFilter, verifiedFilter]);

  useEffect(() => {
    loadStudents().catch(() => setStudents([]));
  }, [loadStudents]);

  useEffect(() => {
    http.get<CourseCatalogItem[]>('/courses').then((r) => {
      setCourses(r.data);
      if (r.data.length > 0) setCourseId(r.data[0].courseId);
    }).catch(() => {});
    http.get<StateItem[]>('/geo/states').then((r) => {
      setStates(r.data);
      if (r.data.length > 0) setStateId(r.data[0].id);
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!stateId) return;
    http.get<CityItem[]>('/geo/cities', { params: { stateId } }).then((r) => {
      setCities(r.data);
      if (r.data.length > 0) setCityId(r.data[0].cid);
    }).catch(() => {});
  }, [stateId]);

  useEffect(() => {
    if (!cityId) return;
    http.get<VillageItem[]>('/geo/villages', { params: { cityId } }).then((r) => {
      setVillages(r.data);
      if (r.data.length > 0) setVillageId(r.data[0].vid);
    }).catch(() => {});
  }, [cityId]);

  const openNew = () => {
    setEditId(null);
    setCandidateName('');
    setFatherName('');
    setMotherName('');
    setDateOfBirth('');
    setStudentHomeNo('');
    setEmail('');
    setPostalAddress('');
    setModalOpen(true);
  };

  const openEdit = useCallback(async (id: number) => {
    const { data } = await http.get<StudentDetail>(`/students/${id}`);
    setEditId(data.studentId);
    setCandidateName(data.candidateName);
    setFatherName(data.fatherName);
    setMotherName(data.motherName);
    setDateOfBirth(data.dateOfBirth);
    setStudentHomeNo(data.studentHomeNo);
    setEmail(data.email);
    setCourseId(data.courseId ?? 1);
    setPeriodFromTo(data.periodFromTo);
    setTotalFee(data.totalFee);
    setDownPaymentPaid(data.downPaymentPaid);
    setPostalAddress(data.postalAddress);
    if (data.fid) setStateId(data.fid);
    if (data.fcid) setCityId(data.fcid);
    if (data.fvid) setVillageId(data.fvid);
    setModalOpen(true);
  }, []);

  const openIcard = useCallback(async (id: number) => {
    const { data } = await http.get<StudentDetail>(`/students/${id}`);
    setIcardStudent(data);
  }, []);

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    const payload = {
      candidateName,
      fatherName,
      motherName,
      dateOfBirth,
      studentHomeNo,
      email,
      courseId,
      periodFromTo,
      totalFee,
      downPaymentPaid,
      postalAddress,
      stateId,
      cityId,
      villageId,
      fid: stateId,
      fcid: cityId,
      fvid: user?.role === 'Franchisee' ? user.villageId : villageId,
    };

    if (editId) {
      await http.put(`/students/${editId}`, payload);
      setCreatedBanner(null);
    } else {
      const { data } = await http.post<CreateStudentResponse>('/students', payload);
      setCreatedBanner(data);
    }
    setModalOpen(false);
    await loadStudents();
  };

  const handleVerify = useCallback(
    async (studentId: number, current: boolean) => {
      await http.patch(`/students/${studentId}/verify`, null, { params: { isVerified: !current } });
      await loadStudents();
    },
    [loadStudents],
  );

  const handleDelete = useCallback(
    async (studentId: number) => {
      await http.delete(`/students/${studentId}`);
      await loadStudents();
    },
    [loadStudents],
  );

  const columns = useMemo<ColumnDef<StudentSummary, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No' },
      { accessorKey: 'candidateName', header: 'Candidate Name' },
      { accessorKey: 'fatherName', header: 'Father Name' },
      { accessorKey: 'courseEnrolled', header: 'Course' },
      { accessorKey: 'centerName', header: 'Center' },
      {
        accessorKey: 'isShow',
        header: 'Status',
        cell: ({ getValue }) =>
          getValue<boolean>() ? (
            <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">Verified</span>
          ) : (
            <span className="rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-700">Pending</span>
          ),
      },
      {
        id: 'actions',
        header: 'Actions',
        cell: ({ row }) => (
          <div className="flex flex-wrap items-center gap-2">
            <button type="button" onClick={() => openIcard(row.original.studentId)} className="inline-flex items-center gap-1 text-xs text-indigo-600">
              <IdCard className="h-3.5 w-3.5" /> I-Card
            </button>
            <button type="button" onClick={() => openEdit(row.original.studentId)} className="inline-flex items-center gap-1 text-xs text-blue-600">
              <Pencil className="h-3.5 w-3.5" /> Edit
            </button>
            {isStaff && (
              <button
                type="button"
                onClick={() => handleVerify(row.original.studentId, row.original.isShow)}
                className="inline-flex items-center gap-1 text-xs text-emerald-600"
              >
                <BadgeCheck className="h-3.5 w-3.5" /> {row.original.isShow ? 'Unverify' : 'Verify'}
              </button>
            )}
            <button type="button" onClick={() => handleDelete(row.original.studentId)} className="inline-flex items-center gap-1 text-xs text-red-600">
              <Trash2 className="h-3.5 w-3.5" /> Delete
            </button>
          </div>
        ),
      },
    ],
    [handleDelete, handleVerify, isStaff, openEdit, openIcard],
  );

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-xl font-bold text-slate-900">Student Admissions & Lifecycle</h1>
          <p className="text-xs text-slate-500">
            Role-isolated directory replacing Admin/StudentRegistration.aspx, Admin/showstudent.aspx, and franchisee/showstudent.aspx.
          </p>
        </div>
        <button
          type="button"
          onClick={openNew}
          className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
        >
          <Plus className="h-4 w-4" /> Register Student
        </button>
      </div>

      {createdBanner && (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50 p-4 text-xs text-emerald-900">
          <div className="font-bold">Student Registered Successfully!</div>
          <div className="mt-1">
            Roll No: <strong>{createdBanner.rollNo}</strong> | Form No: <strong>{createdBanner.formNo}</strong> | Serial No: <strong>{createdBanner.serialNo}</strong> | Initial Portal Password: <strong className="rounded bg-white px-1.5 py-0.5">{createdBanner.initialPassword}</strong>
          </div>
        </div>
      )}

      <div className="flex flex-wrap gap-3">
        <select value={courseFilter} onChange={(e) => setCourseFilter(e.target.value)} className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm">
          <option value="">All Courses</option>
          {courses.map((c) => (
            <option key={c.courseId} value={c.courseId}>{c.courseName}</option>
          ))}
        </select>
        <select value={verifiedFilter} onChange={(e) => setVerifiedFilter(e.target.value)} className="rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm">
          <option value="">All Statuses</option>
          <option value="true">Verified Only</option>
          <option value="false">Pending Verification</option>
        </select>
      </div>

      <DataTable data={students} columns={columns} searchPlaceholder="Search Roll No, Candidate Name, Mobile..." />

      {modalOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <form onSubmit={handleSave} className="max-h-[90vh] w-full max-w-2xl space-y-3 overflow-y-auto rounded-xl bg-white p-6 shadow-xl">
            <div className="flex items-center justify-between">
              <h2 className="text-base font-bold text-slate-900">{editId ? 'Edit Student Record' : 'Register New Student'}</h2>
              <button type="button" onClick={() => setModalOpen(false)}><X className="h-4 w-4" /></button>
            </div>
            <div className="grid gap-3 sm:grid-cols-2">
              <input required placeholder="Candidate Name" value={candidateName} onChange={(e) => setCandidateName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input required placeholder="Father Name" value={fatherName} onChange={(e) => setFatherName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input placeholder="Mother Name" value={motherName} onChange={(e) => setMotherName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input required placeholder="Date of Birth (YYYY-MM-DD)" value={dateOfBirth} onChange={(e) => setDateOfBirth(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input required placeholder="Student Mobile" value={studentHomeNo} onChange={(e) => setStudentHomeNo(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input type="email" placeholder="Email Address" value={email} onChange={(e) => setEmail(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <select value={courseId} onChange={(e) => setCourseId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
                {courses.map((c) => (
                  <option key={c.courseId} value={c.courseId}>{c.courseName} — {c.courseFullName}</option>
                ))}
              </select>
              <input placeholder="Session Period (e.g. JAN-2026-DEC-2026)" value={periodFromTo} onChange={(e) => setPeriodFromTo(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input placeholder="Total Fee" value={totalFee} onChange={(e) => setTotalFee(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input placeholder="Down Payment Paid" value={downPaymentPaid} onChange={(e) => setDownPaymentPaid(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            </div>
            {user?.role !== 'Franchisee' && (
              <div className="grid gap-3 sm:grid-cols-3">
                <select value={stateId} onChange={(e) => setStateId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
                  {states.map((s) => <option key={s.id} value={s.id}>{s.stateName}</option>)}
                </select>
                <select value={cityId} onChange={(e) => setCityId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
                  {cities.map((c) => <option key={c.cid} value={c.cid}>{c.cityName}</option>)}
                </select>
                <select value={villageId} onChange={(e) => setVillageId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
                  {villages.map((v) => <option key={v.vid} value={v.vid}>{v.villageName}</option>)}
                </select>
              </div>
            )}
            <input placeholder="Postal Address" value={postalAddress} onChange={(e) => setPostalAddress(e.target.value)} className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            <div className="flex justify-end gap-2 pt-2">
              <button type="button" onClick={() => setModalOpen(false)} className="rounded-lg border border-slate-300 px-4 py-1.5 text-xs">Cancel</button>
              <button type="submit" className="rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">Save Student</button>
            </div>
          </form>
        </div>
      )}

      {icardStudent && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <div className="w-full max-w-md rounded-xl bg-white p-6 shadow-xl">
            <div className="mb-3 flex items-center justify-between print:hidden">
              <h2 className="text-sm font-bold text-slate-900">Student Identity Card</h2>
              <button type="button" onClick={() => setIcardStudent(null)}><X className="h-4 w-4" /></button>
            </div>
            <div className="rounded-xl border-2 border-slate-900 p-4">
              <div className="border-b border-slate-300 pb-2 text-center">
                <div className="text-sm font-bold text-slate-900">PRECIOUS COMPUTER PVT. LTD.</div>
                <div className="text-[11px] text-slate-500">STUDENT IDENTITY CARD</div>
              </div>
              <div className="mt-3 space-y-1.5 text-xs">
                <div><span className="text-slate-500">Roll No:</span> <strong>{icardStudent.rollNo}</strong></div>
                <div><span className="text-slate-500">Name:</span> <strong>{icardStudent.candidateName}</strong></div>
                <div><span className="text-slate-500">Father Name:</span> {icardStudent.fatherName}</div>
                <div><span className="text-slate-500">DOB:</span> {icardStudent.dateOfBirth}</div>
                <div><span className="text-slate-500">Course:</span> <strong>{icardStudent.courseEnrolled}</strong></div>
                <div><span className="text-slate-500">Session:</span> {icardStudent.periodFromTo}</div>
                <div><span className="text-slate-500">Center:</span> {icardStudent.centerName ?? 'Head Office'}</div>
              </div>
            </div>
            <div className="mt-4 flex justify-end gap-2 print:hidden">
              <button type="button" onClick={() => window.print()} className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                <Printer className="h-3.5 w-3.5" /> Print I-Card
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
