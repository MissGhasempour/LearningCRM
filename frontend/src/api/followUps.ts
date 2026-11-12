import type {
  FollowUpPageResponse,
  FollowUpStatus,
} from '../types/CustomerFollowUp'
import { API_BASE_URL } from './config'
import { handleApiError } from './handleApiError'

const FOLLOWUPS_URL = `${API_BASE_URL}/followups`

type GetAllFollowUpsParams = {
  status: FollowUpStatus
  page: number
  pageSize: number
  search?: string
  signal?: AbortSignal
  dueFrom?: string
  dueBefore?: string
}
export async function getAllFollowUps({
  status,
  page,
  pageSize,
  search,
  dueFrom,
  dueBefore,
  signal,
}: GetAllFollowUpsParams): Promise<FollowUpPageResponse> {
  const params = new URLSearchParams({
    page: String(page),
    pageSize: String(pageSize),
  })

  if (status !== 'all') { 
    params.set('status', status)
  }

  const searchText = search?.trim();
  if(searchText) params.set('search', searchText);
 

  if (dueFrom) {
  params.set('dueFrom', dueFrom)
}

  if (dueBefore) {
  params.set('dueBefore', dueBefore)
}
  const queryString = params.toString()

  const response = await fetch(
    FOLLOWUPS_URL + (queryString ? `?${queryString}` : ''),
    {credentials: 'include', signal },
  )

  if (!response.ok) {
    await handleApiError(response, 'دریافت پیگیری ها ناموفق بود')
  }

  return response.json()
}