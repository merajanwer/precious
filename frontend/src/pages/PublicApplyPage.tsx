import { Building2, Send, UserPlus } from 'lucide-react';
import React, { useEffect, useState } from 'react';
import { http } from '../api/http';
import type { CityItem, CourseCatalogItem, StateItem, VillageItem } from '../types/api';

export const PublicApplyPage: React.FC = () => {
  const [tab, setTab] = useState<'enquiry' | 'franchisee'>('enquiry');
  const [courses, setCourses] = useState<CourseCatalogItem[]>([]);
  const [states, setStates] = useState<StateItem[]>([]);
  const [cities, setCities] = useState<CityItem[]>([]);
  const [villages, setVillages] = useState<VillageItem[]>([]);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  // Course enquiry form
  const [candidateName, setCandidateName] = useState('');
  const [contact, setContact] = useState('');
  const [qualification, setQualification] = useState('');
  const [course, setCourse] = useState('ADCA');
  const [fullAddress, setFullAddress] = useState('');
  const [remark, setRemark] = useState('');

  // Franchisee application form
  const [franchiseName, setFranchiseName] = useState('');
  const [instituteName, setInstituteName] = useState('');
  const [mobileNo, setMobileNo] = useState('');
  const [officeAddress, setOfficeAddress] = useState('');
  const [stateId, setStateId] = useState<number>(0);
  const [cityId, setCityId] = useState<number>(0);
  const [villageId, setVillageId] = useState<number>(0);
  const [noOfComputers, setNoOfComputers] = useState('10');

  useEffect(() => {
    http.get<CourseCatalogItem[]>('/public/courses').then((r) => setCourses(r.data)).catch(() => {});
    http.get<StateItem[]>('/geo/states').then((r) => {
      setStates(r.data);
      if (r.data.length > 0) setStateId(r.data[0].id);
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!stateId) return;
    http.get<CityItem[]>('/geo/cities', { params: { stateId } }).then((r) => {
      setCities(r.data);
      setCityId(r.data.length > 0 ? r.data[0].cid : 0);
    }).catch(() => {});
  }, [stateId]);

  useEffect(() => {
    if (!cityId) {
      setVillages([]);
      setVillageId(0);
      return;
    }
    http.get<VillageItem[]>('/geo/villages', { params: { cityId } }).then((r) => {
      setVillages(r.data);
      setVillageId(r.data.length > 0 ? r.data[0].vid : 0);
    }).catch(() => {});
  }, [cityId]);

  const submitEnquiry = async (e: React.FormEvent) => {
    e.preventDefault();
    setMessage(null);
    setError(null);
    try {
      const { data } = await http.post<{ message: string }>('/public/enquiries', {
        candidateName,
        contact,
        qualification,
        course,
        fullAddress,
        remark,
        media: 'Website',
      });
      setMessage(data.message);
      setCandidateName('');
      setContact('');
      setFullAddress('');
      setRemark('');
    } catch {
      setError('Could not submit enquiry. Please verify required fields.');
    }
  };

  const submitFranchisee = async (e: React.FormEvent) => {
    e.preventDefault();
    setMessage(null);
    setError(null);
    try {
      const { data } = await http.post<{ message: string }>('/public/franchisee-applications', {
        franchiseName,
        instituteName,
        mobileNo,
        officeAddress,
        stateId,
        cityId,
        villageId,
        noOfComputers,
      });
      setMessage(data.message);
      setFranchiseName('');
      setInstituteName('');
      setMobileNo('');
      setOfficeAddress('');
    } catch {
      setError('Could not submit franchisee application. Ensure State, City, and Center are selected.');
    }
  };

  return (
    <div className="mx-auto max-w-2xl space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Online Enquiry & Partner Application</h1>
        <p className="text-sm text-slate-600">Submit a student admission enquiry or apply to open an authorized Precious center.</p>
      </div>

      <div className="grid grid-cols-2 gap-2 rounded-xl bg-slate-200/70 p-1">
        <button
          type="button"
          onClick={() => { setTab('enquiry'); setMessage(null); setError(null); }}
          className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${
            tab === 'enquiry' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'
          }`}
        >
          <UserPlus className="h-4 w-4" /> Student Course Enquiry
        </button>
        <button
          type="button"
          onClick={() => { setTab('franchisee'); setMessage(null); setError(null); }}
          className={`inline-flex items-center justify-center gap-1.5 rounded-lg py-2 text-xs font-semibold ${
            tab === 'franchisee' ? 'bg-white text-blue-700 shadow-sm' : 'text-slate-600'
          }`}
        >
          <Building2 className="h-4 w-4" /> Franchisee Application
        </button>
      </div>

      {message && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">{message}</div>}
      {error && <div className="rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div>}

      {tab === 'enquiry' ? (
        <form onSubmit={submitEnquiry} className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="grid gap-3 sm:grid-cols-2">
            <input
              type="text"
              required
              placeholder="Candidate Full Name"
              value={candidateName}
              onChange={(e) => setCandidateName(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <input
              type="text"
              required
              placeholder="Mobile Number"
              value={contact}
              onChange={(e) => setContact(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div className="grid gap-3 sm:grid-cols-2">
            <input
              type="text"
              placeholder="Qualification (e.g. 12th / Graduate)"
              value={qualification}
              onChange={(e) => setQualification(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <select
              value={course}
              onChange={(e) => setCourse(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            >
              {courses.length > 0 ? (
                courses.map((c) => (
                  <option key={c.courseId} value={c.courseName}>
                    {c.courseName} — {c.courseFullName}
                  </option>
                ))
              ) : (
                <>
                  <option value="ADCA">ADCA</option>
                  <option value="DCA">DCA</option>
                  <option value="CCC">CCC</option>
                </>
              )}
            </select>
          </div>
          <input
            type="text"
            placeholder="Full Address"
            value={fullAddress}
            onChange={(e) => setFullAddress(e.target.value)}
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          <textarea
            rows={2}
            placeholder="Remarks / Preferred Batch Timing"
            value={remark}
            onChange={(e) => setRemark(e.target.value)}
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          <button
            type="submit"
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
          >
            <Send className="h-3.5 w-3.5" /> Submit Enquiry
          </button>
        </form>
      ) : (
        <form onSubmit={submitFranchisee} className="space-y-4 rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="grid gap-3 sm:grid-cols-2">
            <input
              type="text"
              required
              placeholder="Owner / Director Name"
              value={franchiseName}
              onChange={(e) => setFranchiseName(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <input
              type="text"
              required
              placeholder="Proposed Institute Name"
              value={instituteName}
              onChange={(e) => setInstituteName(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div className="grid gap-3 sm:grid-cols-2">
            <input
              type="text"
              required
              placeholder="Mobile Number"
              value={mobileNo}
              onChange={(e) => setMobileNo(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
            <input
              type="text"
              placeholder="No. of Computers"
              value={noOfComputers}
              onChange={(e) => setNoOfComputers(e.target.value)}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            />
          </div>
          <div className="grid gap-3 sm:grid-cols-3">
            <select
              value={stateId}
              onChange={(e) => setStateId(Number(e.target.value))}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            >
              {states.map((s) => (
                <option key={s.id} value={s.id}>{s.stateName}</option>
              ))}
            </select>
            <select
              value={cityId}
              onChange={(e) => setCityId(Number(e.target.value))}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            >
              {cities.map((c) => (
                <option key={c.cid} value={c.cid}>{c.cityName}</option>
              ))}
            </select>
            <select
              value={villageId}
              onChange={(e) => setVillageId(Number(e.target.value))}
              className="rounded-lg border border-slate-300 px-3 py-2 text-sm"
            >
              {villages.map((v) => (
                <option key={v.vid} value={v.vid}>{v.villageName}</option>
              ))}
            </select>
          </div>
          <input
            type="text"
            required
            placeholder="Center Office Address"
            value={officeAddress}
            onChange={(e) => setOfficeAddress(e.target.value)}
            className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          <button
            type="submit"
            className="inline-flex items-center gap-1.5 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
          >
            <Send className="h-3.5 w-3.5" /> Apply for Franchisee
          </button>
        </form>
      )}
    </div>
  );
};
