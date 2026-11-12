import type { Customer, UpdateCustomerRequest } from "../types/Customer";
import { CUSTOMERS_URL } from "./custmers";
import { handleApiError } from "./handleApiError";


export async function updateCustomer(id:number, request : UpdateCustomerRequest) : Promise<Customer> {
    const response = await fetch(`${CUSTOMERS_URL}/${id}`, {method : "PUT"
        ,credentials: 'include',
         headers: {
        "Content-Type" : "application/json"
    } , body: JSON.stringify(request)})
    
    if(!response.ok) {  
        await handleApiError(response, 'ویرایش مشتری ناموفق بود')
    }

    return response.json();
}