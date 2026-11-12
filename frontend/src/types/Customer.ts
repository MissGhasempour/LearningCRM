export type Customer = {
  id: number
  fullName: string
  phoneNumber: string
  email: string | null
  isActive: boolean
}

export type CustomerPageResponse = {
  items: Customer[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export type CreateCustomerRequest = {
  fullName: string
  phoneNumber: string
  email: string | null
}

export type UpdateCustomerRequest = CreateCustomerRequest & {
  isActive: boolean
}

export type ApiError = {
  message?: string
  title?: string
  errors?: Record<string, string[]>
}