import type { DashboardResponse } from "../types/Dashboard";
import { API_BASE_URL } from './config'

const DASHBOARD_URL = `${API_BASE_URL}/dashboard`;

export async function getDashboard(signal? : AbortSignal) : Promise<DashboardResponse> {
    const response = await fetch(DASHBOARD_URL , {credentials: 'include', signal});

    if(!response.ok) {
        throw new Error(`دریافت آمار داشبورد ناموق بود ${response.status}`)
    }

    return response.json();
}