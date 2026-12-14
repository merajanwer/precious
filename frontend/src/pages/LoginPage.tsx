import { Eye, EyeOff, GraduationCap, Lock, User } from 'lucide-react';
import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import type { LoginPortal } from '../types/api';

const PORTALS: { id: LoginPortal; label: string; identifierLabel: string; placeholder: string }[] = [
  { id: 1, label: 'Admin', identifierLabel: 'Admin Username', placeholder: 'e.g. admin' },
  { id: 2, label: 'Franchisee', identifierLabel: 'Center Username', placeholder: 'e.g. franchisee_demo' },
  { id: 3, label: 'Student', identifierLabel: 'Roll No / Candidate Name', placeholder: 'e.g. PC/UP/LKO/2026/001' },
  { id: 4, label: 'Online Exam', identifierLabel: 'Roll No / CCC Email', placeholder: 'Roll No or CCC Email' },
];

export const LoginPage: React.FC = () => {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [portal, setPortal] = useState<LoginPortal>(1);
  const [identifier, setIdentifier] = useState('');
  const [password, setPassword] = useState('');
  const [isCccPractice, setIsCccPractice] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const activePortal = PORTALS.find((p) => p.id === portal) ?? PORTALS[0];

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      await login(portal, identifier, password, portal === 4 ? isCccPractice : false);
      navigate(portal === 3 || portal === 4 ? '/my-profile' : '/dashboard', { replace: true });
    } catch (err: unknown) {
      const msg =
        (err as { response?: { data?: { message?: string } } })?.response?.data?.message ||
        'Sign in failed. Verify your credentials and try again.';
      setError(msg);
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-slate-900 px-4">
      <div className="w-full max-w-md rounded-2xl bg-white p-8 shadow-xl">
        <div className="mb-6 flex items-center gap-3">
          <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-600 text-white">
            <GraduationCap className="h-6 w-6" />
          </div>
          <div>
            <h1 className="text-xl font-bold text-slate-900">Precious Computer ERP</h1>
            <p className="text-xs text-slate-500">JWT Authenticated Portal (.NET 8 + PostgreSQL)</p>
          </div>
        </div>

        <div className="mb-5 grid grid-cols-4 gap-1.5 rounded-xl bg-slate-100 p-1">
          {PORTALS.map((p) => (
            <button
              key={p.id}
              type="button"
              onClick={() => {
                setPortal(p.id);
                setError(null);
              }}
              className={`rounded-lg py-1.5 text-xs font-semibold transition ${
                portal === p.id ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600 hover:text-slate-900'
              }`}
            >
              {p.label}
            </button>
          ))}
        </div>

        {error && (
          <div className="mb-4 rounded-lg border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-medium text-red-700">
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">{activePortal.identifierLabel}</label>
            <div className="relative">
              <User className="pointer-events-none absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
              <input
                type="text"
                required
                value={identifier}
                onChange={(e) => setIdentifier(e.target.value)}
                placeholder={activePortal.placeholder}
                className="w-full rounded-lg border border-slate-300 py-2 pl-9 pr-3 text-sm focus:border-blue-600 focus:outline-none"
              />
            </div>
          </div>

          <div>
            <label className="mb-1 block text-xs font-semibold text-slate-700">Password</label>
            <div className="relative">
              <Lock className="pointer-events-none absolute left-3 top-2.5 h-4 w-4 text-slate-400" />
              <input
                type={showPassword ? 'text' : 'password'}
                required
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="Enter password"
                className="w-full rounded-lg border border-slate-300 py-2 pl-9 pr-10 text-sm focus:border-blue-600 focus:outline-none"
              />
              <button
                type="button"
                onClick={() => setShowPassword((v) => !v)}
                className="absolute right-2.5 top-2.5 text-slate-400 hover:text-slate-700"
                aria-label="Toggle password visibility"
              >
                {showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>
          </div>

          {portal === 4 && (
            <label className="flex items-center gap-2 text-xs text-slate-600">
              <input
                type="checkbox"
                checked={isCccPractice}
                onChange={(e) => setIsCccPractice(e.target.checked)}
                className="rounded border-slate-300"
              />
              CCC Practice Exam Mode (use registered email)
            </label>
          )}

          <button
            type="submit"
            disabled={submitting}
            className="w-full rounded-lg bg-blue-600 py-2.5 text-sm font-semibold text-white transition hover:bg-blue-700 disabled:opacity-60"
          >
            {submitting ? 'Signing In...' : `Sign In to ${activePortal.label}`}
          </button>
        </form>
      </div>
    </div>
  );
};
