export type CustomerFollowUp = {
  id: number
  customerId: number
  title: string
  description: string | null
  dueAt: string
  isCompleted: boolean
  createdAt: string
}

export type CreateCustomerFollowUpRequest = {
  title: string
  description: string | null
  dueAt: string
}

export type UpdateCustomerFollowUpRequest = {
  title: string
  description: string | null
  dueAt: string
}

export type FollowUpStatus =
  | 'all'
  | 'pending'
  | 'completed'
  | 'overdue'


export type FollowUpListItem = CustomerFollowUp & {
  customerName: string
}

export type FollowUpPageResponse = {
  items: FollowUpListItem[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}