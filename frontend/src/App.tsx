import './App.css'
import './pages/auth.css'
import { Navigate, Route, Routes } from 'react-router'
import CustomersPage from './pages/CustomerPage'
import FollowUpsPage from './pages/FollowUpsPage'
import CustomerDetailsPage from './pages/CustomerDetailsPage'
import DashboardPage from './pages/DashboardPage'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import PasswordRecoveryPage from './pages/PasswordRecoveryPage'
import RequireAuth from './components/RequireAuth'

function App() {
  return (
    <main className="crm-page" dir="rtl">
      <Routes>
        <Route path="/" element={<Navigate to="/dashboard" replace />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/forgot-password" element={<PasswordRecoveryPage key="forgot" mode="forgot" />} />
        <Route path="/reset-password" element={<PasswordRecoveryPage key="reset" mode="reset" />} />

        <Route element={<RequireAuth />}>
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/customers/:customerId" element={<CustomerDetailsPage />} />
          <Route path="/followups" element={<FollowUpsPage />} />
        </Route>

        <Route path="*" element={<p role="alert">صفحه موردنظر پیدا نشد.</p>} />
      </Routes>
    </main>
  )
}

export default App
