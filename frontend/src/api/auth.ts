import { API_BASE_URL } from './config'
import { handleApiError } from './handleApiError'

export type CurrentUser = {
  id: string
  email: string
  isAdmin: boolean
}

async function authPost(path: string, body: object, fallback: string, credentials: RequestCredentials = 'omit'): Promise<Response> {
  let response: Response
  try {
    response = await fetch(`${API_BASE_URL}/auth/${path}`, {
      method: 'POST',
      credentials,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    })
  } catch (error) {
    throw new Error('ارتباط با سرور برقرار نشد. اجرای بک‌اند و آدرس API را بررسی کنید.', { cause: error })
  }
  if (response.status === 429) {
    throw new Error('تعداد درخواست‌ها زیاد است. یک دقیقه دیگر تلاش کنید.')
  }
  if (!response.ok) await handleApiError(response, fallback)
  return response
}

// Step 1: register, without creating a session.
export async function register(email: string, password: string): Promise<void> {
  await authPost('register', { email: email.trim(), password }, 'ثبت‌نام ناموفق بود.')
}

// Step 2: login and receive the server's HttpOnly session cookie.
export async function login(email: string, password: string): Promise<void> {
  await authPost('login', { email: email.trim(), password }, 'ورود ناموفق بود.', 'include')
}

export async function getCurrentUser(signal?: AbortSignal): Promise<CurrentUser | null> {
  let response: Response
  try {
    response = await fetch(`${API_BASE_URL}/auth/me`, {
      credentials: 'include',
      signal,
    })
  } catch (error) {
    if (signal?.aborted) throw error
    throw new Error('ارتباط با سرور برقرار نشد. اجرای بک‌اند و آدرس API را بررسی کنید.', { cause: error })
  }
  if (response.status === 401) return null
  if (!response.ok) await handleApiError(response, 'بررسی وضعیت ورود ناموفق بود.')
  return response.json()
}

export async function logout(): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/auth/logout`, {
    method: 'POST',
    credentials: 'include',
  })
  if (response.status === 401) return
  if (!response.ok) await handleApiError(response, 'خروج از حساب ناموفق بود.')
}

export async function forgotPassword(email: string): Promise<string> {
  const response = await authPost('forgot-password', { email: email.trim() }, 'ارسال لینک بازیابی ناموفق بود.')
  return (await response.json() as { message: string }).message
}

export async function resetPassword(email: string, token: string, newPassword: string): Promise<string> {
  const response = await authPost('reset-password', { email, token, newPassword }, 'تغییر رمز عبور ناموفق بود.')
  return (await response.json() as { message: string }).message
}
