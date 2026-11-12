import './App.css'
import { NavLink, Navigate, Route, Routes } from 'react-router'
import CustomersPage from './pages/CustomerPage'
import FollowUpsPage from './pages/FollowUpsPage'
import CustomerDetailsPage from './pages/CustomerDetailsPage'
import DashboardPage from './pages/DashboardPage'
import LoginPage from './pages/LoginPage'
import RequireAuth from './components/RequireAuth'

function App() {
  return (
    <main className="crm-page" dir="rtl">
      <nav className="page-navigation" aria-label="صفحات اصلی">
        <NavLink
          to="/dashboard"
          className={({ isActive }) => isActive ? 'active' : ''}
        >
          داشبورد
        </NavLink>
        <NavLink
          to="/customers"
          className={({ isActive }) => isActive ? 'active' : ''}
        >
          مشتری‌ها
        </NavLink>

        <NavLink
          to="/followups"
          className={({ isActive }) => isActive ? 'active' : ''}
        >
          همه پیگیری‌ها
        </NavLink>
      </nav>

    <Routes>
  <Route path="/" element={<Navigate to="/dashboard" replace />} />
  <Route path="/login" element={<LoginPage />} />

  <Route element={<RequireAuth />}>
    <Route path="/dashboard" element={<DashboardPage />} />
    <Route path="/customers" element={<CustomersPage />} />
    <Route path="/customers/:customerId" element={<CustomerDetailsPage />} />
    <Route path="/followups" element={<FollowUpsPage />} />
  </Route>

  <Route
    path="*"
    element={<p role="alert">صفحه موردنظر پیدا نشد.</p>}
  />
</Routes>
    </main>
  )
}

export default App