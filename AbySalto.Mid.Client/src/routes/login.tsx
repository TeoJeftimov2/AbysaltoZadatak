import { createFileRoute, Link, useRouter } from '@tanstack/react-router'
import { useState, type FormEvent } from 'react'
import { useLogin } from '../api/generated/auth/auth'
import { redirectIfLoggedIn } from '../auth/guards'
import { setSession } from '../auth/tokenStore'
import { errorMessage } from '../lib/errors'

interface LoginSearch {
  /** Where to go after logging in; set when a protected page sent the user here. */
  redirect?: string
}

export const Route = createFileRoute('/login')({
  validateSearch: (search: Record<string, unknown>): LoginSearch => ({
    // Only same-site paths, so the link can't be used to send users elsewhere after login.
    redirect:
      typeof search.redirect === 'string' && search.redirect.startsWith('/') && !search.redirect.startsWith('//')
        ? search.redirect
        : undefined,
  }),
  beforeLoad: ({ search }) => redirectIfLoggedIn(search.redirect),
  component: LoginPage,
})

function LoginPage() {
  const { redirect } = Route.useSearch()
  const router = useRouter()
  const [usernameOrEmail, setUsernameOrEmail] = useState('')
  const [password, setPassword] = useState('')

  const login = useLogin({
    mutation: {
      onSuccess: (response) => {
        setSession(response)
        router.history.push(redirect ?? '/products')
      },
    },
  })

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    login.mutate({ data: { usernameOrEmail, password } })
  }

  return (
    <div className="auth-page card">
      <h1>Log in</h1>
      <form onSubmit={onSubmit} className="form">
        <label>
          Username or email
          <input
            value={usernameOrEmail}
            onChange={(e) => setUsernameOrEmail(e.target.value)}
            autoComplete="username"
            required
            autoFocus
          />
        </label>
        <label>
          Password
          <input
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
        </label>
        {login.isError && <p className="error">{errorMessage(login.error)}</p>}
        <button type="submit" className="button primary" disabled={login.isPending}>
          {login.isPending ? 'Logging in…' : 'Log in'}
        </button>
      </form>
      <p className="muted">
        No account yet? <Link to="/register">Register</Link>
      </p>
    </div>
  )
}
