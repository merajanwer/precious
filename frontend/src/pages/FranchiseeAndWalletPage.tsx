import type { ColumnDef } from '@tanstack/react-table';
import { ArrowDownCircle, ArrowUpCircle, Building2, Power, Wallet } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { FranchiseeAccount, WalletLedgerEntry } from '../types/api';

export const FranchiseeAndWalletPage: React.FC = () => {
  const { user } = useAuth();
  const isAdmin = user?.role === 'Admin';
  const isStaff = isAdmin || user?.role === 'ClientOperator';

  const [franchisees, setFranchisees] = useState<FranchiseeAccount[]>([]);
  const [ledger, setLedger] = useState<WalletLedgerEntry[]>([]);
  const [myBalance, setMyBalance] = useState<number>(0);
  const [selectedFranchiseeId, setSelectedFranchiseeId] = useState<number>(0);
  const [amount, setAmount] = useState('1000');
  const [remark, setRemark] = useState('');
  const [msg, setMsg] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    const lRes = await http.get<WalletLedgerEntry[]>('/wallet/ledger');
    setLedger(lRes.data);

    if (isStaff) {
      const fRes = await http.get<FranchiseeAccount[]>('/franchisees');
      setFranchisees(fRes.data);
      if (fRes.data.length > 0 && selectedFranchiseeId === 0) setSelectedFranchiseeId(fRes.data[0].id);
    } else if (user?.franchiseeId) {
      const bRes = await http.get<{ balance: number }>('/wallet/balance');
      setMyBalance(bRes.data.balance);
    }
  }, [isStaff, selectedFranchiseeId, user?.franchiseeId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const toggleFranchisee = useCallback(
    async (id: number, currentActive: boolean) => {
      await http.patch(`/franchisees/${id}/status`, null, { params: { isActive: !currentActive } });
      await load();
    },
    [load],
  );

  const handleWalletTx = async (type: 'recharge' | 'deduct') => {
    setError(null);
    setMsg(null);
    try {
      const { data } = await http.post<{ balance: number }>(`/wallet/${type}`, {
        franchiseeId: selectedFranchiseeId,
        amount: Number(amount),
        remark: remark || (type === 'recharge' ? 'Admin Wallet Recharge' : 'Result / Certificate Deduction'),
      });
      setRemark('');
      setMsg(`Wallet updated. New balance: Rs. ${data.balance}`);
      await load();
    } catch (err: unknown) {
      setError((err as { response?: { data?: { message?: string } } })?.response?.data?.message || 'Wallet transaction failed.');
    }
  };

  const franchCols = useMemo<ColumnDef<FranchiseeAccount, unknown>[]>(
    () => [
      { accessorKey: 'franchiseeCode', header: 'Code' },
      { accessorKey: 'instituteName', header: 'Institute' },
      { accessorKey: 'franchiseName', header: 'Director' },
      { accessorKey: 'villageName', header: 'Center' },
      { accessorKey: 'walletBalance', header: 'Wallet (Rs.)' },
      {
        accessorKey: 'isActive',
        header: 'Status',
        cell: ({ getValue }) =>
          getValue<boolean>() ? (
            <span className="rounded-full bg-emerald-50 px-2 py-0.5 text-xs font-semibold text-emerald-700">Active</span>
          ) : (
            <span className="rounded-full bg-red-50 px-2 py-0.5 text-xs font-semibold text-red-700">Locked</span>
          ),
      },
      ...(isAdmin
        ? [
            {
              id: 'actions',
              header: 'Actions',
              cell: ({ row }: { row: { original: FranchiseeAccount } }) => (
                <button
                  type="button"
                  onClick={() => toggleFranchisee(row.original.id, row.original.isActive)}
                  className="inline-flex items-center gap-1 text-xs font-medium text-blue-600"
                >
                  <Power className="h-3.5 w-3.5" /> {row.original.isActive ? 'Deactivate' : 'Activate'}
                </button>
              ),
            } as ColumnDef<FranchiseeAccount, unknown>,
          ]
        : []),
    ],
    [isAdmin, toggleFranchisee],
  );

  const ledgerCols = useMemo<ColumnDef<WalletLedgerEntry, unknown>[]>(
    () => [
      { accessorKey: 'id', header: 'ID' },
      { accessorKey: 'franchiseName', header: 'Center / Franchisee' },
      {
        accessorKey: 'walletAmount',
        header: 'Credit (+)',
        cell: ({ getValue }) => (getValue<number | null>() ? `Rs. ${getValue<number>()}` : '—'),
      },
      {
        accessorKey: 'deductAmount',
        header: 'Debit (-)',
        cell: ({ getValue }) => (getValue<number | null>() ? `Rs. ${getValue<number>()}` : '—'),
      },
      { accessorKey: 'remark', header: 'Remark' },
      {
        accessorKey: 'addedDate',
        header: 'Date',
        cell: ({ getValue }) => getValue<string | null>()?.slice(0, 10) ?? '—',
      },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">Franchisee Management & Wallet Ledger</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/Franchiseeview.aspx, RechargeFranchisee.aspx, and WalletAccountStatement.aspx.</p>
      </div>

      {!isStaff && (
        <div className="flex items-center gap-3 rounded-xl border border-emerald-200 bg-emerald-50 p-5 text-emerald-950">
          <Wallet className="h-6 w-6 text-emerald-600" />
          <div>
            <div className="text-xs font-medium">Available Franchisee Wallet Balance</div>
            <div className="text-2xl font-bold">Rs. {myBalance}</div>
          </div>
        </div>
      )}

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}
      {error && <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-2 text-xs font-medium text-red-700">{error}</div>}

      {isAdmin && (
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="mb-3 flex items-center gap-2 text-sm font-bold text-slate-900">
            <Wallet className="h-4 w-4 text-blue-600" />
            <span>Wallet Recharge / Result Deduction</span>
          </div>
          <div className="grid gap-3 sm:grid-cols-3">
            <select value={selectedFranchiseeId} onChange={(e) => setSelectedFranchiseeId(Number(e.target.value))} className="rounded-lg border border-slate-300 px-3 py-2 text-sm">
              {franchisees.map((f) => (
                <option key={f.id} value={f.id}>
                  {f.franchiseName || f.instituteName} (Bal: Rs. {f.walletBalance})
                </option>
              ))}
            </select>
            <input type="number" min={1} placeholder="Amount Rs." value={amount} onChange={(e) => setAmount(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
            <input placeholder="Transaction Remark" value={remark} onChange={(e) => setRemark(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-2 text-sm" />
          </div>
          <div className="mt-3 flex gap-2">
            <button type="button" onClick={() => handleWalletTx('recharge')} className="inline-flex items-center gap-1.5 rounded-lg bg-emerald-600 px-4 py-2 text-xs font-semibold text-white">
              <ArrowUpCircle className="h-3.5 w-3.5" /> Credit / Recharge Wallet
            </button>
            <button type="button" onClick={() => handleWalletTx('deduct')} className="inline-flex items-center gap-1.5 rounded-lg bg-amber-600 px-4 py-2 text-xs font-semibold text-white">
              <ArrowDownCircle className="h-3.5 w-3.5" /> Deduct Amount
            </button>
          </div>
        </div>
      )}

      {isStaff && (
        <div>
          <div className="mb-3 flex items-center gap-2 text-base font-semibold text-slate-800">
            <Building2 className="h-4 w-4 text-blue-600" />
            <span>Authorized Franchisees & Balances</span>
          </div>
          <DataTable data={franchisees} columns={franchCols} searchPlaceholder="Search franchisee code, institute, city..." />
        </div>
      )}

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Wallet Statement & Ledger</h2>
        <DataTable data={ledger} columns={ledgerCols} searchPlaceholder="Search center or remark..." />
      </div>
    </div>
  );
};
