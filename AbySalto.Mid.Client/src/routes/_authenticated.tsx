import { createFileRoute, Navigate, Outlet, useLocation } from '@tanstack/react-router'
import { requireUser } from '../auth/guards'
import { useSession } from '../auth/useSession'

/**
 * Layout route without a URL segment. Every page under routes/_authenticated/ (favourites, basket) requires a
 * logged-in user: before such a page loads, the session is checked here (see requireUser); logged-out users
 * are sent to /login and brought back afterwards.
 */
export const Route = createFileRoute('/_authenticated')({
  beforeLoad: ({ context, location }) => requireUser(context.queryClient, location.href),
  component: AuthenticatedLayout,
})

function AuthenticatedLayout() {
  const session = useSession()
  const location = useLocation()

  // The session can also end while the page is open: logout, token expiry, or a 401 from the API.
  if (!session) return <Navigate to="/login" search={{ redirect: location.href }} />

  return <Outlet />
}
