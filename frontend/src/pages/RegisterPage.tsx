import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { register } from '../api/auth'

export default function RegisterPage() {
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [showPassword, setShowPassword] = useState(false)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy) return
    setError('')
    if (password !== confirmPassword) {
      setError('رمز عبور و تکرار آن یکسان نیستند.')
      return
    }
    setBusy(true)
    try {
      await register(email, password)
      navigate('/login', { replace: true, state: { email: email.trim(), registered: true } })
    } catch (e) {
      setError(e instanceof Error ? e.message : 'ثبت‌نام ناموفق بود.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <section className="auth-panel">
      <h1>ساخت حساب کاربری</h1>
      <form className="customer-form" onSubmit={submit}>
        <fieldset disabled={busy}>
          <label htmlFor="register-email">ایمیل</label>
          <input id="register-email" dir="ltr" type="email" autoComplete="email" maxLength={256} value={email} onChange={e => setEmail(e.target.value)} required />
          <label htmlFor="register-password">رمز عبور</label>
          <input id="register-password" dir="ltr" type={showPassword ? 'text' : 'password'} autoComplete="new-password" minLength={8} maxLength={256} value={password} onChange={e => setPassword(e.target.value)} required aria-describedby="password-hint" />
          <p id="password-hint" className="auth-hint">حداقل ۸ کاراکتر، شامل حرف بزرگ و کوچک انگلیسی، عدد و علامت ویژه.</p>
          <label htmlFor="register-confirm">تکرار رمز عبور</label>
          <input id="register-confirm" dir="ltr" type={showPassword ? 'text' : 'password'} autoComplete="new-password" minLength={8} maxLength={256} value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} required />
          <label className="auth-checkbox"><input type="checkbox" checked={showPassword} onChange={e => setShowPassword(e.target.checked)} /> نمایش رمز عبور</label>
          <button type="submit">{busy ? 'در حال ساخت حساب...' : 'ثبت‌نام'}</button>
        </fieldset>
        {error && <p role="alert" className="auth-error">{error}</p>}
      </form>
      <p>حساب دارید؟ <Link to="/login">وارد شوید</Link></p>
    </section>
  )
}
