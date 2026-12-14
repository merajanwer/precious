import React, { Suspense, lazy } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider, useAuth } from './auth/AuthContext';
import { PortalLayout } from './layouts/PortalLayout';
import { PublicLayout } from './layouts/PublicLayout';

const PublicHomePage = lazy(() => import('./pages/PublicHomePage').then((m) => ({ default: m.PublicHomePage })));
const PublicVerifyPage = lazy(() => import('./pages/PublicVerifyPage').then((m) => ({ default: m.PublicVerifyPage })));
const PublicApplyPage = lazy(() => import('./pages/PublicApplyPage').then((m) => ({ default: m.PublicApplyPage })));
const LoginPage = lazy(() => import('./pages/LoginPage').then((m) => ({ default: m.LoginPage })));
const DashboardPage = lazy(() => import('./pages/DashboardPage').then((m) => ({ default: m.DashboardPage })));
const EnquiriesPage = lazy(() => import('./pages/EnquiriesPage').then((m) => ({ default: m.EnquiriesPage })));
const MetaTagsPage = lazy(() => import('./pages/MetaTagsPage').then((m) => ({ default: m.MetaTagsPage })));
const CoursesAdminPage = lazy(() => import('./pages/CoursesAdminPage').then((m) => ({ default: m.CoursesAdminPage })));
const StudentsPage = lazy(() => import('./pages/StudentsPage').then((m) => ({ default: m.StudentsPage })));
const StudentPortalPage = lazy(() => import('./pages/StudentPortalPage').then((m) => ({ default: m.StudentPortalPage })));
const QuestionBankPage = lazy(() => import('./pages/QuestionBankPage').then((m) => ({ default: m.QuestionBankPage })));
const OnlineExamPage = lazy(() => import('./pages/OnlineExamPage').then((m) => ({ default: m.OnlineExamPage })));
const ExamsAndAdmitPage = lazy(() => import('./pages/ExamsAndAdmitPage').then((m) => ({ default: m.ExamsAndAdmitPage })));
const ResultsAndCertificatesPage = lazy(() =>
  import('./pages/ResultsAndCertificatesPage').then((m) => ({ default: m.ResultsAndCertificatesPage })),
);
const FeesAndVouchersPage = lazy(() => import('./pages/FeesAndVouchersPage').then((m) => ({ default: m.FeesAndVouchersPage })));
const FranchiseeAndWalletPage = lazy(() =>
  import('./pages/FranchiseeAndWalletPage').then((m) => ({ default: m.FranchiseeAndWalletPage })),
);
const StockManagementPage = lazy(() => import('./pages/StockManagementPage').then((m) => ({ default: m.StockManagementPage })));
const EmployeesAndPayrollPage = lazy(() =>
  import('./pages/EmployeesAndPayrollPage').then((m) => ({ default: m.EmployeesAndPayrollPage })),
);
const CrmAndSeminarsPage = lazy(() => import('./pages/CrmAndSeminarsPage').then((m) => ({ default: m.CrmAndSeminarsPage })));
const HardwarePlacementSupportPage = lazy(() =>
  import('./pages/HardwarePlacementSupportPage').then((m) => ({ default: m.HardwarePlacementSupportPage })),
);

const PageLoader: React.FC = () => (
  <div className="flex min-h-[40vh] items-center justify-center text-sm text-slate-500">Loading module...</div>
);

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
      <Suspense fallback={<PageLoader />}>
        <Routes>
          <Route path="/" element={<PublicLayout><PublicHomePage /></PublicLayout>} />
          <Route path="/verify" element={<PublicLayout><PublicVerifyPage /></PublicLayout>} />
          <Route path="/apply" element={<PublicLayout><PublicApplyPage /></PublicLayout>} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/dashboard" element={<ProtectedRoute><DashboardPage /></ProtectedRoute>} />
          <Route path="/geo" element={<ProtectedRoute><DashboardPage /></ProtectedRoute>} />
          <Route path="/enquiries" element={<ProtectedRoute><EnquiriesPage /></ProtectedRoute>} />
          <Route path="/metatags" element={<ProtectedRoute><MetaTagsPage /></ProtectedRoute>} />
          <Route path="/courses-admin" element={<ProtectedRoute><CoursesAdminPage /></ProtectedRoute>} />
          <Route path="/students" element={<ProtectedRoute><StudentsPage /></ProtectedRoute>} />
          <Route path="/my-profile" element={<ProtectedRoute><StudentPortalPage /></ProtectedRoute>} />
          <Route path="/questions-admin" element={<ProtectedRoute><QuestionBankPage /></ProtectedRoute>} />
          <Route path="/online-exam" element={<ProtectedRoute><OnlineExamPage /></ProtectedRoute>} />
          <Route path="/exams-admin" element={<ProtectedRoute><ExamsAndAdmitPage /></ProtectedRoute>} />
          <Route path="/results-admin" element={<ProtectedRoute><ResultsAndCertificatesPage /></ProtectedRoute>} />
          <Route path="/fees-admin" element={<ProtectedRoute><FeesAndVouchersPage /></ProtectedRoute>} />
          <Route path="/wallet-admin" element={<ProtectedRoute><FranchiseeAndWalletPage /></ProtectedRoute>} />
          <Route path="/stock-admin" element={<ProtectedRoute><StockManagementPage /></ProtectedRoute>} />
          <Route path="/hr-admin" element={<ProtectedRoute><EmployeesAndPayrollPage /></ProtectedRoute>} />
          <Route path="/crm-admin" element={<ProtectedRoute><CrmAndSeminarsPage /></ProtectedRoute>} />
          <Route path="/support-admin" element={<ProtectedRoute><HardwarePlacementSupportPage /></ProtectedRoute>} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </Suspense>
    </BrowserRouter>
  </AuthProvider>
);

export default App;
