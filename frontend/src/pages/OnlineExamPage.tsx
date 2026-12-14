import type { ColumnDef } from '@tanstack/react-table';
import { Award, Clock, Play, Send } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { OnlineExamSubmissionResult, OnlineResultSummary, PaperItem, StartOnlineExamResponse } from '../types/api';

export const OnlineExamPage: React.FC = () => {
  const [papers, setPapers] = useState<PaperItem[]>([]);
  const [history, setHistory] = useState<OnlineResultSummary[]>([]);
  const [selectedPid, setSelectedPid] = useState<number>(1);
  const [session, setSession] = useState<StartOnlineExamResponse | null>(null);
  const [answers, setAnswers] = useState<Record<number, string>>({});
  const [secondsLeft, setSecondsLeft] = useState<number>(0);
  const [submission, setSubmission] = useState<OnlineExamSubmissionResult | null>(null);

  const loadMeta = useCallback(async () => {
    const [pRes, hRes] = await Promise.all([
      http.get<PaperItem[]>('/courses/papers'),
      http.get<OnlineResultSummary[]>('/online-exam/results'),
    ]);
    setPapers(pRes.data);
    setHistory(hRes.data);
    if (pRes.data.length > 0 && selectedPid === 1) setSelectedPid(pRes.data[0].pid);
  }, [selectedPid]);

  useEffect(() => {
    loadMeta().catch(() => {});
  }, [loadMeta]);

  const handleSubmit = useCallback(async () => {
    if (!session) return;
    const payload = {
      answers: Object.entries(answers).map(([questId, selectedOption]) => ({
        questId: Number(questId),
        selectedOption,
      })),
    };
    const { data } = await http.post<OnlineExamSubmissionResult>(`/online-exam/papers/${session.paperId}/submit`, payload);
    setSubmission(data);
    setSession(null);
    await loadMeta();
  }, [answers, loadMeta, session]);

  useEffect(() => {
    if (!session || secondsLeft <= 0) return;
    const id = window.setInterval(() => {
      setSecondsLeft((prev) => {
        if (prev <= 1) {
          window.clearInterval(id);
          handleSubmit().catch(() => {});
          return 0;
        }
        return prev - 1;
      });
    }, 1000);
    return () => window.clearInterval(id);
  }, [handleSubmit, secondsLeft, session]);

  const startExam = async () => {
    setSubmission(null);
    setAnswers({});
    const { data } = await http.post<StartOnlineExamResponse>(`/online-exam/papers/${selectedPid}/start`);
    setSession(data);
    setSecondsLeft(Math.max(60, data.durationMinutes * 60));
  };

  const formatTime = (sec: number) => {
    const m = Math.floor(sec / 60);
    const s = sec % 60;
    return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
  };

  const historyCols = useMemo<ColumnDef<OnlineResultSummary, unknown>[]>(
    () => [
      { accessorKey: 'rollNo', header: 'Roll No / Email' },
      { accessorKey: 'paperName', header: 'Paper' },
      { accessorKey: 'marks', header: 'Score' },
      { accessorKey: 'status', header: 'Status' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Online Examination Runner</h1>
        <p className="text-xs text-slate-500">Migrated from OnlineExam/questionPaper.aspx and GoToResult.aspx with server-side grading.</p>
      </div>

      {submission && (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50 p-5 text-sm text-emerald-950">
          <div className="flex items-center gap-2 font-bold">
            <Award className="h-5 w-5 text-emerald-600" />
            <span>Exam Submitted — {submission.paperName}</span>
          </div>
          <div className="mt-2 grid gap-2 text-xs sm:grid-cols-4">
            <div>Candidate: <strong>{submission.candidateIdentifier}</strong></div>
            <div>Score: <strong>{submission.score} / {submission.totalQuestions}</strong></div>
            <div>Percentage: <strong>{submission.percentage}%</strong></div>
            <div>Status: <strong>{submission.status}</strong></div>
          </div>
        </div>
      )}

      {!session ? (
        <div className="flex flex-wrap items-center gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <select
            value={selectedPid}
            onChange={(e) => setSelectedPid(Number(e.target.value))}
            className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
          >
            {papers.map((p) => (
              <option key={p.pid} value={p.pid}>
                {p.paperName} ({p.time || 30} mins)
              </option>
            ))}
          </select>
          <button
            type="button"
            onClick={startExam}
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
          >
            <Play className="h-3.5 w-3.5" /> Start Online Exam
          </button>
        </div>
      ) : (
        <div className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="flex flex-wrap items-center justify-between border-b border-slate-200 pb-3">
            <div>
              <h2 className="text-base font-bold text-slate-900">{session.paperName}</h2>
              <p className="text-xs text-slate-500">{session.questions.length} Questions</p>
            </div>
            <div className="inline-flex items-center gap-1.5 rounded-lg bg-amber-50 px-3 py-1.5 text-sm font-bold text-amber-800">
              <Clock className="h-4 w-4" /> {formatTime(secondsLeft)}
            </div>
          </div>

          {session.questions.length === 0 ? (
            <div className="py-6 text-center text-sm text-slate-500">No active questions found for this paper.</div>
          ) : (
            <div className="space-y-5">
              {session.questions.map((q, idx) => {
                const opts = [q.op1, q.op2, ...(q.paperOption === '4' ? [q.op3, q.op4] : [])].filter(
                  (x): x is string => Boolean(x),
                );
                return (
                  <div key={q.questId} className="rounded-lg border border-slate-200 p-4">
                    <div className="mb-2 text-sm font-semibold text-slate-900">
                      Q{idx + 1}. {q.question}
                    </div>
                    <div className="grid gap-2 sm:grid-cols-2">
                      {opts.map((opt) => (
                        <label key={opt} className="flex cursor-pointer items-center gap-2 rounded-lg border border-slate-200 px-3 py-2 text-xs hover:bg-slate-50">
                          <input
                            type="radio"
                            name={`q-${q.questId}`}
                            checked={answers[q.questId] === opt}
                            onChange={() => setAnswers((prev) => ({ ...prev, [q.questId]: opt }))}
                          />
                          <span>{opt}</span>
                        </label>
                      ))}
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          <div className="flex justify-end pt-2">
            <button
              type="button"
              onClick={handleSubmit}
              className="inline-flex items-center gap-1.5 rounded-lg bg-emerald-600 px-5 py-2 text-xs font-semibold text-white hover:bg-emerald-700"
            >
              <Send className="h-3.5 w-3.5" /> Finish & Submit Exam
            </button>
          </div>
        </div>
      )}

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Online Exam Attempts</h2>
        <DataTable data={history} columns={historyCols} searchPlaceholder="Search roll no or paper..." />
      </div>
    </div>
  );
};
