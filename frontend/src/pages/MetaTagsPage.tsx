import type { ColumnDef } from '@tanstack/react-table';
import { Pencil, Plus, Trash2 } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { MetaTagRecord } from '../types/api';

export const MetaTagsPage: React.FC = () => {
  const [tags, setTags] = useState<MetaTagRecord[]>([]);
  const [editId, setEditId] = useState<number | null>(null);
  const [page, setPage] = useState('');
  const [title, setTitle] = useState('');
  const [keywords, setKeywords] = useState('');
  const [descriptions, setDescriptions] = useState('');

  const load = useCallback(async () => {
    const { data } = await http.get<MetaTagRecord[]>('/metatags/all');
    setTags(data);
  }, []);

  useEffect(() => {
    load().catch(() => setTags([]));
  }, [load]);

  const reset = () => {
    setEditId(null);
    setPage('');
    setTitle('');
    setKeywords('');
    setDescriptions('');
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    const payload = { page, title, keywords, descriptions };
    if (editId) {
      await http.put(`/metatags/${editId}`, payload);
    } else {
      await http.post('/metatags', payload);
    }
    reset();
    await load();
  };

  const handleDelete = useCallback(
    async (id: number) => {
      await http.delete(`/metatags/${id}`);
      await load();
    },
    [load],
  );

  const columns = useMemo<ColumnDef<MetaTagRecord, unknown>[]>(
    () => [
      { accessorKey: 'page', header: 'Page Slug' },
      { accessorKey: 'title', header: 'SEO Title' },
      { accessorKey: 'keywords', header: 'Keywords' },
      {
        id: 'actions',
        header: 'Actions',
        cell: ({ row }) => (
          <div className="flex items-center gap-2">
            <button
              type="button"
              onClick={() => {
                setEditId(row.original.id);
                setPage(row.original.page);
                setTitle(row.original.title);
                setKeywords(row.original.keywords);
                setDescriptions(row.original.descriptions);
              }}
              className="inline-flex items-center gap-1 rounded px-2 py-1 text-xs text-blue-600 hover:bg-blue-50"
            >
              <Pencil className="h-3.5 w-3.5" /> Edit
            </button>
            <button
              type="button"
              onClick={() => handleDelete(row.original.id)}
              className="inline-flex items-center gap-1 rounded px-2 py-1 text-xs text-red-600 hover:bg-red-50"
            >
              <Trash2 className="h-3.5 w-3.5" /> Delete
            </button>
          </div>
        ),
      },
    ],
    [handleDelete],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">SEO MetaTags Management</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/metaTagsPage.aspx and MasterPage.master.</p>
      </div>

      <form onSubmit={handleSubmit} className="grid gap-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm sm:grid-cols-2">
        <input
          type="text"
          required
          placeholder="Page key (e.g. default.aspx or courses)"
          value={page}
          onChange={(e) => setPage(e.target.value)}
          className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
        />
        <input
          type="text"
          required
          placeholder="Page Title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
        />
        <input
          type="text"
          placeholder="Keywords"
          value={keywords}
          onChange={(e) => setKeywords(e.target.value)}
          className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
        />
        <input
          type="text"
          placeholder="Meta Description"
          value={descriptions}
          onChange={(e) => setDescriptions(e.target.value)}
          className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
        />
        <div className="flex gap-2 sm:col-span-2">
          <button type="submit" className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> {editId ? 'Update MetaTag' : 'Save MetaTag'}
          </button>
          {editId && (
            <button type="button" onClick={reset} className="rounded-lg border border-slate-300 px-3 py-2 text-xs">
              Cancel Edit
            </button>
          )}
        </div>
      </form>

      <DataTable data={tags} columns={columns} searchPlaceholder="Search page slug or title..." />
    </div>
  );
};
