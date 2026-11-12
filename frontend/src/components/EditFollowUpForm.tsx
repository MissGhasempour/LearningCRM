import { useState } from 'react'
import type { FormEvent } from 'react'
import { updateCustomerFollowUp } from '../api/customerFollowUps'
import type { CustomerFollowUp } from '../types/CustomerFollowUp'


type EditFollowUpFormProps = {
  customerId: number
  followUp: CustomerFollowUp
  onUpdated: () => void
  onCancel: () => void
}

function toLocalInputValue(value: string) : string{
    const date = new Date(value);

    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2, '0')
    const day = String(date.getDate()).padStart(2, '0')
    const hours = String(date.getHours()).padStart(2, '0')
    const minutes = String(date.getMinutes()).padStart(2, '0')
    const seconds = String(date.getSeconds()).padStart(2, '0')
    const milliseconds = String(date.getMilliseconds()).padStart(3, '0')


  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}.${milliseconds}`
}

function EditFollowUpForm({customerId, followUp, onUpdated, onCancel} : EditFollowUpFormProps) {
    const [title, setTitle] = useState(followUp.title);
    const [description, setDescription] = useState(followUp.description ?? "");
    const [dueAt, setDueAt] = useState(() => toLocalInputValue(followUp.dueAt))

    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    async function handleSubmit(event:FormEvent<HTMLFormElement>){
        event.preventDefault();

        if(isSaving) return;

        setError(null);

        const followUpTitle = title.trim();
        const dueDate = new Date(dueAt);

        if(!followUpTitle) {
            setError("عنوان پیگیری را وارد کن.");
            return;
        }

        if(!dueAt || Number.isNaN(dueDate.getTime())) {
            setError("موعد انجام معتبر وارد کن.");
            return;
        }

        setIsSaving(true);

        try{
            await updateCustomerFollowUp(customerId, followUp.id, {
                title: followUpTitle,
                description : description.trim() || null,
                dueAt : dueAt == toLocalInputValue(followUp.dueAt) ? followUp.dueAt : dueDate.toISOString()
            })
        }catch(error){
            setError(error instanceof Error ? error.message : "ویرایش پیگیری ناموفق بود.");
            return;
        }finally{
            setIsSaving(false);
        }

        onUpdated();
    }

      return (
    <form onSubmit={handleSubmit}>
      <h4>ویرایش پیگیری</h4>

      <fieldset disabled={isSaving}>
        <label htmlFor={`edit-followup-title-${followUp.id}`}>
          عنوان
        </label>

        <input
          id={`edit-followup-title-${followUp.id}`}
          value={title}
          onChange={event => setTitle(event.target.value)}
          maxLength={200}
          required
        />

        <label htmlFor={`edit-followup-description-${followUp.id}`}>
          توضیحات
        </label>

        <textarea
          id={`edit-followup-description-${followUp.id}`}
          value={description}
          onChange={event => setDescription(event.target.value)}
          maxLength={2000}
          rows={3}
        />

        <label htmlFor={`edit-followup-due-${followUp.id}`}>
          موعد انجام
        </label>

        <input
          id={`edit-followup-due-${followUp.id}`}
          type="datetime-local"
          step="0.001"
          dir="ltr"
          value={dueAt}
          onChange={event => setDueAt(event.target.value)}
          required
        />

        <button type="submit">
          {isSaving ? 'در حال ذخیره...' : 'ذخیره تغییرات'}
        </button>

        <button type="button" onClick={onCancel}>
          انصراف
        </button>
      </fieldset>

      {error && <p role="alert">{error}</p>}
    </form>
  )
}
export default EditFollowUpForm
