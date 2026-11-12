import type { Customer } from '../types/Customer'

type CustomersTableProps = {
  customers: Customer[]
  deletingId: number | null
  isLoading: boolean
  isEditing: boolean
  onEdit: (customer: Customer) => void
  onDelete: (customer: Customer) => void
  onDetails: (customer: Customer) => void
  canDelete: boolean
}

function CustomersTable({
  customers,
  deletingId,
  isLoading,
  isEditing,
  onEdit,
  onDelete,
  onDetails,
  canDelete
}: CustomersTableProps) {
  const actionsDisabled =
    deletingId !== null || isLoading || isEditing

  return (
    <table>
      <thead>
        <tr>
          <th>شناسه</th>
          <th>نام مشتری</th>
          <th>شماره تماس</th>
          <th>ایمیل</th>
          <th>وضعیت</th>
          <th>عملیات</th>
        </tr>
      </thead>

      <tbody>
        {customers.map(customer => (
          <tr key={customer.id}>
            <td>{customer.id}</td>
            <td>{customer.fullName}</td>
            <td>{customer.phoneNumber}</td>
            <td>{customer.email ?? '—'}</td>
            <td>{customer.isActive ? 'فعال' : 'غیرفعال'}</td>

            <td>
                <button
                type="button"
                disabled={actionsDisabled}
                onClick={() => onDetails(customer)}
                >
                جزئیات
                </button>
              <button
                type="button"
                disabled={actionsDisabled}
                onClick={() => onEdit(customer)}
              >
                ویرایش
              </button>

              {canDelete && (
  <button
    type="button"
    disabled={deletingId !== null || isLoading || isEditing}
    onClick={() => onDelete(customer)}
  >
    {deletingId === customer.id ? 'در حال حذف...' : 'حذف'}
  </button>
)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

export default CustomersTable