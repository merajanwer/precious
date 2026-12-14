import { Award, BookCopy, BookOpen, Building2, FileCheck2, Globe, GraduationCap, HelpCircle, IndianRupee, LayoutDashboard, LogOut, MessageSquare, MonitorPlay, PhoneCall, ShieldCheck, Tags, UserCheck, Users, Wallet, Wrench } from 'lucide-react';
import React from 'react';
import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export const PortalLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user, logout } = useAuth();
  const location = useLocation();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';
  const isCenterOrStaff = isStaff || user?.role === 'Franchisee';
  const isStudent = user?.role === 'Student' || user?.role === 'ExamCandidate';

  const navItems = [
    ...(isCenterOrStaff
      ? [
          { to: '/dashboard', label: 'Dashboard & Geo', icon: LayoutDashboard, active: location.pathname === '/dashboard' || location.pathname === '/geo' },
          { to: '/students', label: 'Students & Admissions', icon: Users, active: location.pathname === '/students' },
          { to: '/courses-admin', label: 'Courses & Timetable', icon: BookOpen, active: location.pathname === '/courses-admin' },
          { to: '/questions-admin', label: 'Question Bank', icon: HelpCircle, active: location.pathname === '/questions-admin' },
          { to: '/exams-admin', label: 'Exams & Admit Cards', icon: FileCheck2, active: location.pathname === '/exams-admin' },
          { to: '/results-admin', label: 'Results & Certificates', icon: Award, active: location.pathname === '/results-admin' },
          { to: '/fees-admin', label: 'Fees & Vouchers', icon: IndianRupee, active: location.pathname === '/fees-admin' },
          { to: '/wallet-admin', label: 'Franchisee & Wallet', icon: Wallet, active: location.pathname === '/wallet-admin' },
          { to: '/stock-admin', label: 'Stock Inventory', icon: BookCopy, active: location.pathname === '/stock-admin' },
          { to: '/hr-admin', label: 'HR & Payroll', icon: UserCheck, active: location.pathname === '/hr-admin' },
          { to: '/support-admin', label: 'Hardware & Placements', icon: Wrench, active: location.pathname === '/support-admin' },
        ]
      : []),
    ...(isStaff
      ? [
          { to: '/enquiries', label: 'Student Enquiries', icon: MessageSquare, active: location.pathname === '/enquiries' },
          { to: '/crm-admin', label: 'Telecalling & Seminars', icon: PhoneCall, active: location.pathname === '/crm-admin' },
          { to: '/metatags', label: 'SEO MetaTags', icon: Tags, active: location.pathname === '/metatags' },
        ]
      : []),
    ...(isStudent
      ? [
          { to: '/my-profile', label: 'My Profile & I-Card', icon: GraduationCap, active: location.pathname === '/my-profile' },
          { to: '/exams-admin', label: 'Exam Form & Admit Card', icon: FileCheck2, active: location.pathname === '/exams-admin' },
          { to: '/online-exam', label: 'Online Examination', icon: MonitorPlay, active: location.pathname === '/online-exam' },
          { to: '/support-admin', label: 'Complaints & Support', icon: Wrench, active: location.pathname === '/support-admin' },
        ]
      : [
          { to: '/online-exam', label: 'Online Exam Preview', icon: MonitorPlay, active: location.pathname === '/online-exam' },
        ]),
    { to: '/', label: 'Public Portal', icon: Globe, active: false },
  ];

  return (
    <div className="flex min-h-screen bg-slate-50">
      <aside className="hidden w-64 flex-col bg-slate-900 text-slate-100 md:flex">
        <div className="flex items-center gap-3 border-b border-slate-800 px-5 py-4">
          <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-blue-600 text-white">
            <GraduationCap className="h-5 w-5" />
          </div>
          <div>
            <div className="text-sm font-bold tracking-wide">PRECIOUS ERP</div>
            <div className="text-[11px] text-slate-400">Institute & Franchisee Suite</div>
          </div>
        </div>

        <nav className="flex-1 space-y-1 p-3">
          {navItems.map((item) => {
            const Icon = item.icon;
            return (
              <Link
                key={item.to}
                to={item.to}
                className={`flex items-center gap-2.5 rounded-lg px-3 py-2 text-sm font-medium transition ${
                  item.active ? 'bg-blue-600 text-white' : 'text-slate-300 hover:bg-slate-800 hover:text-white'
                }`}
              >
                <Icon className="h-4 w-4" />
                {item.label}
              </Link>
            );
          })}
          <div className="mt-4 border-t border-slate-800 pt-3">
            <div className="px-3 pb-1 text-[10px] font-semibold uppercase tracking-wider text-slate-500">
              Upcoming Modules
            </div>
            {['Admissions & Courses (Phase 3)', 'Online Exam & Results (Phase 4)', 'Fees & Wallet (Phase 5)', 'Stock & HR (Phase 6)'].map(
              (m) => (
                <div key={m} className="px-3 py-1.5 text-xs text-slate-500">
                  {m}
                </div>
              ),
            )}
          </div>
        </nav>

        <div className="border-t border-slate-800 p-4 text-xs text-slate-400">
          <div className="flex items-center gap-2 text-slate-200">
            <ShieldCheck className="h-4 w-4 text-emerald-400" />
            <span className="truncate font-medium">{user?.displayName}</span>
          </div>
          <div className="mt-0.5 text-[11px] text-slate-400">
            Role: <span className="text-slate-200">{user?.role}</span>
          </div>
        </div>
      </aside>

      <div className="flex flex-1 flex-col">
        <header className="flex items-center justify-between border-b border-slate-200 bg-white px-6 py-3">
          <div className="flex items-center gap-2 text-sm font-semibold text-slate-800">
            <Building2 className="h-4 w-4 text-blue-600" />
            <span>Precious Computer Modernized Portal</span>
            {user?.franchiseeCode && (
              <span className="rounded-full bg-blue-50 px-2.5 py-0.5 text-xs font-medium text-blue-700">
                {user.franchiseeCode}
              </span>
            )}
          </div>
          <button
            type="button"
            onClick={logout}
            className="inline-flex items-center gap-1.5 rounded-lg border border-slate-300 px-3 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50"
          >
            <LogOut className="h-3.5 w-3.5" /> Sign Out
          </button>
        </header>

        <main className="flex-1 p-6">{children}</main>
      </div>
    </div>
  );
};
