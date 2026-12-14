import type { ColumnDef } from '@tanstack/react-table';
import { ArrowRight, Award, BookOpen, ShieldCheck } from 'lucide-react';
import React, { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { http } from '../api/http';
import { DataTable } from '../components/DataTable';
import type { CourseCatalogItem } from '../types/api';

export const PublicHomePage: React.FC = () => {
  const [courses, setCourses] = useState<CourseCatalogItem[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    http
      .get<CourseCatalogItem[]>('/public/courses')
      .then((res) => setCourses(res.data))
      .catch(() => setCourses([]))
      .finally(() => setLoading(false));
  }, []);

  const columns = useMemo<ColumnDef<CourseCatalogItem, unknown>[]>(
    () => [
      { accessorKey: 'courseName', header: 'Code' },
      { accessorKey: 'courseFullName', header: 'Course Title' },
      { accessorKey: 'semester', header: 'Schedule' },
      {
        accessorKey: 'noOfMonths',
        header: 'Duration',
        cell: ({ getValue }) => (getValue<number | null>() ? `${getValue<number>()} months` : '—'),
      },
      {
        accessorKey: 'price',
        header: 'Fee (INR)',
        cell: ({ getValue }) => (getValue<number | null>() ? `Rs. ${getValue<number>()}` : 'Contact Center'),
      },
    ],
    [],
  );

  return (
    <div className="space-y-8">
      <section className="rounded-2xl bg-slate-900 p-8 text-white shadow-lg">
        <div className="max-w-2xl space-y-3">
          <div className="inline-flex items-center gap-1.5 rounded-full bg-blue-600/20 px-3 py-1 text-xs font-semibold text-blue-300">
            <ShieldCheck className="h-3.5 w-3.5" /> Fast Online Portal
          </div>
          <h1 className="text-3xl font-bold tracking-tight">Precious Computer Education & Center Network</h1>
          <p className="text-sm text-slate-300">
            Browse certified IT, accounting, NIELIT, and hardware courses, verify student registrations and results online, or submit a center partnership request.
          </p>
          <div className="flex flex-wrap gap-3 pt-2">
            <Link
              to="/verify"
              className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-500"
            >
              Verify Student / Result <ArrowRight className="h-3.5 w-3.5" />
            </Link>
            <Link
              to="/apply"
              className="inline-flex items-center gap-1.5 rounded-lg border border-slate-600 px-4 py-2 text-xs font-semibold text-slate-100 hover:bg-slate-800"
            >
              Online Enquiry & Partner Apply
            </Link>
          </div>
        </div>
      </section>

      <section className="grid gap-4 md:grid-cols-3">
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <BookOpen className="h-5 w-5 text-blue-600" />
          <h2 className="mt-2 text-sm font-semibold text-slate-900">Career & NIELIT Courses</h2>
          <p className="mt-1 text-xs text-slate-600">ADCA, DCA, CCC, Tally Prime, and hardware engineering programs across authorized centers.</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <Award className="h-5 w-5 text-emerald-600" />
          <h2 className="mt-2 text-sm font-semibold text-slate-900">Instant Online Verification</h2>
          <p className="mt-1 text-xs text-slate-600">Verify student enrollment, admit card eligibility, published results, and hardware repair tickets.</p>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <ShieldCheck className="h-5 w-5 text-indigo-600" />
          <h2 className="mt-2 text-sm font-semibold text-slate-900">Franchisee & Student Portals</h2>
          <p className="mt-1 text-xs text-slate-600">Unified JWT-secured portals for Head Office Admin, Franchisee Centers, Students, and Online Exams.</p>
        </div>
      </section>

      <section>
        <h2 className="mb-3 text-base font-semibold text-slate-900">Available Courses Catalog</h2>
        {loading ? (
          <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
            Loading courses...
          </div>
        ) : (
          <DataTable data={courses} columns={columns} searchPlaceholder="Search course code or title..." />
        )}
      </section>
    </div>
  );
};
