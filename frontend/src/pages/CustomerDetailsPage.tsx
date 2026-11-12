import {
  useNavigate,
  useParams,
  useSearchParams,
} from 'react-router'
import CustomerDetails from '../components/CustomersDetail'

function CustomerDetailsPage() {
  const { customerId } = useParams()
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()

  const id = Number(customerId)

  const requestedReturnTo = searchParams.get('returnTo')

const isAllowedReturnTo =
  requestedReturnTo === '/customers' ||
  requestedReturnTo?.startsWith('/customers?') ||
  requestedReturnTo === '/followups' ||
  requestedReturnTo?.startsWith('/followups?')

const returnTo =
  isAllowedReturnTo && requestedReturnTo
    ? requestedReturnTo
    : '/customers';

  if (!Number.isSafeInteger(id) || id <= 0) {
    return <p role="alert">شناسه مشتری معتبر نیست.</p>
  }

  return (
    <CustomerDetails
      key={id}
      customerId={id}
      onClose={() => navigate(returnTo)}
    />
  )
}

export default CustomerDetailsPage