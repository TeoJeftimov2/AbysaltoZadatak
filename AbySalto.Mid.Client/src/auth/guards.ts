import type { QueryClient } from '@tanstack/react-query'
import { redirect } from '@tanstack/react-router'
import { getGetCurrentUserQueryOptions } from '../api/generated/users/users'
import { ApiError } from '../api/http'
import { getSession } from './tokenStore'

/**
 * Guard for pages that need a logged-in user. Having a token isn't enough: it is confirmed with the API
 * (GET /api/users/me) once per session, so a token the API no longer accepts (expired, signed with another key,
 * user deleted) sends the user to log in instead of rendering a page whose requests would all fail.
 */
export async function requireUser(queryClient: QueryClient, returnTo: string): Promise<void> {
  const toLogin = redirect({ to: '/login', search: { redirect: returnTo } })

  if (!getSession()) throw toLogin

  try {
    // Cached under the current-user key, which is cleared whenever the session changes.
    await queryClient.ensureQueryData(getGetCurrentUserQueryOptions())
  } catch (error) {
    // A 401 has already ended the session (see apiFetch). Other errors (API down) surface on the page.
    if (error instanceof ApiError && error.status === 401) throw toLogin
    throw error
  }
}

/** Guard for the login and register pages: a logged-in user has nothing to do there. */
export function redirectIfLoggedIn(to: string = '/products'): void {
  if (getSession()) throw redirect({ href: to })
}
