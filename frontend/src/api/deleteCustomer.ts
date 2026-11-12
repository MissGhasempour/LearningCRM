import { handleApiError } from "./handleApiError";
import { CUSTOMERS_URL } from "./custmers";

export async function deleteCustomer(id:number) : Promise<void> {
    const response = await fetch(`${CUSTOMERS_URL}/${id}`, {
        method : "DELETE",
        credentials: 'include'
    });

    if(!response.ok) {
          await handleApiError(response, 'حذف مشتری ناموفق بود')
    }
    
}