import { useEffect, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router'
import { getCurrentUser, login } from '../api/auth'

function LoginPage() {
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [isChecking, setIsChecking] = useState(true)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    async function checkSession() {
      try {
        const user = await getCurrentUser(controller.signal)

        if (user && !controller.signal.aborted) {
          navigate('/dashboard', { replace: true })
        }
      } catch {
        if (!controller.signal.aborted) {
          setError('بررسی وضعیت ورود ناموفق بود.')
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsChecking(false)
        }
      }
    }

    void checkSession()

    return () => controller.abort()
  }, [navigate])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (isSubmitting) return

    setError(null)
    setIsSubmitting(true)

    try {
      await login(email.trim(), password)

      const user = await getCurrentUser()

      if (!user) {
        setError('کوکی ورود در درخواست بعدی پذیرفته نشد.')
        return
      }

      navigate('/dashboard', { replace: true })
    } catch (error) {
      setError(
        error instanceof Error ? error.message : 'ورود ناموفق بود.',
      )
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isChecking) {
    return <p role="status">در حال بررسی وضعیت ورود...</p>
  }

  return (
    <section>
      <h1>ورود به CRM</h1>

      <form className="customer-form" onSubmit={handleSubmit}>
        <fieldset disabled={isSubmitting}>
          <label htmlFor="login-email">ایمیل</label>
          <input
            id="login-email"
            type="email"
            dir="ltr"
            autoComplete="username"
            value={email}
            onChange={event => setEmail(event.target.value)}
            required
          />

          <label htmlFor="login-password">رمز عبور</label>
          <input
            id="login-password"
            type="password"
            dir="ltr"
            autoComplete="current-password"
            value={password}
            onChange={event => setPassword(event.target.value)}
            required
          />

          <button type="submit">
            {isSubmitting ? 'در حال ورود...' : 'ورود'}
          </button>
        </fieldset>

        {error && <p role="alert">{error}</p>}
      </form>
    </section>
  )
}

export default LoginPage;