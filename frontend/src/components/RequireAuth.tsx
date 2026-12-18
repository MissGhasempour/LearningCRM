import { useEffect, useState } from 'react'
import { NavLink, Navigate, Outlet, useNavigate } from 'react-router'
import { getCurrentUser, logout } from '../api/auth'

type SessionUser = NonNullable<
  Awaited<ReturnType<typeof getCurrentUser>>
>

function RequireAuth() {
  const navigate = useNavigate()

  const [user, setUser] = useState<SessionUser | null>(null)
  const [isChecking, setIsChecking] = useState(true)
  const [checkError, setCheckError] = useState<string | null>(null)
  const [logoutError, setLogoutError] = useState<string | null>(null)
  const [isLoggingOut, setIsLoggingOut] = useState(false)

  useEffect(() => {
    const controller = new AbortController()

    async function checkSession() {
      try {
        const currentUser = await getCurrentUser(controller.signal)

        if (!controller.signal.aborted) {
          setUser(currentUser)
        }
      } catch {
        if (!controller.signal.aborted) {
          setCheckError('بررسی وضعیت ورود ناموفق بود. صفحه را تازه‌سازی کنید.')
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsChecking(false)
        }
      }
    }

    void checkSession()

    return () => controller.abort()
  }, [])

  async function handleLogout() {
    setIsLoggingOut(true)
    setLogoutError(null)

    try {
      await logout()
      navigate('/login', { replace: true })
    } catch {
      setLogoutError('خروج از حساب ناموفق بود. دوباره تلاش کنید.')
    } finally {
      setIsLoggingOut(false)
    }
  }

  if (isChecking) {
    return <p role="status">در حال بررسی وضعیت ورود...</p>
  }

  if (checkError) {
    return <p role="alert">{checkError}</p>
  }

  if (!user) {
    return <Navigate to="/login" replace />
  }

  return (
    <>
      <nav className="page-navigation" aria-label="صفحات اصلی">
        <NavLink to="/dashboard" className={({ isActive }) => isActive ? 'active' : ''}>داشبورد</NavLink>
        <NavLink to="/customers" className={({ isActive }) => isActive ? 'active' : ''}>مشتری‌ها</NavLink>
        <NavLink to="/followups" className={({ isActive }) => isActive ? 'active' : ''}>همه پیگیری‌ها</NavLink>
      </nav>
      <div>
        <span dir="ltr">{user.email}</span>{' '}
        <button
          type="button"
          disabled={isLoggingOut}
          onClick={handleLogout}
        >
          {isLoggingOut ? 'در حال خروج...' : 'خروج از حساب'}
        </button>
        {logoutError && <p role="alert">{logoutError}</p>}
      </div>

      <Outlet context={user} />
    </>
  )
}

export default RequireAuth