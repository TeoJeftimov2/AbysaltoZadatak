import { ApiError } from '../api/http'

/** A message to show the user for a failed request. */
export function errorMessage(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.status === 503) return 'The product catalog is unavailable right now. Please try again shortly.'
    return error.message
  }
  return 'Something went wrong. Please try again.'
}

/**
 * The validation message for one form field. ASP.NET Core keys field errors by property name ("Username"),
 * so the lookup ignores case.
 */
export function fieldError(error: unknown, field: string): string | undefined {
  if (!(error instanceof ApiError)) return undefined
  const key = Object.keys(error.fieldErrors).find((k) => k.toLowerCase() === field.toLowerCase())
  return key ? error.fieldErrors[key]?.[0] : undefined
}

/** True when the error is only field validation, already shown next to the fields. */
export function isValidationOnly(error: unknown): boolean {
  return error instanceof ApiError && Object.keys(error.fieldErrors).length > 0
}
