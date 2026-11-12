import type { CustomerPageResponse , Customer} from "../types/Customer";
import { API_BASE_URL } from './config'
import { handleApiError } from './handleApiError'


export const CUSTOMERS_URL = `${API_BASE_URL}/customers`;

type GetCustomersParams = {
    page : number,
    pageSize : number,
    search? : string,
    signal : AbortSignal
}

export async function getCustomers({page, pageSize, search, signal} : GetCustomersParams) : Promise<CustomerPageResponse> 
{
    const params = new URLSearchParams({
        page : String(page),
        pageSize : String(pageSize)
    })

    const searchText = search?.trim();
    if(searchText) {
        params.set('search', searchText);
    }

    const response = await fetch(`${CUSTOMERS_URL}?${params.toString()}`, {
        credentials: 'include',
        signal
    })

    if(!response.ok) {
        throw new Error(`دریافت مشتری ها ناموفق بود. ${response.status}`);
    }

    return response.json();
}

export async function getCustomerById(
  id: number,
  signal?: AbortSignal,
): Promise<Customer> {
  const response = await fetch(`${CUSTOMERS_URL}/${id}`, {
    credentials: 'include',
    signal,
  })

  if (!response.ok) {
     await handleApiError(response, 'دریافت جزئیات مشتری ناموفق بود')
  }

  return response.json()
}