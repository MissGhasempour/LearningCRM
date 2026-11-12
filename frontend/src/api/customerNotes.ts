import type { ApiError } from "../types/Customer";
import type { CreateCustomerNoteRequest, CustomerNote, UpdateCustomerNoteRequest, } from "../types/CustomerNote";
import { CUSTOMERS_URL } from "./custmers";


async function getErrorMessage(response : Response) : Promise<string> {
    const details : ApiError | null = await response.json();
    const validationMessage = details?.errors ? Object.values(details?.errors).flat().join(" ") : "";

    return(details?.message || details?.title || validationMessage || `درخواست ناموفق بود. ${response.status}`)
}

export async function getCustomerNotes(customerId : number, signal : AbortSignal) : Promise<CustomerNote[]>{
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/notes`, {credentials: 'include',signal});
    if(!response.ok) {
        throw new Error(await getErrorMessage(response));
    }

    return response.json();
}
export async function CreateCustomerNote(customerId : number, request : CreateCustomerNoteRequest) : Promise<CustomerNote> {
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/notes`, {method : "Post",credentials: 'include', headers : {
        "Content-Type" : "application/json"
    }, body: JSON.stringify(request)});

    if(!response.ok) {
        throw new Error(await getErrorMessage(response))
    }
    return response.json();
}

export async function DeleteCustomerNote(customerId: number , noteId: number):Promise<void> {
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/notes/${noteId}`, {method: "Delete",credentials: 'include'});
    if(!response.ok){
        throw new Error(await getErrorMessage(response));
    }
}

export async function UpdateCustomerNote(customerId: number, noteId: number | null, request: UpdateCustomerNoteRequest):Promise<CustomerNote> {
    const response = await fetch(`${CUSTOMERS_URL}/${customerId}/notes/${noteId}`, {method:"PUT",credentials: 'include',headers: {
        "Content-Type": "application/json"
    }, body:JSON.stringify(request)
    })

    if(!response.ok){
        throw new Error(await getErrorMessage(response));
    }

    return response.json();
}