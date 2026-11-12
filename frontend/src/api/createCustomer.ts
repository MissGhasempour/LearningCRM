import type {
  Customer,
  CreateCustomerRequest,
} from '../types/Customer'
import { CUSTOMERS_URL } from './custmers'
import { handleApiError } from './handleApiError'

export async function createCustomer(
  request: CreateCustomerRequest,
): Promise<Customer> {
  const response = await fetch(CUSTOMERS_URL, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(request),
  })

  if (!response.ok) {
    await handleApiError(response, 'ثبت مشتری ناموفق بود')
  }

  return response.json()
}