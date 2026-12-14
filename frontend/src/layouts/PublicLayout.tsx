import { BookOpen, CheckCircle2, FileText, GraduationCap, LogIn } from 'lucide-react';
import React from 'react';
import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export const PublicLayout: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user } = useAuth();
  const location = useLocation();

  const links = [
    { to: '/', label: 'Courses & Home', icon: BookOpen },
    { to: '/verify', label: 'Verify Status & Result', icon: CheckCircle2 },
    { to: '/apply', label: 'Enquiry & Partner Apply', icon: FileText },
  ];

  return (
    <div className="flex min-h-screen flex-col bg-slate-50">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-6xl flex-wrap items-center justify-between gap-4 px-4 py-3">
          <Link to="/" className="flex items-center gap-2.5">
            <div className="flex h-9 w-9 items-center justify-center rounded-lg bg-blue-600 text-white">
              <GraduationCap className="h-5 w-5" />
            </div>
            <div>
              <div className="text-sm font-bold text-slate-900">PRECIOUS COMPUTER</div>
              <div className="text-[11px] text-slate-500">Training, Franchisee & Verification Portal</div>
            </div>
          </Link>

          <nav className="flex flex-wrap items-center gap-2">
            {links.map((item) => {
              const Icon = item.icon;
              const active = location.pathname === item.to;
              return (
                <Link
                  key={item.to}
                  to={item.to}
                  className={`inline-flex items-center gap-1.5 rounded-lg px-3 py-1.5 text-xs font-semibold transition ${
                    active ? 'bg-blue-50 text-blue-700' : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                  }`}
                >
                  <Icon className="h-3.5 w-3.5" />
                  {item.label}
                </Link>
              );
            })}
            <Link
              to={user ? (user.role === 'Student' || user.role === 'ExamCandidate' ? '/my-profile' : '/dashboard') : '/login'}
              className="inline-flex items-center gap-1.5 rounded-lg bg-slate-900 px-3.5 py-1.5 text-xs font-semibold text-white hover:bg-slate-800"
            >
              <LogIn className="h-3.5 w-3.5" />
              {user ? 'Open Dashboard' : 'Portal Login'}
            </Link>
          </nav>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8">{children}</main>

      <footer className="border-t border-slate-200 bg-white py-4 text-center text-xs text-slate-500">
        Precious Computer Institute & Franchisee Management System
      </footer>
    </div>
  );
};
