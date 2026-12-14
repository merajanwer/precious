import type { ColumnDef } from '@tanstack/react-table';
import { MessageSquarePlus } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { StudentEnquiry } from '../types/api';

export const EnquiriesPage: React.FC = () => {
  const [enquiries, setEnquiries] = useState<StudentEnquiry[]>([]);
  const [editing, setEditing] = useState<StudentEnquiry | null>(null);
  const [follow1, setFollow1] = useState('');
  const [follow2, setFollow2] = useState('');
  const [follow3, setFollow3] = useState('');

  const load = useCallback(async () => {
    const { data } = await http.get<StudentEnquiry[]>('/enquiries');
    setEnquiries(data);
  }, []);

  useEffect(() => {
    load().catch(() => setEnquiries([]));
  }, [load]);

  const openFollowUp = (item: StudentEnquiry) => {
    setEditing(item);
    setFollow1(item.follow1 ?? '');
    setFollow2(item.follow2 ?? '');
    setFollow3(item.follow3 ?? '');
  };

  const saveFollowUp = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!editing) return;
    const today = new Date().toISOString().slice(0, 10);
    await http.put(`/enquiries/${editing.sid}/followups`, {
      follow1,
      date1: follow1 ? editing.date1 || today : editing.date1,
      follow2,
      date2: follow2 ? editing.date2 || today : editing.date2,
      follow3,
      date3: follow3 ? editing.date3 || today : editing.date3,
    });
    setEditing(null);
    await load();
  };

  const columns = useMemo<ColumnDef<StudentEnquiry, unknown>[]>(
    () => [
      { accessorKey: 'sid', header: 'ID' },
      { accessorKey: 'candidateName', header: 'Candidate' },
      { accessorKey: 'contact', header: 'Mobile' },
      { accessorKey: 'course', header: 'Course' },
      { accessorKey: 'dateEnquire', header: 'Enquiry Date' },
      { accessorKey: 'follow1', header: 'Follow-up 1' },
      {
        id: 'actions',
        header: 'Manage',
        cell: ({ row }) => (
          <button
            type="button"
            onClick={() => openFollowUp(row.original)}
            className="inline-flex items-center gap-1 rounded px-2.5 py-1 text-xs font-medium text-blue-600 hover:bg-blue-50"
          >
            <MessageSquarePlus className="h-3.5 w-3.5" /> Follow-up
          </button>
        ),
      },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Student Enquiries & Follow-ups</h1>
        <p className="text-xs text-slate-500">Migrated from legacy stuenquire & Enquiry counseling registers.</p>
      </div>

      <DataTable data={enquiries} columns={columns} searchPlaceholder="Search candidate, mobile, course..." />

      {editing && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4">
          <form onSubmit={saveFollowUp} className="w-full max-w-md space-y-3 rounded-xl bg-white p-6 shadow-xl">
            <h2 className="text-base font-bold text-slate-900">Counselor Follow-ups: {editing.candidateName}</h2>
            <input
              type="text"
              placeholder="Follow-up 1 Note"
              value={follow1}
              onChange={(e) => setFollow1(e.target.value)}
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <input
              type="text"
              placeholder="Follow-up 2 Note"
              value={follow2}
              onChange={(e) => setFollow2(e.target.value)}
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <input
              type="text"
              placeholder="Follow-up 3 Note"
              value={follow3}
              onChange={(e) => setFollow3(e.target.value)}
              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <div className="flex justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setEditing(null)}
                className="rounded-lg border border-slate-300 px-3 py-1.5 text-xs font-medium"
              >
                Cancel
              </button>
              <button type="submit" className="rounded-lg bg-blue-600 px-4 py-1.5 text-xs font-semibold text-white">
                Save Follow-ups
              </button>
            </div>
          </form>
        </div>
      )}
    </div>
  );
};
