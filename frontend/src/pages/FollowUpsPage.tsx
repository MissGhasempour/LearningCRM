import { useEffect, useState } from 'react'
import { getAllFollowUps } from '../api/followUps'
import { updateFollowUpStatus } from '../api/customerFollowUps'
import {
  Link,
  useLocation,
  useSearchParams,
} from 'react-router'

import type {
  FollowUpListItem,
  FollowUpStatus,
} from '../types/CustomerFollowUp'

function FollowUpsPage() {
  const [followUps, setFollowUps] = useState<FollowUpListItem[]>([])

  const [isLoading, setIsLoading] = useState(true)
  const [loadError, setLoadError] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)

  const [updatingId, setUpdatingId] = useState<number | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)

 
  const [totalCount, setTotalCount] = useState(0)
  const [totalPages, setTotalPages] = useState(0)


  const [dateError, setDateError] = useState<string | null>(null)

  const pageSize = 10
  const [searchParams, setSearchParams] = useSearchParams()

  const statusParam = searchParams.get('status')

  const status: FollowUpStatus =
  statusParam === 'pending' ||
  statusParam === 'completed' ||
  statusParam === 'overdue'
    ? statusParam
    : 'all'

const search = (searchParams.get('search') ?? '').trim()

const pageParam = Number(searchParams.get('page') ?? '1')

const page =
  Number.isSafeInteger(pageParam) && pageParam >= 1
    ? pageParam
    : 1

const from = searchParams.get('from') ?? ''
const to = searchParams.get('to') ?? ''

const fromDate = from ? parseLocalDay(from) : null
const toDate = to ? parseLocalDay(to) : null

const rangeError =
  (from && !fromDate) || (to && !toDate)
    ? 'تاریخ موجود در آدرس معتبر نیست.'
    : from && to && from > to
      ? 'تاریخ شروع نباید بعد از تاریخ پایان باشد.'
      : null

const dueFrom = fromDate?.toISOString()

if (toDate) {
  toDate.setDate(toDate.getDate() + 1)
}

const dueBefore = toDate?.toISOString()

const location = useLocation()

const customerDetailsParams = new URLSearchParams({
  returnTo: location.pathname + location.search,
})
    function updateFilters(values: Record<string, string | undefined>) {
  setSearchParams(previous => {
    const next = new URLSearchParams(previous)

    // با تغییر فیلتر، به صفحه اول برمی‌گردیم.
    next.delete('page')

    for (const [name, value] of Object.entries(values)) {
      if (value) {
        next.set(name, value)
      } else {
        next.delete(name)
      }
    }

    return next
  })
}

