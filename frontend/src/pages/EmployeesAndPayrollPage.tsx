import type { ColumnDef } from '@tanstack/react-table';
import { Banknote, Plus, UserPlus } from 'lucide-react';
import React, { useCallback, useEffect, useMemo, useState } from 'react';
import { http } from '../api/http';
import { useAuth } from '../auth/AuthContext';
import { DataTable } from '../components/DataTable';
import type { EmployeeItem, EmployeeSalaryItem } from '../types/api';

export const EmployeesAndPayrollPage: React.FC = () => {
  const { user } = useAuth();
  const isStaff = user?.role === 'Admin' || user?.role === 'ClientOperator';

  const [employees, setEmployees] = useState<EmployeeItem[]>([]);
  const [salaries, setSalaries] = useState<EmployeeSalaryItem[]>([]);
  const [msg, setMsg] = useState<string | null>(null);

  const [empNo, setEmpNo] = useState('');
  const [empName, setEmpName] = useState('');
  const [contact, setContact] = useState('');
  const [designation, setDesignation] = useState('');
  const [salaryPerMonth, setSalaryPerMonth] = useState('18000');

  const [selectedEmpId, setSelectedEmpId] = useState<number>(0);
  const [basic, setBasic] = useState('18000');
  const [hra, setHra] = useState('2000');
  const [pf, setPf] = useState('0');
  const [paymentMode, setPaymentMode] = useState('Bank Transfer');
  const [remark, setRemark] = useState('');

  const load = useCallback(async () => {
    const [eRes, sRes] = await Promise.all([
      http.get<EmployeeItem[]>('/employees'),
      http.get<EmployeeSalaryItem[]>('/employees/salaries'),
    ]);
    setEmployees(eRes.data);
    setSalaries(sRes.data);
    if (eRes.data.length > 0 && selectedEmpId === 0) setSelectedEmpId(eRes.data[0].id);
  }, [selectedEmpId]);

  useEffect(() => {
    load().catch(() => {});
  }, [load]);

  const addEmployee = async (e: React.FormEvent) => {
    e.preventDefault();
    await http.post('/employees', {
      employeeNumber: empNo,
      employeeName: empName,
      contactNumber: contact,
      designation,
      salaryPerMonth,
      isActive: true,
    });
    setEmpNo('');
    setEmpName('');
    setContact('');
    setDesignation('');
    setMsg('Employee registered.');
    await load();
  };

  const paySalary = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEmpId) return;
    const { data } = await http.post<{ grossPay: number }>('/employees/salaries', {
      employeeId: selectedEmpId,
      basicSalary: Number(basic) || 0,
      hra: Number(hra) || 0,
      pfDeduction: Number(pf) || 0,
      paymentMode,
      remark,
    });
    setRemark('');
    setMsg(`Salary recorded. Net Gross Pay: Rs. ${data.grossPay}`);
    await load();
  };

  const empCols = useMemo<ColumnDef<EmployeeItem, unknown>[]>(
    () => [
      { accessorKey: 'employeeNumber', header: 'Emp ID' },
      { accessorKey: 'employeeName', header: 'Name' },
      { accessorKey: 'designation', header: 'Designation' },
      { accessorKey: 'contactNumber', header: 'Mobile' },
      { accessorKey: 'salaryPerMonth', header: 'Monthly Salary' },
    ],
    [],
  );

  const salCols = useMemo<ColumnDef<EmployeeSalaryItem, unknown>[]>(
    () => [
      { accessorKey: 'employeeName', header: 'Employee' },
      { accessorKey: 'basicSalary', header: 'Basic (Rs.)' },
      { accessorKey: 'grossPay', header: 'Gross Pay (Rs.)' },
      { accessorKey: 'paymentMode', header: 'Mode' },
      { accessorKey: 'remark', header: 'Remark' },
    ],
    [],
  );

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-xl font-bold text-slate-900">HR & Employee Payroll</h1>
        <p className="text-xs text-slate-500">Migrated from Admin/EmployeeRegistration.aspx and PayEmployeeSalary.aspx.</p>
      </div>

      {msg && <div className="rounded-lg border border-emerald-200 bg-emerald-50 px-4 py-2 text-xs font-medium text-emerald-800">{msg}</div>}

      <div className="grid gap-4 lg:grid-cols-2">
        <form onSubmit={addEmployee} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center gap-2 text-sm font-bold text-slate-900">
            <UserPlus className="h-4 w-4 text-blue-600" />
            <span>Register Employee</span>
          </div>
          <div className="grid gap-2 sm:grid-cols-2">
            <input required placeholder="Emp Number (e.g. EMP-002)" value={empNo} onChange={(e) => setEmpNo(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Employee Name" value={empName} onChange={(e) => setEmpName(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Mobile Number" value={contact} onChange={(e) => setContact(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Designation" value={designation} onChange={(e) => setDesignation(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            <input required placeholder="Monthly Salary Rs." value={salaryPerMonth} onChange={(e) => setSalaryPerMonth(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
          </div>
          <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-blue-600 px-4 py-2 text-xs font-semibold text-white">
            <Plus className="h-3.5 w-3.5" /> Save Employee
          </button>
        </form>

        {isStaff && (
          <form onSubmit={paySalary} className="space-y-3 rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-center gap-2 text-sm font-bold text-slate-900">
              <Banknote className="h-4 w-4 text-emerald-600" />
              <span>Pay Monthly Salary</span>
            </div>
            <select value={selectedEmpId} onChange={(e) => setSelectedEmpId(Number(e.target.value))} className="w-full rounded-lg border border-slate-300 px-3 py-1.5 text-sm">
              {employees.map((emp) => <option key={emp.id} value={emp.id}>{emp.employeeName} ({emp.employeeNumber})</option>)}
            </select>
            <div className="grid gap-2 sm:grid-cols-3">
              <input type="number" placeholder="Basic Rs." value={basic} onChange={(e) => setBasic(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="HRA Rs." value={hra} onChange={(e) => setHra(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input type="number" placeholder="PF Deduction" value={pf} onChange={(e) => setPf(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            </div>
            <div className="grid gap-2 sm:grid-cols-2">
              <input placeholder="Payment Mode" value={paymentMode} onChange={(e) => setPaymentMode(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
              <input placeholder="Remark" value={remark} onChange={(e) => setRemark(e.target.value)} className="rounded-lg border border-slate-300 px-3 py-1.5 text-sm" />
            </div>
            <button type="submit" className="inline-flex items-center gap-1 rounded-lg bg-emerald-600 px-4 py-2 text-xs font-semibold text-white">
              <Plus className="h-3.5 w-3.5" /> Record Salary Payout
            </button>
          </form>
        )}
      </div>

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Staff Directory</h2>
        <DataTable data={employees} columns={empCols} searchPlaceholder="Search employee name or designation..." />
      </div>

      <div>
        <h2 className="mb-3 text-base font-semibold text-slate-800">Salary Payout History</h2>
        <DataTable data={salaries} columns={salCols} searchPlaceholder="Search salary payout..." />
      </div>
    </div>
  );
};
