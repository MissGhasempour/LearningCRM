import { useEffect, useState } from 'react'
import { getCustomerById } from '../api/custmers'
import type { Customer } from '../types/Customer'
import CustomerNotes from './CustomerNotes'
import CustomerFollowUps from './CustomerFollowUps'

type CustomerDetailsProps = {
  customerId: number
  onClose: () => void
}

function CustomerDetails({
  customerId,
  onClose,
}: CustomerDetailsProps) {
  const [customer, setCustomer] = useState<Customer | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadDetails() {
      setIsLoading(true)
      setError(null)

      try {
        const data = await getCustomerById(
          customerId,
          controller.signal,
        )

        if (!controller.signal.aborted) {
          setCustomer(data)
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setError(
            error instanceof Error
              ? error.message
              : 'خطایی در دریافت جزئیات رخ داد.',
          )
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false)
        }
      }
    }

    loadDetails()

    return () => controller.abort()
  }, [customerId])

  return (
    <section className="customer-details">
      <button type="button" onClick={onClose}>
        بستن جزئیات
      </button>

      <h2>جزئیات مشتری</h2>

      {isLoading ? (
        <p>در حال دریافت جزئیات...</p>
      ) : error ? (
        <p role="alert">{error}</p>
) : customer ? (
  <>
    <dl>
      <dt>شناسه</dt>
      <dd>{customer.id}</dd>

      <dt>نام مشتری</dt>
      <dd>{customer.fullName}</dd>

      <dt>شماره تماس</dt>
      <dd dir="ltr">{customer.phoneNumber}</dd>

      <dt>ایمیل</dt>
      <dd>{customer.email ?? '—'}</dd>

      <dt>وضعیت</dt>
      <dd>{customer.isActive ? 'فعال' : 'غیرفعال'}</dd>
    </dl>

    <CustomerNotes
      key={customer.id}
      customerId={customer.id}
    />

    <CustomerFollowUps
  key={customer.id}
  customerId={customer.id}
/>
  </>
) : null}</section>
  )
}

export default CustomerDetails