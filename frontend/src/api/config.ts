const baseUrl = import.meta.env.VITE_API_BASE_URL

if (typeof baseUrl !== 'string' || !baseUrl.trim()) {
  throw new Error('آدرس API در تنظیمات فرانت مشخص نشده است.')
}

export const API_BASE_URL = baseUrl.trim().replace(/\/+$/, '')