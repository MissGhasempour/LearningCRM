import type { ApiError } from "../types/Customer";
import type { CreateCustomerFollowUpRequest, CustomerFollowUp, UpdateCustomerFollowUpRequest, FollowUpStatus } from "../types/CustomerFollowUp";
import { CUSTOMERS_URL } from "./custmers";

async function getErrorMessage(response : Response) : Promise<string>{
    const details : ApiError | null = await response.json();
    const validationMessages = details?.errors ? Object.values(details.errors).flat().join("") : "";

    return(details?.message || 
        validationMessages ||
        details?.title ||
        `درخواست ناموفق بود. ${response.status}`
    );
}

export async function getCustomerFollowUps(
  customerId: number,
  signal?: AbortSignal,
  status: FollowUpStatus = 'all',
): Promise<CustomerFollowUp[]> {
  const params = new URLSearchParams()

  if (status !== 'all') {
    params.set('status', status)
  }

  const queryString = params.toString()

  const url =
    `${CUSTOMERS_URL}/${customerId}/followups` +
    (queryString ? `?${queryString}` : '')

  const response = await fetch(url, {credentials : "include", signal })

  if (!response.ok) {
    throw new Error(await getErrorMessage(response))
  }

  return response.json()
}

export async function createCustomerFollowUp(customerId : number, request: CreateCustomerFollowUpRequest) : Promise<CustomerFollowUp> 
{
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/followups`, {method: "Post" ,
        credentials: 'include',
        headers : {
        "Content-Type": "application/json"
    }, body: JSON.stringify(request)});

    if(!response.ok){
        throw new Error(await getErrorMessage(response));
    }

    return response.json();
}

export async function updateFollowUpStatus(customerId: number, followUpId:number, isCompleted:boolean):Promise<CustomerFollowUp> 
{
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/followups/${followUpId}/status`,
        {method: "PUT",
            credentials: 'include',
            headers: {
                "Content-Type" : "application/json"
            },
            body: JSON.stringify({isCompleted})
        }
    )
    if(!response.ok){
        throw new Error(await getErrorMessage(response));
    }

    return response.json();
}

export async function updateCustomerFollowUp(customerId : number, followUpId: number, request : UpdateCustomerFollowUpRequest):Promise<CustomerFollowUp> {
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/followUps/${followUpId}`, {method : "PUT", 
        credentials: 'include',
        headers:{
            "Content-Type" : "application/json"
        },
        body: JSON.stringify(request)
    });
    if(!response.ok) {
        throw new Error(await getErrorMessage(response));
    }

    return response.json();
}

export async function deleteCustomerFollowUp(customerId : number, followUpId : number): Promise<void> {
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/followUps/${followUpId}`, {
        method: "DELETE",
        credentials: 'include'
    });

    if(!response.ok){
        throw new Error (await getErrorMessage(response));
    }
}