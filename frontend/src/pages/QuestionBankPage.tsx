import type { ColumnDef } from '@tanstack/react-table';
import { HelpCircle, Pencil, Plus, Trash2 } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { CourseCatalogItem, PaperItem, QuestionPaperItem } from '../types/api';

export const QuestionBankPage: React.FC = () => {
  const { user } = useAuth();
  const [questions, setQuestions] = useState<QuestionPaperItem[]>([]);
  const [courses, setCourses] = useState<CourseCatalogItem[]>([]);
  const [papers, setPapers] = useState<PaperItem[]>([]);

  const [editId, setEditId] = useState<number | null>(null);
  const [courseId, setCourseId] = useState<number>(1);
  const [pid, setPid] = useState<number>(1);
  const [paperOption, setPaperOption] = useState('4');
  const [question, setQuestion] = useState('');
  const [op1, setOp1] = useState('');
  const [op2, setOp2] = useState('');
  const [op3, setOp3] = useState('');
  const [op4, setOp4] = useState('');
  const [rightAns, setRightAns] = useState('');

  const load = useCallback(async () => {
    const [qRes, cRes, pRes] = await Promise.all([
      http.get<QuestionPaperItem[]>('/questions'),
      http.get<CourseCatalogItem[]>('/courses'),
      http.get<PaperItem[]>('/courses/papers'),
    ]);
    setQuestions(qRes.data);
    setCourses(cRes.data);
    setPapers(pRes.data);
    if (cRes.data.length > 0 && courseId === 1) setCourseId(cRes.data[0].courseId);
    if (pRes.data.length > 0 && pid === 1) setPid(pRes.data[0].pid);
  }, [courseId, pid]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const reset = () => {
    setEditId(null);
    setQuestion('');
    setOp1('');
    setOp2('');
    setOp3('');
    setOp4('');
    setRightAns('');
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    const payload = {
      courseId,
      pid,
      paperOption,
      question,
      op1,
      op2,
      op3: paperOption === '4' ? op3 : null,
      op4: paperOption === '4' ? op4 : null,
      rightAns,
    };
    if (editId) {
      await http.put(`/questions/${editId}`, payload);
    } else {
      await http.post('/questions', payload);
    }
    reset();
    await load();
  };

  const handleDelete = useCallback(
    async (id: number) => {
      await http.delete(`/questions/${id}`);
      await load();
    },
    [load],
  );

  const columns = useMemo<ColumnDef<QuestionPaperItem, unknown>[]>(
    () => [
      { accessorKey: 'courseName', header: 'Course' },
      { accessorKey: 'paperName', header: 'Paper' },
      { accessorKey: 'question', header: 'Question' },
      { accessorKey: 'rightAns', header: 'Correct Answer' },
      {
        id: 'actions',
        header: 'Actions',
        cell: ({ row }) => (
          <div className="flex gap-2">
            <button
              type="button"
              onClick={() => {
                setEditId(row.original.questId);
                setCourseId(row.original.courseId ?? 1);
                setPid(row.original.pid ?? 1);
                setPaperOption(row.original.paperOption || '4');
                setQuestion(row.original.question);
                setOp1(row.original.op1);
                setOp2(row.original.op2);
                setOp3(row.original.op3 ?? '');
                setOp4(row.original.op4 ?? '');
                setRightAns(row.original.rightAns);
              }}
              className="inline-flex items-center gap-1 text-xs text-blue-600"
            >
              <Pencil className="h-3.5 w-3.5" /> Edit
            </button>
            {user?.role === 'Admin' && (
              <button
                type="button"
                onClick={() => handleDelete(row.original.questId)}
                className="inline-flex items-center gap-1 text-xs text-red-600"
              >
                <Trash2 className="h-3.5 w-3.5" /> Delete
              </button>
            )}
          </div>
        ),
      },
    ],
    [handleDelete, user?.role],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">MCQ Question Bank</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/CreatePaper.aspx, Admin/ShowQuestion.aspx, and franchisee/CreatePaper.aspx.</p>
      </div>

      <form onSubmit={handleSave} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
        <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
          <HelpCircle className="h-4 w-4 text-blue-600" />
          <span>{editId ? 'Update Question' : 'Add Question to Bank'}</span>
        </div>
        <div className="grid gap-3 sm:grid-cols-3">
          <select value={courseId} onChange={(e) => setCourseId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
            {courses.map((c) => <option key={c.courseId} value={c.courseId}>{c.courseName}</option>)}
          </select>
          <select value={pid} onChange={(e) => setPid(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
            {papers.map((p) => <option key={p.pid} value={p.pid}>{p.paperName}</option>)}
          </select>
          <select value={paperOption} onChange={(e) => setPaperOption(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
            <option value="4">4 Options (MCQ)</option>
            <option value="2">2 Options (True / False)</option>
          </select>
        </div>
        <textarea required rows={2} placeholder="Question text" value={question} onChange={(e) => setQuestion(e.target.value)} className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm" />
        <div className="grid gap-3 sm:grid-cols-2">
          <input required placeholder="Option 1" value={op1} onChange={(e) => setOp1(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
          <input required placeholder="Option 2" value={op2} onChange={(e) => setOp2(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
          {paperOption === '4' && (
            <>
              <input placeholder="Option 3" value={op3} onChange={(e) => setOp3(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
              <input placeholder="Option 4" value={op4} onChange={(e) => setOp4(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            </>
          )}
        </div>
        <div className="flex flex-wrap items-center gap-3">
          <input required placeholder="Exact Correct Answer Text" value={rightAns} onChange={(e) => setRightAns(e.target.value)} className="flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm" />
          <button type="submit" className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> {editId ? 'Update Question' : 'Save Question'}
          </button>
          {editId && (
            <button type="button" onClick={reset} className="rounded-lg border border-slate-300 px-3 py-2 text-xs">Cancel</button>
          )}
        </div>
      </form>

      <DataTable data={questions} columns={columns} searchPlaceholder="Search question or paper..." />
    </div>
  );
};