function changePage(nextPage: number, replace = false) {
  setSearchParams(previous => {
    const next = new URLSearchParams(previous)

    if (nextPage <= 1) {
      next.delete('page')
    } else {
      next.set('page', String(nextPage))
    }

    return next
  }, { replace })
}
  useEffect(() => {
    const controller = new AbortController()

    async function loadFollowUps() {
      setIsLoading(true)
      setLoadError(null)

      if (rangeError) {
  setLoadError(rangeError)
  setIsLoading(false)
  return
}
      try {
const data = await getAllFollowUps({
  status,
  page,
  pageSize,
  search,
  dueFrom,
  dueBefore,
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

  setFollowUps(data.items)
  setTotalCount(data.totalCount)
  setTotalPages(data.totalPages)

 }     }catch (error) {
        if (!controller.signal.aborted) {
          setLoadError(
            error instanceof Error
              ? error.message
              : 'دریافت پیگیری‌ها ناموفق بود.',
          )
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false)
        }
      }
    }

    loadFollowUps()

    return () => controller.abort()
 }, [
  status,
  refreshKey,
  search,
  page,
  dueFrom,
  dueBefore,
  rangeError,
  setSearchParams,
])
  async function handleStatusChange(followUp: FollowUpListItem) {
    if (updatingId !== null || isLoading) return

    setUpdatingId(followUp.id)
    setActionError(null)

    try {
      await updateFollowUpStatus(
        followUp.customerId,
        followUp.id,
        !followUp.isCompleted,
      )

      setRefreshKey(previous => previous + 1)
    } catch (error) {
      setActionError(
        error instanceof Error
          ? error.message
          : 'تغییر وضعیت ناموفق بود.',
      )
    } finally {
      setUpdatingId(null)
    }
  }

 function parseLocalDay(value: string): Date | null {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) {
    return null
  }

  const [year, month, day] = value.split('-').map(Number)

  const date = new Date(0)
  date.setFullYear(year, month - 1, day)
  date.setHours(0, 0, 0, 0)

  if (
    date.getFullYear() !== year ||
    date.getMonth() !== month - 1 ||
    date.getDate() !== day
  ) {
    return null
  }

  return date
}


  return (
    <section>
      <h1>همه پیگیری‌ها</h1>
      <p>پیگیری مشتری‌های مختلف در یک لیست</p>
<form
  key={search}
  className="search-form"
  onSubmit={event => {
    event.preventDefault()

    const formData = new FormData(event.currentTarget)
    const value = String(formData.get('search') ?? '').trim()

    updateFilters({ search: value || undefined })
    setActionError(null)
  }}
>
  <label htmlFor="followups-search">
    جست‌وجو با نام مشتری یا عنوان پیگیری
  </label>

  <input
    id="followups-search"
    name="search"
    type="search"
    defaultValue={search}
    placeholder="مثلاً مریم یا پیش‌فاکتور"
  />

  <button type="submit" disabled={updatingId !== null}>
    جست‌وجو
  </button>

  <button
    type="button"
    disabled={updatingId !== null}
    onClick={event => {
      event.currentTarget.form?.reset()
      updateFilters({ search: undefined })
      setActionError(null)
    }}
  >
    پاک کردن جست‌وجو
  </button>
</form>


<div className="followups-filter">
<form
  key={`${from}|${to}`}
  className="followups-date-filter"
  onSubmit={event => {
    event.preventDefault()
    setDateError(null)

    const formData = new FormData(event.currentTarget)

    const fromValue = String(formData.get('from') ?? '')
    const toValue = String(formData.get('to') ?? '')

    if (
      (fromValue && !parseLocalDay(fromValue)) ||
      (toValue && !parseLocalDay(toValue))
    ) {
      setDateError('تاریخ معتبر وارد کن.')
      return
    }

    if (fromValue && toValue && fromValue > toValue) {
      setDateError('تاریخ شروع نباید بعد از تاریخ پایان باشد.')
      return
    }

    updateFilters({
      from: fromValue || undefined,
      to: toValue || undefined,
    })

    setActionError(null)
  }}
>
  <label htmlFor="followups-from">از تاریخ</label>

  <input
    id="followups-from"
    name="from"
    type="date"
    defaultValue={from}
    disabled={updatingId !== null}
  />

  <label htmlFor="followups-to">تا تاریخ</label>

  <input
    id="followups-to"
    name="to"
    type="date"
    defaultValue={to}
    disabled={updatingId !== null}
  />

  <button type="submit" disabled={updatingId !== null}>
    اعمال بازه
  </button>

  <button
    type="button"
    disabled={updatingId !== null}
    onClick={event => {
      event.currentTarget.form?.reset()

      updateFilters({
        from: undefined,
        to: undefined,
      })

      setDateError(null)
    }}
  >
    پاک کردن بازه
  </button>

  {(dateError || rangeError) && (
    <p role="alert">{dateError || rangeError}</p>
  )}
</form>
      </div>

      {actionError && <p role="alert">{actionError}</p>}

      {isLoading ? (
        <p>در حال دریافت پیگیری‌ها...</p>
      ) : loadError ? (
        <p role="alert">{loadError}</p>
      ) : followUps.length === 0 ? (
        <p>پیگیری‌ مطابق جست‌وجو و وضعیت انتخاب‌شده پیدا نشد.</p>
      ) : (
        <div className="table-scroll">
          <table>
            <thead>
              <tr>
                <th>مشتری</th>
                <th>عنوان پیگیری</th>
                <th>موعد انجام</th>
                <th>وضعیت</th>
                <th>عملیات</th>
              </tr>
            </thead>

            <tbody>
              {followUps.map(followUp => (
                <tr key={followUp.id}>
                  <td>
  <Link
    className="customer-details-link"
    to={`/customers/${followUp.customerId}?${customerDetailsParams.toString()}`}
  >
    {followUp.customerName}
  </Link>
</td>
                  <td>{followUp.title}</td>

                  <td>
                    <time dateTime={followUp.dueAt}>
                      {new Date(followUp.dueAt).toLocaleString('fa-IR')}
                    </time>
                  </td>

                  <td>
                    {followUp.isCompleted
                      ? 'انجام‌شده'
                      : 'انجام‌نشده'}
                  </td>

                  <td>
                    <button
                      type="button"
                      disabled={updatingId !== null}
                      onClick={() => handleStatusChange(followUp)}
                    >
                      {updatingId === followUp.id
                        ? 'در حال ذخیره...'
                        : followUp.isCompleted
                          ? 'برگرداندن به انجام‌نشده'
                          : 'انجام شد'}
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {!isLoading && !loadError && (
  <div className="followups-pagination">
    <p>
      تعداد نتایج: {totalCount}
      {' | '}
      {totalPages > 0
        ? `صفحه ${page} از ${totalPages}`
        : 'بدون نتیجه'}
    </p>

    <button
      type="button"
      disabled={page <= 1 || updatingId !== null}
      onClick={() => changePage(page - 1)}
    >
      صفحه قبل
    </button>

    <button
      type="button"
      disabled={page >= totalPages || updatingId !== null}
     onClick={() => changePage(page + 1)}
    >
      صفحه بعد
    </button>
  </div>
)}
    </section>
  )
}

export default FollowUpsPage