import { useState, type FormEvent } from 'react'
import { Link, useLocation, useNavigate } from 'react-router'
import { forgotPassword, resetPassword } from '../api/auth'

// #region PasswordRecovery
export default function PasswordRecoveryPage({ mode }: { mode: 'forgot' | 'reset' }) {
  const location = useLocation()
  const navigate = useNavigate()
  const params = new URLSearchParams(location.hash.slice(1))
  const token = params.get('token') ?? ''
  const resetEmail = params.get('email') ?? ''
  const [email, setEmail] = useState((location.state as { email?: string } | null)?.email ?? '')
  const [password, setPassword] = useState('')
  const [confirm, setConfirm] = useState('')
  const [show, setShow] = useState(false)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const isReset = mode === 'reset'
  const invalidLink = isReset && (!token || !resetEmail)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (busy || invalidLink) return
    setError('')
    if (isReset && password !== confirm) {
      setError('رمز عبور و تکرار آن یکسان نیستند.')
      return
    }
    setBusy(true)
    try {
      const result = isReset
        ? await resetPassword(resetEmail, token, password)
        : await forgotPassword(email.trim())
      setPassword('')
      setConfirm('')
      if (isReset) {
        navigate('/login', { replace: true, state: { email: resetEmail, resetMessage: result } })
      } else {
        setMessage(result)
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : 'عملیات ناموفق بود.')
    } finally { setBusy(false) }
  }

  return (
    <section className="auth-panel">
      <h1>{isReset ? 'تعیین رمز عبور جدید' : 'فراموشی رمز عبور'}</h1>
      {message ? <p role="status" className="auth-success">{message}</p> : invalidLink ? (
        <p role="alert">لینک بازیابی نامعتبر است. <Link to="/forgot-password">درخواست لینک جدید</Link></p>
      ) : (
        <form className="customer-form" onSubmit={submit}>
          <fieldset disabled={busy}>
            {isReset ? <>
              <label htmlFor="new-password">رمز عبور جدید</label>
              <input id="new-password" dir="ltr" type={show ? 'text' : 'password'} autoComplete="new-password" value={password} onChange={e => setPassword(e.target.value)} minLength={8} maxLength={256} required />
              <label htmlFor="confirm-password">تکرار رمز عبور جدید</label>
              <input id="confirm-password" dir="ltr" type={show ? 'text' : 'password'} autoComplete="new-password" value={confirm} onChange={e => setConfirm(e.target.value)} minLength={8} maxLength={256} required />
              <label className="auth-checkbox"><input type="checkbox" checked={show} onChange={e => setShow(e.target.checked)} /> نمایش رمز عبور</label>
              <p className="auth-hint">حداقل ۸ کاراکتر. از حروف بزرگ و کوچک انگلیسی، عدد و علامت ویژه استفاده کنید.</p>
            </> : <>
              <label htmlFor="recovery-email">ایمیل حساب کاربری</label>
              <input id="recovery-email" dir="ltr" type="email" autoComplete="email" value={email} onChange={e => setEmail(e.target.value)} maxLength={256} required />
            </>}
            <button type="submit">{busy ? 'در حال انجام...' : isReset ? 'ذخیره رمز جدید' : 'ارسال لینک بازیابی'}</button>
          </fieldset>
        </form>
      )}
      {error && <p role="alert" className="auth-error">{error}</p>}
      <p><Link to="/login">بازگشت به صفحه ورود</Link></p>
    </section>
  )
}
// #endregion
