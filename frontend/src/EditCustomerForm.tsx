import { useState, type FormEvent } from "react"
import type { Customer } from './types/Customer'
import { updateCustomer } from './api/updateCustomer'
import { ApiRequestError } from './api/apiRequestError'


type EditCustomerFormProps = {
    customer : Customer,
    onUpdated : () => void,
    onCancel: () => void
}


function EditCustomerForm({customer, onUpdated, onCancel} : EditCustomerFormProps) {
    const [fullName, setFullName] = useState(customer.fullName);
    const [phoneNumber, setPhoneNumber] = useState(customer.phoneNumber);
    const [email, setEmail] = useState(customer.email ?? null);
    const [isActive, setIsActive] = useState(customer.isActive);

    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})

    function getFieldError(name: string) {
  const camelName = name[0].toLowerCase() + name.slice(1)

  return (
    fieldErrors[name] ??
    fieldErrors[camelName] ??
    []
  ).join(' ')
}
    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if(isSaving) return;

        setError(null);
        setFieldErrors({})

        const name = fullName.trim();
        const phone = phoneNumber.trim();

    if (!name || !phone) {
  const errors: Record<string, string[]> = {}

  if (!name) {
    errors.FullName = ['نام مشتری الزامی است.']
  }

  if (!phone) {
    errors.PhoneNumber = ['شماره تماس الزامی است.']
  }

  setFieldErrors(errors)
  return
}

        setIsSaving(true);

        try {
             await updateCustomer(customer.id, {
                fullName: name,
                phoneNumber: phone,
                email: email?.trim() || null,
                isActive,
            })

            onUpdated();
        } catch (error) {
  if (error instanceof ApiRequestError) {
    setFieldErrors(error.errors)
    setError(error.message)
  } else {
    setError(
      error instanceof Error
        ? error.message
        : 'ارتباط با سرور ناموفق بود.',
    )
  }
}finally{
            setIsSaving(false);
        }

       
    }

        return(
        <form className="customer-form" onSubmit={handleSubmit}>
            <h2>ویرایش مشتری: {customer.fullName}</h2>

        <fieldset disabled={isSaving}>
            <label htmlFor="edit-fullName">نام مشتری</label>
            <input
            id="edit-fullName"
            value={fullName}
            onChange={event => setFullName(event.target.value)}
            maxLength={100}
            aria-invalid={Boolean(getFieldError('FullName'))}
            required
            />
{getFieldError('FullName') && (
  <p className="field-error" role="alert">
    {getFieldError('FullName')}
  </p>
)}
        <label htmlFor="edit-phoneNumber">شماره تماس</label>
        <input
          id="edit-phoneNumber"
          type="tel"
          dir="ltr"
          value={phoneNumber}
          onChange={event => setPhoneNumber(event.target.value)}
          maxLength={20}
          aria-invalid={Boolean(getFieldError('PhoneNumber'))}
          required
        />
{getFieldError('PhoneNumber') && (
  <p className="field-error" role="alert">
    {getFieldError('PhoneNumber')}
  </p>
)}
        <label htmlFor="edit-email">ایمیل</label>
        <input
          id="edit-email"
          type="email"
          dir="ltr"
          value={email || undefined}
          onChange={event => setEmail(event.target.value)}
          aria-invalid={Boolean(getFieldError('Email'))}
        />
{getFieldError('Email') && (
  <p className="field-error" role="alert">
    {getFieldError('Email')}
  </p>
)}
        <label>
          <input
            type="checkbox"
            checked={isActive}
            onChange={event => setIsActive(event.target.checked)}
          />
          مشتری فعال است
        </label>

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
export default EditCustomerForm;