import { useState, type FormEvent } from "react";
import { createCustomer } from "./api/createCustomer";
import { ApiRequestError } from './api/apiRequestError'


type CreateCustomerFormProps = {
    onCreated : () => void
};



function CreateCustomerForm ({onCreated} : CreateCustomerFormProps) {
    const [fullName, setFullName] = useState("");
    const [phoneNumber, setPhoneNumber] = useState("");
    const [email, setEmail] = useState("");

    const [isSaving, setIsSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);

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
        setSuccess(null);
        setFieldErrors({});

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
            await createCustomer({
                fullName : name,
                phoneNumber : phone,
                email : email.trim() || null
            });

     
            setFullName("");
            setPhoneNumber("");
            setEmail("");
            setSuccess('مشتری با موفقیت ثبت شد.');

            onCreated();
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
            <h2>ثبت مشتری جدید</h2>

            <fieldset disabled={isSaving}>
                <label htmlFor="fullName">نام مشتری</label>
                <input
                id="fullName"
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
            <label htmlFor="phoneNumber">شماره تماس</label>
            <input
            id="phoneNumber"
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
            <label htmlFor="email">ایمیل</label>
            <input
            id="email"
            type="email"
            dir="ltr"
            value={email}
            onChange={event => setEmail(event.target.value)}
            aria-invalid={Boolean(getFieldError('Email'))}
            />
{getFieldError('Email') && (
  <p className="field-error" role="alert">
    {getFieldError('Email')}
  </p>
)}
            <button type="submit">
            {isSaving ? 'در حال ثبت...' : 'ثبت مشتری'}
            </button>
      </fieldset>

      {error && <p role="alert">{error}</p>}
      {success && <p role="status">{success}</p>}
    </form>
        )
    }


export default CreateCustomerForm;
