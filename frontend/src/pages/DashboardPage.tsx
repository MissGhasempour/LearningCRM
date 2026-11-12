import {  useEffect, useState } from 'react'
import { getDashboard } from '../api/dashboard'
import type { DashboardResponse } from '../types/Dashboard'
import { Link } from 'react-router'

function DashboardPage () {
  const [data, setData] = useState<DashboardResponse | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)

  useEffect(()=>{
    const controller = new AbortController();

    async function loadDashboard() {
        setIsLoading(true);
        setError(null);

        try{
            const result = await getDashboard(controller.signal);

            if(!controller.signal.aborted){
                setData(result);
            }
        }catch(error){if(!controller.signal.aborted) {
            setError( error instanceof Error? error.message :  'دریافت آمار ناموفق بود.')
        }}
        finally{
            if(!controller.signal.aborted) {
                setIsLoading(false);
            }
        } 
    }

       loadDashboard()
        return() => controller.abort();
  },[refreshKey])

  return (
    <section>
      <div className="dashboard-header">
        <div>
          <h1>داشبورد</h1>
          <p>خلاصه وضعیت مشتری‌ها و پیگیری‌ها</p>
        </div>

        <button
          type="button"
          disabled={isLoading}
          onClick={() => setRefreshKey(previous => previous + 1)}
        >
          {isLoading ? 'در حال دریافت...' : 'تازه‌سازی آمار'}
        </button>
      </div>

      {isLoading ? (
        <p role="status">در حال دریافت آمار...</p>
      ) : error ? (
        <p role="alert">{error}</p>
      ) : data ? (
        <div className="dashboard-grid">
         <Link to="/customers" className="dashboard-card dashboard-card-link">
            <h2>کل مشتری‌ها</h2>
            <p>{data.totalCustomers.toLocaleString('fa-IR')}</p>
            <span>مشاهده مشتری‌ها</span>
          </Link>
          <article className="dashboard-card">
            <h2>مشتری‌های فعال</h2>
            <p>{data.activeCustomers.toLocaleString('fa-IR')}</p>
          </article>

          <Link
            to="/followups?status=pending"
            className="dashboard-card dashboard-card-link"
            >
                <h2>پیگیری‌های انجام‌نشده</h2>
                <p>{data.pendingFollowUps.toLocaleString('fa-IR')}</p>
                <span>مشاهده پیگیری‌ها</span>
            </Link>

          <Link
            to="/followups?status=completed"
            className="dashboard-card dashboard-card-link"
            >
                <h2>پیگیری‌های انجام‌شده</h2>
                <p>{data.completedFollowUps.toLocaleString('fa-IR')}</p>
                <span>مشاهده پیگیری‌ها</span>
            </Link>

         <Link
            to="/followups?status=overdue"
            className="dashboard-card dashboard-card-link dashboard-card-overdue"
            >
            <h2>پیگیری‌های عقب‌افتاده</h2>
            <p>{data.overdueFollowUps.toLocaleString('fa-IR')}</p>
            <span>مشاهده پیگیری‌ها</span>
        </Link>

          <article className="dashboard-card dashboard-card-today">
            <h2>پیگیری‌های انجام‌نشده امروز</h2>
            <p>{data.todayFollowUps.toLocaleString('fa-IR')}</p>
          </article>
        </div>
      ) : null}
    </section>
  )
}
export default DashboardPage;