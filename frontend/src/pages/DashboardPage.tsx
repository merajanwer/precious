import type { ColumnDef } from '@tanstack/react-table';
import { isAxiosError } from 'axios';
import { KeyRound, Plus, Trash2 } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { CityItem, StateItem, VillageItem } from '../types/api';

async function getGeoList<T>(path: string, signal: AbortSignal): Promise<T[]> {
  try {
    return (await http.get<T[]>(path, { signal })).data;
  } catch (error) {
    if (signal.aborted || !isAxiosError(error) || (error.response && error.response.status < 500)) {
      throw error;
    }
    return (await http.get<T[]>(path, { signal })).data;
  }
}

export const DashboardPage: React.FC = () => {
  const { user } = useAuth();
  const isAdmin = user?.role === 'Admin' || user?.role === 'ClientOperator';

  const [states, setStates] = useState<StateItem[] | null>(null);
  const [cities, setCities] = useState<CityItem[] | null>(null);
  const [villages, setVillages] = useState<VillageItem[] | null>(null);
  const [geoLoading, setGeoLoading] = useState(true);
  const [geoLoadFailed, setGeoLoadFailed] = useState(false);
  const geoRequest = useRef<AbortController | null>(null);
  const [newState, setNewState] = useState('');
  const [newCity, setNewCity] = useState('');
  const [selectedStateId, setSelectedStateId] = useState<number>(0);
  const [newVillage, setNewVillage] = useState('');
  const [selectedCityId, setSelectedCityId] = useState<number>(0);
  const [statusMsg, setStatusMsg] = useState<string | null>(null);

  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');

  const loadGeo = useCallback(async () => {
    geoRequest.current?.abort();
    const request = new AbortController();
    geoRequest.current = request;
    setGeoLoading(true);
    setGeoLoadFailed(false);

    const results = await Promise.allSettled([
      getGeoList<StateItem>('/geo/states', request.signal).then((rows) => {
        if (request.signal.aborted) return;
        setStates(rows);
        setSelectedStateId((id) => (rows.some((row) => row.id === id) ? id : rows[0]?.id ?? 0));
      }),
      getGeoList<CityItem>('/geo/cities', request.signal).then((rows) => {
        if (request.signal.aborted) return;
        setCities(rows);
        setSelectedCityId((id) => (rows.some((row) => row.cid === id) ? id : rows[0]?.cid ?? 0));
      }),
      getGeoList<VillageItem>('/geo/villages', request.signal).then((rows) => {
        if (!request.signal.aborted) setVillages(rows);
      }),
    ]);
    if (request.signal.aborted) return;
    setGeoLoadFailed(results.some((result) => result.status === 'rejected'));
    setGeoLoading(false);
  }, []);

  useEffect(() => {
    void loadGeo();
    return () => geoRequest.current?.abort();
  }, [loadGeo]);

  const handleAddState = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newState.trim()) return;
    await http.post('/geo/states', { stateName: newState });
    setNewState('');
    await loadGeo();
  };

  const handleAddCity = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newCity.trim() || !selectedStateId) return;
    await http.post('/geo/cities', { cityName: newCity, stateId: selectedStateId });
    setNewCity('');
    await loadGeo();
  };

  const handleAddVillage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!newVillage.trim() || !selectedCityId) return;
    await http.post('/geo/villages', { villageName: newVillage, cityId: selectedCityId });
    setNewVillage('');
    await loadGeo();
  };

  const handleDeleteVillage = useCallback(
    async (vid: number) => {
      await http.delete(`/geo/villages/${vid}`);
      await loadGeo();
    },
    [loadGeo],
  );

  const handleChangePassword = async (e: React.FormEvent) => {
    e.preventDefault();
    setStatusMsg(null);
    try {
      await http.post('/auth/change-password', { currentPassword, newPassword });
      setCurrentPassword('');
      setNewPassword('');
      setStatusMsg('Password updated securely with BCrypt.');
    } catch {
      setStatusMsg('Unable to update password. Check your current password.');
    }
  };

  const villageColumns = useMemo<ColumnDef<VillageItem, unknown>[]>(
    () => [
      { accessorKey: 'vid', header: 'ID' },
      { accessorKey: 'villageName', header: 'Center / Village' },
      { accessorKey: 'cityName', header: 'City / District' },
      { accessorKey: 'stateName', header: 'State' },
      ...(user?.role === 'Admin'
        ? [
            {
              id: 'actions',
              header: 'Actions',
              cell: ({ row }: { row: { original: VillageItem } }) => (
                <button
                  type="button"
                  onClick={() => handleDeleteVillage(row.original.vid)}
                  className="inline-flex items-center gap-1 rounded px-2 py-1 text-xs font-medium text-red-600 hover:bg-red-50"
                >
                  <Trash2 className="h-3.5 w-3.5" /> Delete
                </button>
              ),
            } as ColumnDef<VillageItem, unknown>,
          ]
        : []),
    ],
    [handleDeleteVillage, user?.role],
  );

  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-3">
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs font-medium text-slate-500">States Configured</div>
          <div className="mt-1 text-2xl font-bold text-slate-900">{states?.length ?? '—'}</div>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs font-medium text-slate-500">Cities / Districts</div>
          <div className="mt-1 text-2xl font-bold text-slate-900">{cities?.length ?? '—'}</div>
        </div>
        <div className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="text-xs font-medium text-slate-500">Villages / Centers</div>
          <div className="mt-1 text-2xl font-bold text-slate-900">{villages?.length ?? '—'}</div>
        </div>
      </div>

      {geoLoading && (
        <p role="status" className="text-sm text-slate-600">Loading geography data…</p>
      )}

      {geoLoadFailed && (
        <div role="alert" className="flex items-center gap-3 rounded-lg border border-amber-200 bg-amber-50 px-4 py-2.5 text-sm text-amber-900">
          Some geography data could not be loaded.
          <button type="button" onClick={() => void loadGeo()} className="font-semibold underline">
            Retry
          </button>
        </div>
      )}

      {statusMsg && (
        <div className="rounded-lg border border-blue-200 bg-blue-50 px-4 py-2.5 text-sm text-blue-800">{statusMsg}</div>
      )}

      {isAdmin && (
        <div className="grid gap-4 lg:grid-cols-3">
          <form onSubmit={handleAddState} className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
            <h2 className="mb-3 text-sm font-semibold text-slate-800">Add State</h2>
            <div className="flex gap-2">
              <input
                type="text"
                value={newState}
                onChange={(e) => setNewState(e.target.value)}
                placeholder="State name"
                className="flex-1 rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
              />
              <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700">
                <Plus className="h-3.5 w-3.5" /> Add
              </button>
            </div>
          </form>

          <form onSubmit={handleAddCity} className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
            <h2 className="mb-3 text-sm font-semibold text-slate-800">Add City / District</h2>
            <div className="flex flex-col gap-2">
              <select
                value={selectedStateId}
                onChange={(e) => setSelectedStateId(Number(e.target.value))}
                className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
              >
                {states?.map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.stateName}
                  </option>
                ))}
              </select>
              <div className="flex gap-2">
                <input
                  type="text"
                  value={newCity}
                  onChange={(e) => setNewCity(e.target.value)}
                  placeholder="City name"
                  className="flex-1 rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
                />
                <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700">
                  <Plus className="h-3.5 w-3.5" /> Add
                </button>
              </div>
            </div>
          </form>

          <form onSubmit={handleAddVillage} className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
            <h2 className="mb-3 text-sm font-semibold text-slate-800">Add Center / Village</h2>
            <div className="flex flex-col gap-2">
              <select
                value={selectedCityId}
                onChange={(e) => setSelectedCityId(Number(e.target.value))}
                className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
              >
                {cities?.map((c) => (
                  <option key={c.cid} value={c.cid}>
                    {c.cityName} ({c.stateName})
                  </option>
                ))}
              </select>
              <div className="flex gap-2">
                <input
                  type="text"
                  value={newVillage}
                  onChange={(e) => setNewVillage(e.target.value)}
                  placeholder="Center / Village name"
                  className="flex-1 rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
                />
                <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700">
                  <Plus className="h-3.5 w-3.5" /> Add
                </button>
              </div>
            </div>
          </form>
        </div>
      )}

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">
          Centers & Geography Directory (TanStack Table replacing legacy GridView)
        </h2>
        {villages && (
          <DataTable data={villages} columns={villageColumns} searchPlaceholder="Filter by center, city, or state..." />
        )}
      </div>

      <form onSubmit={handleChangePassword} className="max-w-lg rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
        <div className="mb-3 flex items-center gap-2 text-sm font-semibold text-slate-800">
          <KeyRound className="h-4 w-4 text-blue-600" />
          <span>Update Account Password</span>
        </div>
        <div className="grid gap-3 sm:grid-cols-2">
          <input
            type="password"
            required
            value={currentPassword}
            onChange={(e) => setCurrentPassword(e.target.value)}
            placeholder="Current password"
            className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
          />
          <input
            type="password"
            required
            minLength={6}
            value={newPassword}
            onChange={(e) => setNewPassword(e.target.value)}
            placeholder="New password (min 6 chars)"
            className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm"
          />
        </div>
        <button type="submit" className="mt-3 rounded-lg bg-slate-900 px-4 py-1.5 text-xs font-semibold text-white hover:bg-slate-800">
          Change Password
        </button>
      </form>
    </div>
  );
};
