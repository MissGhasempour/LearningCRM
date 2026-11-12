import { useEffect, useState } from 'react'
import {
  useLocation,
  useNavigate,
  useSearchParams,
  useOutletContext
} from 'react-router'
import CreateCustomerForm from '../CreateCustomerForm'
import EditCustomerForm from '../EditCustomerForm'
import type { Customer } from '../types/Customer'
import { getCustomers } from '../api/custmers'
import { deleteCustomer } from '../api/deleteCustomer'
import CustomersTable from '../components/CustomersTable'
import type { CurrentUser } from '../api/auth'


function CustomersPage() {
  const navigate = useNavigate()
  const location = useLocation()
const [searchParams, setSearchParams] = useSearchParams()

const search = (searchParams.get('search') ?? '').trim()

const pageValue = Number(searchParams.get('page') ?? '1')

const page =
  Number.isSafeInteger(pageValue) && pageValue >= 1
    ? pageValue
    : 1

  const [customers, setCustomers] = useState<Customer[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)

  const [deletingId, setDeletingId] = useState<number | null>(null)
  const [deleteError, setDeleteError] = useState<string | null>(null)
  const [editingCustomer, setEditingCustomer] =
    useState<Customer | null>(null)


  const [totalPages, setTotalPages] = useState(0)
  const [totalCount, setTotalCount] = useState(0)

  const { isAdmin } = useOutletContext<CurrentUser>()
  const pageSize = 10

  function applySearch(value: string) {
  setSearchParams(previous => {
    const next = new URLSearchParams(previous)
    const text = value.trim()

    if (text) {
      next.set('search', text)
    } else {
      next.delete('search')
    }

    next.delete('page')

    return next
  })
}

function changePage(nextPage: number) {
  setSearchParams(previous => {
    const next = new URLSearchParams(previous)

    if (nextPage <= 1) {
      next.delete('page')
    } else {
      next.set('page', String(nextPage))
    }

    return next
  })
}
  useEffect(() => {
    const controller = new AbortController()

    async function loadCustomers() {
      setIsLoading(true)
      setError(null)

      try {
        const data = await getCustomers({
          page,
          pageSize,
          search,
          signal: controller.signal,
        })

        if (!controller.signal.aborted) {
        if (page > 1 && page > data.totalPages) {
  const lastPage = Math.max(1, data.totalPages)

  setSearchParams(previous => {
    const next = new URLSearchParams(previous)

    if (lastPage === 1) {
      next.delete('page')
    } else {
      next.set('page', String(lastPage))
    }

    return next
  }, { replace: true })

  return
}
          setCustomers(data.items)
          setTotalCount(data.totalCount)
          setTotalPages(data.totalPages)
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setError(
            error instanceof Error
              ? error.message
              : 'خطایی در دریافت اطلاعات رخ داد.',
          )
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false)
        }
      }
    }

    loadCustomers()

    return () => controller.abort()
}, [refreshKey, search, page, setSearchParams])

  async function handleDelete(customer: Customer) {
    if (deletingId !== null) return

    const confirmed = window.confirm(
      `آیا مشتری ${customer.fullName} حذف شود؟`,
    )

    if (!confirmed) return

    setDeletingId(customer.id)
    setDeleteError(null)

    try {
      await deleteCustomer(customer.id)
      setRefreshKey(previous => previous + 1)
    } catch (error) {
      setDeleteError(
        error instanceof Error
          ? error.message
          : 'خطایی در حذف مشتری رخ داد.',
      )
    } finally {
      setDeletingId(null)
    }
  }

  return (
    <section>
      <h1>مدیریت مشتری‌ها</h1>
      <p>اطلاعات مشتری‌ها از دیتابیس دریافت می‌شود.</p>

      {editingCustomer ? (
        <EditCustomerForm
          key={editingCustomer.id}
          customer={editingCustomer}
          onUpdated={() => {
            setEditingCustomer(null)
            setRefreshKey(previous => previous + 1)
          }}
          onCancel={() => setEditingCustomer(null)}
        />
      ) : (
        <CreateCustomerForm
          onCreated={() => setRefreshKey(previous => previous + 1)}
        />
      )}

    

      <form
  key={search}
  className="search-form"
  onSubmit={event => {
    event.preventDefault()

    const formData = new FormData(event.currentTarget)
    const value = String(formData.get('search') ?? '')

    applySearch(value)
  }}
>
  <label htmlFor="customer-search">
    جست‌وجو با نام یا شماره تماس
  </label>

  <input
    id="customer-search"
    name="search"
    type="search"
    defaultValue={search}
    placeholder="مثلاً مریم یا 5566"
  />

  <button type="submit">جست‌وجو</button>

  <button
    type="button"
    onClick={event => {
      event.currentTarget.form?.reset()
      applySearch('')
    }}
  >
    پاک کردن جست‌وجو
  </button>
</form>
<div
  className="customers-table-scroll"
  role="region"
  aria-label="جدول مشتری‌ها"
  tabIndex={0}
>
      {deleteError && <p role="alert">{deleteError}</p>}

      {isLoading ? (
        <p>در حال دریافت اطلاعات...</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : customers.length === 0 ? (
        <p>
          {search
            ? 'مشتری‌ای مطابق جست‌وجو پیدا نشد.'
            : 'مشتری‌ای ثبت نشده است.'}
        </p>
      ) : (
        <CustomersTable
          customers={customers}
          deletingId={deletingId}
          isLoading={isLoading}
          isEditing={editingCustomer !== null}
          onEdit={customer => {
            setDeleteError(null)
            setEditingCustomer(customer)
          }}
          onDelete={handleDelete}
         onDetails={customer => {
  const returnTo = location.pathname + location.search

  const params = new URLSearchParams({
    returnTo,
  })

  navigate(
    `/customers/${customer.id}?${params.toString()}`,
  )
}}
canDelete={isAdmin}
        />
      )}
</div>
      {!isLoading && !error && (
        <div className="customers-pagination">
          <p>
            تعداد نتایج: {totalCount}
            {' | '}
            {totalPages > 0
              ? `صفحه ${page} از ${totalPages}`
              : 'بدون نتیجه'}
          </p>

          <button
            type="button"
            disabled={
              page <= 1 ||
              deletingId !== null ||
              editingCustomer !== null
            }
            onClick={() => changePage(page - 1)}
          >
            صفحه قبل
          </button>

          <button
            type="button"
            disabled={
              page >= totalPages ||
              deletingId !== null ||
              editingCustomer !== null
            }
            onClick={() => changePage(page + 1)}
          >
            صفحه بعد
          </button>
        </div>
      )}
    </section>
  )
}

export default CustomersPage