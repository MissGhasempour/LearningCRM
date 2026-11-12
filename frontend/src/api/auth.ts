import { API_BASE_URL } from './config'
import { handleApiError } from './handleApiError'

export type CurrentUser = {
  id: string
  email: string
  isAdmin: boolean
}

export async function login(email:string, 
    password : string 
) : Promise <void> {
    const response = await fetch(`${API_BASE_URL}/auth/login`, {method : "Post", 
        credentials : "include" ,
        headers : {
            "Content-Type" : "application/json"
        },
        body: JSON.stringify({email , password})
    })

    if(!response.ok){
        await handleApiError(response, "ورود ناموفق بود.")
    }
}

export async function getCurrentUser(signal?:AbortSignal) : Promise<CurrentUser | null> {
    const response = await fetch(`${API_BASE_URL}/auth/me`, {
        credentials : "include",
        signal
    })
    if(response.status === 401) return null;
    if(!response.ok) {
        await handleApiError(response , "بررسی وضعیت ورود ناموفق بود.")
    }

    return response.json();
}

export async function logout(): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/auth/logout`, {
    method: 'POST',
    credentials: 'include',
  })

  if (response.status === 401) {
    return
  }

  if (!response.ok) {
    await handleApiError(response, 'خروج از حساب ناموفق بود')
  }
}