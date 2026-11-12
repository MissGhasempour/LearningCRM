import { ApiRequestError } from './apiRequestError'
import type { ApiError } from '../types/Customer'

export async function handleApiError(
  response: Response,
  fallbackMessage: string,
): Promise<never> {
  const details: ApiError | null = await response
    .json()
    .catch(() => null)

  const errors = details?.errors ?? {}

  const validationMessages = Object.values(errors)
    .flat()
    .join(' ')

  const message =
    details?.message ||
    validationMessages ||
    details?.title ||
    `${fallbackMessage}: ${response.status}`

  throw new ApiRequestError(
    message,
    response.status,
    errors,
  )
}