import React from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './auth/AuthContext';
import { PortalLayout } from './layouts/PortalLayout';
import { PublicLayout } from './layouts/PublicLayout';
import { CoursesAdminPage } from './pages/CoursesAdminPage';
import { CrmAndSeminarsPage } from './pages/CrmAndSeminarsPage';
import { DashboardPage } from './pages/DashboardPage';
import { EmployeesAndPayrollPage } from './pages/EmployeesAndPayrollPage';
import { EnquiriesPage } from './pages/EnquiriesPage';
import { ExamsAndAdmitPage } from './pages/ExamsAndAdmitPage';
import { FeesAndVouchersPage } from './pages/FeesAndVouchersPage';
import { FranchiseeAndWalletPage } from './pages/FranchiseeAndWalletPage';
import { HardwarePlacementSupportPage } from './pages/HardwarePlacementSupportPage';
import { LoginPage } from './pages/LoginPage';
import { MetaTagsPage } from './pages/MetaTagsPage';
import { OnlineExamPage } from './pages/OnlineExamPage';
import { PublicApplyPage } from './pages/PublicApplyPage';
import { PublicHomePage } from './pages/PublicHomePage';
import { PublicVerifyPage } from './pages/PublicVerifyPage';
import { QuestionBankPage } from './pages/QuestionBankPage';
import { ResultsAndCertificatesPage } from './pages/ResultsAndCertificatesPage';
import { StockManagementPage } from './pages/StockManagementPage';
import { StudentPortalPage } from './pages/StudentPortalPage';
import { StudentsPage } from './pages/StudentsPage';

const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { user, loading } = useAuth();
  if (loading) {
    return <div className="flex min-h-screen items-center justify-center text-sm text-slate-500">Verifying session...</div>;
  }
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  return <PortalLayout>{children}</PortalLayout>;
};

export const App: React.FC = () => (
  <AuthProvider>
    <BrowserRouter>
      <Routes>
        <Route
          path="/"
          element={
            <PublicLayout>
              <PublicHomePage />
            </PublicLayout>
          }
        />
        <Route
          path="/verify"
          element={
            <PublicLayout>
              <PublicVerifyPage />
            </PublicLayout>
          }
        />
        <Route
          path="/apply"
          element={
            <PublicLayout>
              <PublicApplyPage />
            </PublicLayout>
          }
        />
        <Route path="/login" element={<LoginPage />} />
        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <DashboardPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/geo"
          element={
            <ProtectedRoute>
              <DashboardPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/enquiries"
          element={
            <ProtectedRoute>
              <EnquiriesPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/metatags"
          element={
            <ProtectedRoute>
              <MetaTagsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/courses-admin"
          element={
            <ProtectedRoute>
              <CoursesAdminPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/students"
          element={
            <ProtectedRoute>
              <StudentsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/my-profile"
          element={
            <ProtectedRoute>
              <StudentPortalPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/questions-admin"
          element={
            <ProtectedRoute>
              <QuestionBankPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/online-exam"
          element={
            <ProtectedRoute>
              <OnlineExamPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/exams-admin"
          element={
            <ProtectedRoute>
              <ExamsAndAdmitPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/results-admin"
          element={
            <ProtectedRoute>
              <ResultsAndCertificatesPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/fees-admin"
          element={
            <ProtectedRoute>
              <FeesAndVouchersPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/wallet-admin"
          element={
            <ProtectedRoute>
              <FranchiseeAndWalletPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/stock-admin"
          element={
            <ProtectedRoute>
              <StockManagementPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/hr-admin"
          element={
            <ProtectedRoute>
              <EmployeesAndPayrollPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/crm-admin"
          element={
            <ProtectedRoute>
              <CrmAndSeminarsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/support-admin"
          element={
            <ProtectedRoute>
              <HardwarePlacementSupportPage />
            </ProtectedRoute>
          }
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  </AuthProvider>
);

export default App;
