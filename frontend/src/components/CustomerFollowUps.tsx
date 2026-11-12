import { useEffect, useState, type FormEvent } from "react"
import type { CustomerFollowUp, FollowUpStatus } from "../types/CustomerFollowUp"
import { createCustomerFollowUp, getCustomerFollowUps, updateFollowUpStatus, deleteCustomerFollowUp } from "../api/customerFollowUps";
import EditFollowUpForm from './EditFollowUpForm'

type CustomerFollowUpsProps = {
    customerId : number
}
function CustomerFollowUps({customerId} : CustomerFollowUpsProps) {
    const [followUps, setFollowUps] = useState<CustomerFollowUp[]>([]);

    const [title, setTitle] = useState("");
    const [description, setDescription] = useState("");
    const [dueAt, setDueAt] = useState("");
    
    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [updatingId, setUpdatingId] = useState<number | null>(null)

    const [loadError, setLoadError] = useState<string | null>(null);
    const [actionError, setActionError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);

    const [refreshKey, setRefreshKey] = useState(0);
    const [now, setNow] = useState(() => Date.now())

    const [editingFollowUpId, setEditingFollowUpId] = useState<number | null>(null);
    const [deletingId, setDeletingId] = useState<number | null>(null);
    const [status, setStatus] = useState<FollowUpStatus>('all');
    const isBusy = updatingId !== null || isSaving || editingFollowUpId !== null || deletingId !== null;

   useEffect(() => {
  const controller = new AbortController()

  async function loadFollowUps() {
    setIsLoading(true)
    setLoadError(null)

    try {
      const data = await getCustomerFollowUps(
        customerId,
        controller.signal,
        status
      )

      if (controller.signal.aborted) return

      setFollowUps(data)
    } catch (error) {
      if (controller.signal.aborted) return

      setLoadError(
        error instanceof Error
          ? error.message
          : 'دریافت پیگیری‌ها ناموفق بود.',
      )
    } finally {
      if (!controller.signal.aborted) {
        setIsLoading(false)
      }
    }
  }

  loadFollowUps()

  return () => controller.abort()
}, [customerId, refreshKey, status])

    useEffect(() => {
  const intervalId = window.setInterval(() => {
    setNow(Date.now())
  }, 30_000)

  return () => window.clearInterval(intervalId)
}, [])

    async function handleSubmit(event:FormEvent<HTMLFormElement>){
        event.preventDefault();

        if(isBusy) return;

        setActionError(null);
        setSuccess(null);

        const followUpTitle = title.trim();
        const dueDate = new Date(dueAt)
        if(!followUpTitle){
            setActionError("عنوان پیگیری را وارد کن.")
            return;
        }

        if(!dueAt || Number.isNaN(dueDate.getTime())) {
            setActionError("موعد انجام معتبر وارد کن");
            return;
        }

        setIsSaving(true);

        try{
            await createCustomerFollowUp(customerId, {
                title: followUpTitle,
                description: description.trim() || null,
                dueAt: dueDate.toISOString()
            })

            setTitle("");
            setDescription("");
            setDueAt("");

            setSuccess("پیگیری با موفقیت ثبت شد.");
            setRefreshKey(previous => previous + 1);
        }catch(error)
        {
            setActionError(error instanceof Error? error.message : "ثبت پیگیری ناموفق بود."); 
       }
        finally
        {
            setIsSaving(false);
        }
    }

    async function handleStatusChange(followUp: CustomerFollowUp) {
        if(isBusy || isLoading) return;

        setUpdatingId(followUp.id);
        setActionError(null);
        setSuccess(null);

        try{
            await updateFollowUpStatus(customerId, followUp.id, !followUp.isCompleted);

            setSuccess("وضعیت پیگیری تغییر کرد.");
            setRefreshKey(previous => previous + 1);
            
        }catch(error) {
            setActionError(error instanceof Error ? error.message : "تغییر وضعیت ناموفق بود.");
        }
        finally{
            setUpdatingId(null)
        }
    }

    async function handleDelete(followUp : CustomerFollowUp) {
        if(isBusy || isLoading) return;

        const confirmed = window.confirm(`آیا پیگیری ${followUp.title} حذف شود؟`);
        if(!confirmed) return;

        setDeletingId(followUp.id);
        setActionError(null);
        setSuccess(null);
        try{
            await deleteCustomerFollowUp(customerId, followUp.id);
            
            setSuccess("پیگیری با موفقیت حذف شد.");
            setRefreshKey(previous => previous + 1);
        }catch(error){
            setActionError(error instanceof Error ? error.message : "حذف پیگیری ناموفق بود.");
        }finally{
            setDeletingId(null);
        }
    }

     return (
    <section className="customer-followups">
      <h3>پیگیری‌های مشتری</h3>

      <form onSubmit={handleSubmit}>
        <fieldset disabled={isBusy}>
          <label htmlFor={`followup-title-${customerId}`}>
            عنوان پیگیری
          </label>

          <input
            id={`followup-title-${customerId}`}
            value={title}
            onChange={event => setTitle(event.target.value)}
            maxLength={200}
            required
          />

          <label htmlFor={`followup-description-${customerId}`}>
            توضیحات
          </label>

          <textarea
            id={`followup-description-${customerId}`}
            value={description}
            onChange={event => setDescription(event.target.value)}
            maxLength={2000}
            rows={3}
          />

          <label htmlFor={`followup-due-${customerId}`}>
            موعد انجام
          </label>

          <input
            id={`followup-due-${customerId}`}
            type="datetime-local"
            dir="ltr"
            value={dueAt}
            onChange={event => setDueAt(event.target.value)}
            required
          />

          <button type="submit">
            {isSaving ? 'در حال ثبت...' : 'ثبت پیگیری'}
          </button>
        </fieldset>
      </form>

        <div className="followups-filter">
  <label htmlFor={`followup-status-${customerId}`}>
    نمایش پیگیری‌ها
  </label>

  <select
    id={`followup-status-${customerId}`}
    value={status}
    disabled={isBusy}
    onChange={event => {
      const value = event.target.value

      if (
        value === 'all' ||
        value === 'pending' ||
        value === 'completed' ||
        value === 'overdue'
      ) {
        setStatus(value)
        setActionError(null)
        setSuccess(null)
      }
    }}
  >
    <option value="all">همه</option>
    <option value="pending">انجام‌نشده</option>
    <option value="completed">انجام‌شده</option>
    <option value="overdue">عقب‌افتاده</option>
  </select>
</div>
      {actionError && <p role="alert">{actionError}</p>}
      {success && <p role="status">{success}</p>}

      {isLoading ? (
        <p>در حال دریافت پیگیری‌ها...</p>
      ) : loadError ? (
        <div>
          <p role="alert">{loadError}</p>

          <button
            type="button"
            onClick={() => setRefreshKey(previous => previous + 1)}
          >
            تلاش مجدد
          </button>
        </div>
      ) : followUps.length === 0 ? (
        <p>
  {status === 'all'
    ? 'هنوز پیگیری‌ ثبت نشده است.'
    : 'پیگیری‌ مطابق این وضعیت پیدا نشد.'}
</p>
      ) : (
        <ul className="followups-list">
          {followUps.map(followUp => {
           const isOverdue =
  !followUp.isCompleted &&
  new Date(followUp.dueAt).getTime() < now

            return (
             <li key={followUp.id}>
  {editingFollowUpId === followUp.id ? (
    <EditFollowUpForm
      key={followUp.id}
      customerId={customerId}
      followUp={followUp}
      onUpdated={() => {
        setEditingFollowUpId(null)
        setSuccess('پیگیری با موفقیت ویرایش شد.')
        setRefreshKey(previous => previous + 1)
      }}
      onCancel={() => setEditingFollowUpId(null)}
    />
  ) : (
    <>
      <h4>{followUp.title}</h4>

      {followUp.description && (
        <p>{followUp.description}</p>
      )}

      <p>
        موعد:
        {' '}
        <time dateTime={followUp.dueAt}>
          {new Date(followUp.dueAt).toLocaleString('fa-IR')}
        </time>
      </p>

      <p>
        وضعیت:
        {' '}
        {followUp.isCompleted
          ? 'انجام‌شده'
          : isOverdue
            ? 'عقب‌افتاده'
            : 'انجام‌نشده'}
      </p>

      <button
        type="button"
        disabled={isBusy || isLoading}
        onClick={() => {
          setActionError(null)
          setSuccess(null)
          setEditingFollowUpId(followUp.id)
        }}
      >
        ویرایش پیگیری
      </button>

      <button
        type="button"
        disabled={isBusy || isLoading}
        onClick={() => handleStatusChange(followUp)}
      >
        {updatingId === followUp.id
          ? 'در حال ذخیره...'
          : followUp.isCompleted
            ? 'برگرداندن به انجام‌نشده'
            : 'علامت‌گذاری به انجام‌شده'}
      </button>
      <button
  type="button"
  className="delete-followup-button"
  disabled={isBusy || isLoading}
  onClick={() => handleDelete(followUp)}
>
  {deletingId === followUp.id
    ? 'در حال حذف...'
    : 'حذف پیگیری'}
</button>
    </>
  )}
</li>
            )
          })}
        </ul>
      )}
    </section>
  )
}
export default CustomerFollowUps;