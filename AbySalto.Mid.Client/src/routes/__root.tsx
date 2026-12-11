import { ReactQueryDevtools } from '@tanstack/react-query-devtools'
import { useQueryClient, type QueryClient } from '@tanstack/react-query'
import { createRootRouteWithContext, Link, Outlet, useNavigate } from '@tanstack/react-router'
import { TanStackRouterDevtools } from '@tanstack/react-router-devtools'
import { useEffect } from 'react'
import { getGetBasketQueryKey } from '../api/generated/basket/basket'
import { getGetFavoritesQueryKey } from '../api/generated/favorites/favorites'
import { getGetCurrentUserQueryKey, useGetCurrentUser } from '../api/generated/users/users'
import { setSession, subscribe } from '../auth/tokenStore'
import { useSession } from '../auth/useSession'
import { useBasket } from '../hooks/useBasket'

export interface RouterContext {
  queryClient: QueryClient
}

export const Route = createRootRouteWithContext<RouterContext>()({
  component: RootLayout,
  notFoundComponent: NotFound,
})

// Queries whose data belongs to the logged-in user; dropped whenever the session changes.
const userQueryKeys = [getGetBasketQueryKey(), getGetFavoritesQueryKey(), getGetCurrentUserQueryKey()]

function RootLayout() {
  const session = useSession()
  const queryClient = useQueryClient()
  const navigate = useNavigate()
  const { data: basket } = useBasket()

  // Confirms a stored session with the API on every page, not only protected ones: if the token is no longer
  // accepted, the 401 ends the session (apiFetch) and the header switches to "Log in".
  const { data: currentUser } = useGetCurrentUser({ query: { enabled: session !== null, staleTime: Infinity } })

  useEffect(
    () =>
      subscribe(() => {
        for (const queryKey of userQueryKeys) queryClient.removeQueries({ queryKey })
      }),
    [queryClient],
  )

  const logout = () => {
    setSession(null)
    void navigate({ to: '/products' })
  }

  return (
    <>
      <header className="site-header">
        <div className="container header-inner">
          <Link to="/products" className="brand">
            AbySalto Shop
          </Link>
          <nav className="main-nav">
            <Link to="/products" activeProps={{ className: 'active' }}>
              Products
            </Link>
            {session && (
              <>
                <Link to="/favorites" activeProps={{ className: 'active' }}>
                  Favourites
                </Link>
                <Link to="/basket" activeProps={{ className: 'active' }}>
                  Basket
                  {basket && basket.totalQuantity > 0 && <span className="badge">{basket.totalQuantity}</span>}
                </Link>
              </>
            )}
          </nav>
          <div className="user-nav">
            {session ? (
              <>
                <span className="muted">Hi, {(currentUser ?? session.user).firstName}</span>
                <button type="button" className="button secondary" onClick={logout}>
                  Log out
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="button secondary">
                  Log in
                </Link>
                <Link to="/register" className="button primary">
                  Register
                </Link>
              </>
            )}
          </div>
        </div>
      </header>
      <main className="container page">
        <Outlet />
      </main>
      {import.meta.env.DEV && (
        <>
          <ReactQueryDevtools buttonPosition="bottom-left" />
          <TanStackRouterDevtools position="bottom-right" />
        </>
      )}
    </>
  )
}

function NotFound() {
  return (
    <div className="empty">
      <h1>Page not found</h1>
      <Link to="/products" className="button primary">
        Browse products
      </Link>
    </div>
  )
}
