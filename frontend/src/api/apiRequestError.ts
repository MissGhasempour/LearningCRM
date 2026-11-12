export class ApiRequestError extends Error {
  status: number
  errors: Record<string, string[]>

  constructor(
    message: string,
    status: number,
    errors: Record<string, string[]> = {},
  ) {
    super(message)

    this.name = 'ApiRequestError'
    this.status = status
    this.errors = errors
  }
}