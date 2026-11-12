import { useEffect, useState, type FormEvent } from "react"
import type { CustomerNote } from "../types/CustomerNote"
import { CreateCustomerNote, getCustomerNotes, DeleteCustomerNote, UpdateCustomerNote } from "../api/customerNotes";


type CustomerNotesProps = {
    customerId : number
}

function CustomerNotes({customerId}: CustomerNotesProps) 
{
    const [notes, setNotes] = useState<CustomerNote[]>([]);
    const [text, setText] = useState("");
    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);

    const [loadError, setLoadError] = useState<string | null>(null);
    const [saveError, setSaveError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);

    const [deletingId , setDeletingId] = useState<number | null>(null);
    const [deleteError, setDeleteError] = useState<string | null>(null);

    const [editingNoteId, setEditingNoteId] = useState<number | null>(null)
    const [editText, setEditText] = useState('')
    const [isUpdating, setIsUpdating] = useState(false)
    const [editError, setEditError] = useState<string | null>(null)

    const [refreshKey, setRefreshKey] = useState(0);

    useEffect(() => {
        const controller = new AbortController();
        async function  loadNotes() {
            setIsLoading(true);
            setLoadError(null);

            try{
                const data = await getCustomerNotes(customerId, controller.signal);

                if(!controller.signal.aborted){
                    setNotes(data);
                }
            }
            catch(error){
                if(!controller.signal.aborted){
                    setLoadError(error instanceof Error ? error.message : 
                        "دریافت یادداشت ها ناموفق بود."
                    ) 
                }
            }finally{
                setIsLoading(false)
            }

            
            
        }
        loadNotes();
        return () => controller.abort();
    }, [customerId ,refreshKey])

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        if(isSaving) return;

        setSaveError(null);
        setSuccess(null);

        const noteText = text.trim();
        if(!noteText) {
            setSaveError("متن یادداشت را وارد کنید.")
            return
        }

        setIsSaving(true)

        try{
            await CreateCustomerNote(customerId, {text : noteText})
            setText("")
            setSuccess("یادداشت با موفقیت ثبت شد.")
            setRefreshKey(previous => previous + 1)
        }catch(error){
            setSaveError(error instanceof Error ? error.message : "یادداشت با موفقیت ثبت نشد.")
        }finally{
            setIsSaving(false)
        }
    }

    async function handleDelete(noteId: number) {
        if(deletingId !== null || isSaving) return;

        const confirmed = window.confirm("آیا این یادداشت حذف شود ؟");
        if(!confirmed) return;

        setDeletingId(noteId);
        setDeleteError(null);
        setSuccess(null);

        try{
            await DeleteCustomerNote(customerId, noteId);

            setRefreshKey(previous => previous + 1);
        }catch(error) {
            setDeleteError(error instanceof Error ? error.message : "حذف یادداشت ناموفق بود.");
        }finally{
            setDeletingId(null);
        }
    }

    async function handleUpdate(event: FormEvent<HTMLFormElement>){
        event.preventDefault();

        if(editingNoteId == null || 
            isUpdating ||
            isSaving ||
            deletingId !== null
        ) {
            return;
        }

        setEditError(null);
        const noteText = editText.trim();
        if(!noteText){
            setEditError("متن یادداشت را وارد کنید.");
            return;
        }

        setIsUpdating(true);

        try{
            await UpdateCustomerNote(customerId, editingNoteId, {
                text : noteText
            })

            setEditingNoteId(null);
            setEditText("");
            setSuccess("یادداشت با موفقیت ویرایش شد.");
            setRefreshKey(previous => previous + 1);
        }catch(error){
            setEditError(error instanceof Error ? error.message : "ویرایش یادداشت ناموفق بود.");
        }finally{
            setIsUpdating(false);
        }
    }
      return (
    <section className="customer-notes">
      <h3>یادداشت‌های مشتری</h3>

      <form onSubmit={handleSubmit}>
        <label htmlFor={`note-text-${customerId}`}>
          یادداشت جدید
        </label>

        <textarea
          id={`note-text-${customerId}`}
          value={text}
          onChange={event => setText(event.target.value)}
          maxLength={2000}
          rows={4}
          disabled={isSaving || deletingId !== null || editingNoteId !== null}
          required
        />

        <button type="submit" disabled={isSaving}>
          {isSaving ? 'در حال ثبت...' : 'ثبت یادداشت'}
        </button>

        {saveError && <p role="alert">{saveError}</p>}
        {success && <p role="status">{success}</p>}
      </form>

      {deleteError && <p role="alert">{deleteError}</p>}
      {isLoading ? (
        <p>در حال دریافت یادداشت‌ها...</p>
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
      ) : notes.length === 0 ? (
        <p>هنوز یادداشتی برای این مشتری ثبت نشده است.</p>
      ) : (
        <ul className="notes-list">
          {notes.map(note => (
            <li key={note.id}>
            {editingNoteId === note.id ? (
                <form onSubmit={handleUpdate}>
                <label htmlFor={`edit-note-${note.id}`}>
                    ویرایش متن یادداشت
                </label>

      <textarea
        id={`edit-note-${note.id}`}
        value={editText}
        onChange={event => setEditText(event.target.value)}
        maxLength={2000}
        rows={4}
        disabled={isUpdating}
        required
      />

      <button type="submit" disabled={isUpdating}>
        {isUpdating ? 'در حال ذخیره...' : 'ذخیره تغییرات'}
      </button>

      <button
        type="button"
        disabled={isUpdating}
        onClick={() => {
          setEditingNoteId(null)
          setEditText('')
          setEditError(null)
        }}
      >
        انصراف
      </button>

      {editError && <p role="alert">{editError}</p>}
    </form>
  ) : (
    <>
      <p>{note.text}</p>

      <time dateTime={note.createdAt}>
        {new Date(note.createdAt).toLocaleString('fa-IR')}
      </time>

      <div>
        <button
          type="button"
          disabled={
            isSaving ||
            isLoading ||
            deletingId !== null ||
            editingNoteId !== null
          }
          onClick={() => {
            setEditingNoteId(note.id)
            setEditText(note.text)
            setEditError(null)
            setDeleteError(null)
            setSuccess(null)
          }}
        >
          ویرایش یادداشت
        </button>

        <button
          type="button"
          className="delete-note-button"
          disabled={
            isSaving ||
            isLoading ||
            deletingId !== null ||
            editingNoteId !== null
          }
          onClick={() => handleDelete(note.id)}
        >
          {deletingId === note.id
            ? 'در حال حذف...'
            : 'حذف یادداشت'}
        </button>
      </div>
    </>
  )}
</li>
          ))}
        </ul>
      )}
    </section>
  )
}
export default CustomerNotes;