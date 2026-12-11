import { getToken, notifyUnauthorized } from '../auth/tokenStore'

// Empty in development: requests go to /api on the Vite dev server, which proxies them to the API.
const baseUrl = import.meta.env.VITE_API_BASE_URL ?? ''

/** Field-level validation messages from an ASP.NET Core ValidationProblemDetails response. */
export type FieldErrors = Record<string, string[]>

/** A non-2xx response from the API, carrying the ProblemDetails it returned. */
export class ApiError extends Error {
  readonly status: number
  readonly fieldErrors: FieldErrors

  constructor(status: number, message: string, fieldErrors: FieldErrors = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

interface ProblemDetailsBody {
  title?: string
  detail?: string
  errors?: FieldErrors
}

async function toApiError(response: Response): Promise<ApiError> {
  let body: ProblemDetailsBody = {}
  try {
    body = (await response.json()) as ProblemDetailsBody
  } catch {
    // Not JSON (e.g. a proxy error page); fall back to the status text.
  }
  const message = body.detail ?? body.title ?? (response.statusText || `Request failed (${response.status})`)
  return new ApiError(response.status, message, body.errors ?? {})
}

/**
 * Fetch wrapper used by every Orval-generated request: prefixes the base URL, adds the JWT and turns error
 * responses into {@link ApiError}. A 401 on an authenticated request means the token expired or is no longer
 * valid, so the session is ended.
 */
export async function apiFetch<T>(url: string, options: RequestInit = {}): Promise<T> {
  const token = getToken()
  const headers = new Headers(options.headers)
  if (token) headers.set('Authorization', `Bearer ${token}`)

  const response = await fetch(`${baseUrl}${url}`, { ...options, headers })

  if (!response.ok) {
    if (response.status === 401 && token) notifyUnauthorized()
    throw await toApiError(response)
  }

  if (response.status === 204) return undefined as T
  const text = await response.text()
  return (text ? JSON.parse(text) : undefined) as T
}

/**
 * Orval types the `error` of every generated hook as `ErrorType<…>` when this file exports it. Whatever the
 * spec declares, what the hooks actually receive is the ApiError thrown above.
 */
export type ErrorType<Body> = ApiError & { readonly body?: Body }
