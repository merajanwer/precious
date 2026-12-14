import type { ColumnDef } from '@tanstack/react-table';
import { BookPlus, Link2, Pencil, Trash2 } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { CourseCatalogItem, CoursePaperMapping, PaperItem } from '../types/api';

export const CoursesAdminPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';

  const [courses, setCourses] = useState<CourseCatalogItem[]>([]);
  const [papers, setPapers] = useState<PaperItem[]>([]);
  const [selectedCourseId, setSelectedCourseId] = useState<number>(0);
  const [mappedPaperIds, setMappedPaperIds] = useState<number[]>([]);
  const [msg, setMsg] = useState<string | null>(null);

  // Course form
  const [editCourseId, setEditCourseId] = useState<number | null>(null);
  const [courseName, setCourseName] = useState('');
  const [courseFullName, setCourseFullName] = useState('');
  const [price, setPrice] = useState('6500');
  const [semester, setSemester] = useState('1 Semester');
  const [noOfMonths, setNoOfMonths] = useState('6');

  // Paper form
  const [editPaperId, setEditPaperId] = useState<number | null>(null);
  const [paperName, setPaperName] = useState('');
  const [paperTime, setPaperTime] = useState('60');
  const [noOfQuestion, setNoOfQuestion] = useState('50');
  const [orders, setOrders] = useState('1');
  const [examTime, setExamTime] = useState('10:00 AM');

  const loadAll = useCallback(async () => {
    const [cRes, pRes] = await Promise.all([
      http.get<CourseCatalogItem[]>('/courses'),
      http.get<PaperItem[]>('/courses/papers'),
    ]);
    setCourses(cRes.data);
    setPapers(pRes.data);
    if (cRes.data.length > 0 && selectedCourseId === 0) {
      setSelectedCourseId(cRes.data[0].courseId);
    }
  }, [selectedCourseId]);

  useEffect(() => {
    loadAll().catch(() => {});
  }, [loadAll]);

  useEffect(() => {
    if (!selectedCourseId) return;
    http
      .get<CoursePaperMapping[]>(`/courses/${selectedCourseId}/papers`)
      .then((r) => setMappedPaperIds(r.data.map((m) => m.pid)))
      .catch(() => setMappedPaperIds([]));
  }, [selectedCourseId]);

  const saveCourse = async (e: React.FormEvent) => {
    e.preventDefault();
    const payload = {
      courseName,
      courseFullName,
      price: price ? Number(price) : null,
      semester,
      noOfMonths: noOfMonths ? Number(noOfMonths) : null,
    };
    if (editCourseId) {
      await http.put(`/courses/${editCourseId}`, payload);
      setMsg('Course updated.');
    } else {
      await http.post('/courses', payload);
      setMsg('Course created.');
    }
    setEditCourseId(null);
    setCourseName('');
    setCourseFullName('');
    await loadAll();
  };

  const deleteCourse = useCallback(
    async (id: number) => {
      await http.delete(`/courses/${id}`);
      await loadAll();
    },
    [loadAll],
  );

  const savePaper = async (e: React.FormEvent) => {
    e.preventDefault();
    const payload = {
      paperName,
      time: paperTime ? Number(paperTime) : null,
      noOfQuestion: noOfQuestion ? Number(noOfQuestion) : null,
      orders: orders ? Number(orders) : null,
      examTime,
    };
    if (editPaperId) {
      await http.put(`/courses/papers/${editPaperId}`, payload);
      setMsg('Paper / timetable updated.');
    } else {
      await http.post('/courses/papers', payload);
      setMsg('Paper added.');
    }
    setEditPaperId(null);
    setPaperName('');
    await loadAll();
  };

  const deletePaper = useCallback(
    async (pid: number) => {
      await http.delete(`/courses/papers/${pid}`);
      await loadAll();
    },
    [loadAll],
  );

  const saveMapping = async () => {
    if (!selectedCourseId) return;
    await http.put(`/courses/${selectedCourseId}/papers`, { paperIds: mappedPaperIds });
    setMsg('Course-to-Paper timetable mapping saved.');
  };

  const togglePaper = (pid: number) => {
    setMappedPaperIds((prev) => (prev.includes(pid) ? prev.filter((x) => x !== pid) : [...prev, pid]));
  };

  const courseCols = useMemo<ColumnDef<CourseCatalogItem, unknown>[]>(
    () => [
      { accessorKey: 'courseName', header: 'Code' },
      { accessorKey: 'courseFullName', header: 'Full Name' },
      { accessorKey: 'price', header: 'Price' },
      { accessorKey: 'semester', header: 'Semester' },
      { accessorKey: 'noOfMonths', header: 'Months' },
      ...(isStaff
        ? [
            {
              id: 'actions',
              header: 'Actions',
              cell: ({ row }: { row: { original: CourseCatalogItem } }) => (
                <div className="flex gap-2">
                  <button
                    type="button"
                    onClick={() => {
                      setEditCourseId(row.original.courseId);
                      setCourseName(row.original.courseName);
                      setCourseFullName(row.original.courseFullName);
                      setPrice(String(row.original.price ?? ''));
                      setSemester(row.original.semester ?? '');
                      setNoOfMonths(String(row.original.noOfMonths ?? ''));
                    }}
                    className="inline-flex items-center gap-1 text-xs text-blue-600"
                  >
                    <Pencil className="h-3.5 w-3.5" /> Edit
                  </button>
                  {user?.role === 'Admin' && (
                    <button
                      type="button"
                      onClick={() => deleteCourse(row.original.courseId)}
                      className="inline-flex items-center gap-1 text-xs text-red-600"
                    >
                      <Trash2 className="h-3.5 w-3.5" /> Delete
                    </button>
                  )}
                </div>
              ),
            } as ColumnDef<CourseCatalogItem, unknown>,
          ]
        : []),
    ],
    [deleteCourse, isStaff, user?.role],
  );

  const paperCols = useMemo<ColumnDef<PaperItem, unknown>[]>(
    () => [
      { accessorKey: 'orders', header: 'Order' },
      { accessorKey: 'paperName', header: 'Paper Name' },
      { accessorKey: 'time', header: 'Minutes' },
      { accessorKey: 'noOfQuestion', header: 'Questions' },
      { accessorKey: 'examTime', header: 'Exam Slot' },
      ...(isStaff
        ? [
            {
              id: 'actions',
              header: 'Actions',
              cell: ({ row }: { row: { original: PaperItem } }) => (
                <div className="flex gap-2">
                  <button
                    type="button"
                    onClick={() => {
                      setEditPaperId(row.original.pid);
                      setPaperName(row.original.paperName);
                      setPaperTime(String(row.original.time ?? ''));
                      setNoOfQuestion(String(row.original.noOfQuestion ?? ''));
                      setOrders(String(row.original.orders ?? ''));
                      setExamTime(row.original.examTime ?? '');
                    }}
                    className="inline-flex items-center gap-1 text-xs text-blue-600"
                  >
                    <Pencil className="h-3.5 w-3.5" /> Edit
                  </button>
                  {user?.role === 'Admin' && (
                    <button
                      type="button"
                      onClick={() => deletePaper(row.original.pid)}
                      className="inline-flex items-center gap-1 text-xs text-red-600"
                    >
                      <Trash2 className="h-3.5 w-3.5" /> Delete
                    </button>
                  )}
                </div>
              ),
            } as ColumnDef<PaperItem, unknown>,
          ]
        : []),
    ],
    [deletePaper, isStaff, user?.role],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Courses, Papers & Timetable Management</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/CreateCourse.aspx and Admin/CreateTimeTable.aspx.</p>
      </div>

      {msg && <div className="rounded-lg border border-blue-200 bg-blue-50 px-4 py-2 text-xs font-medium text-blue-800">{msg}</div>}

      {isStaff && (
        <div className="grid gap-4 lg:grid-cols-2">
          <form onSubmit={saveCourse} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
              <BookPlus className="h-4 w-4 text-blue-600" />
              <span>{editCourseId ? 'Update Course' : 'Add New Course'}</span>
            </div>
            <div className="grid gap-2 sm:grid-cols-2">
              <input required placeholder="Code (e.g. ADCA)" value={courseName} onChange={(e) => setCourseName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input required placeholder="Full Course Name" value={courseFullName} onChange={(e) => setCourseFullName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="Price (INR)" value={price} onChange={(e) => setPrice(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Semester" value={semester} onChange={(e) => setSemester(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="Duration (Months)" value={noOfMonths} onChange={(e) => setNoOfMonths(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            </div>
            <div className="flex gap-2">
              <button type="submit" className="rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                {editCourseId ? 'Update Course' : 'Save Course'}
              </button>
              {editCourseId && (
                <button type="button" onClick={() => setEditCourseId(null)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-xs">
                  Cancel
                </button>
              )}
            </div>
          </form>

          <form onSubmit={savePaper} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
              <BookPlus className="h-4 w-4 text-emerald-600" />
              <span>{editPaperId ? 'Update Paper / Timetable' : 'Add Paper / Exam Subject'}</span>
            </div>
            <div className="grid gap-2 sm:grid-cols-2">
              <input required placeholder="Paper Name" value={paperName} onChange={(e) => setPaperName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm sm:col-span-2" />
              <input type="number" placeholder="Duration (Minutes)" value={paperTime} onChange={(e) => setPaperTime(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="No. of Questions" value={noOfQuestion} onChange={(e) => setNoOfQuestion(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="Display Order" value={orders} onChange={(e) => setOrders(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Exam Time Slot" value={examTime} onChange={(e) => setExamTime(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            </div>
            <div className="flex gap-2">
              <button type="submit" className="rounded-lg bg-emerald-600 px-4 py-1.5 text-xs font-semibold text-white">
                {editPaperId ? 'Update Paper' : 'Save Paper'}
              </button>
              {editPaperId && (
                <button type="button" onClick={() => setEditPaperId(null)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-xs">
                  Cancel
                </button>
              )}
            </div>
          </form>
        </div>
      )}

      {isStaff && (
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-3 flex flex-wrap items-center justify-between gap-3">
            <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
              <Link2 className="h-4 w-4 text-blue-600" />
              <span>Course-to-Paper Timetable Mapping</span>
            </div>
            <div className="flex items-center gap-2">
              <select
                value={selectedCourseId}
                onChange={(e) => setSelectedCourseId(Number(e.target.value))}
                className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
              >
                {courses.map((c) => (
                  <option key={c.courseId} value={c.courseId}>
                    {c.courseName} — {c.courseFullName}
                  </option>
                ))}
              </select>
              <button type="button" onClick={saveMapping} className="rounded-lg bg-slate-900 px-4 py-1.5 text-xs font-semibold text-white">
                Save Mapping
              </button>
            </div>
          </div>
          <div className="grid gap-2 sm:grid-cols-3">
            {papers.map((p) => (
              <label key={p.pid} className="flex items-center gap-2 rounded-lg border border-slate-200 px-3 py-2 text-xs">
                <input
                  type="checkbox"
                  checked={mappedPaperIds.includes(p.pid)}
                  onChange={() => togglePaper(p.pid)}
                />
                <span className="font-medium text-slate-800">{p.paperName}</span>
              </label>
            ))}
          </div>
        </div>
      )}

      <div className="space-y-4">
        <h2 className="text-base font-semibold text-slate-800">Courses Directory</h2>
        <DataTable data={courses} columns={courseCols} searchPlaceholder="Filter courses..." />
      </div>

      <div className="space-y-4">
        <h2 className="text-base font-semibold text-slate-800">Papers & Exam Timetable</h2>
        <DataTable data={papers} columns={paperCols} searchPlaceholder="Filter papers..." />
      </div>
    </div>
  );
};
