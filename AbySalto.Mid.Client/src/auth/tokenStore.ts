import type { AuthResponse } from '../api/generated/model'

// The session lives in localStorage so it survives a page reload. The API is stateless (JWT in the
// Authorization header), so there is no cookie and nothing to tell the server on logout.
const storageKey = 'abysalto.session'

export type Session = Pick<AuthResponse, 'accessToken' | 'expiresAt' | 'user'>

type Listener = (session: Session | null) => void
const listeners = new Set<Listener>()

function read(): Session | null {
  try {
    const raw = localStorage.getItem(storageKey)
    if (!raw) return null
    const session = JSON.parse(raw) as Session
    // Drop a session whose token has already expired instead of waiting for the first 401.
    return new Date(session.expiresAt).getTime() > Date.now() ? session : null
  } catch {
    return null
  }
}

let current: Session | null = read()

// Ends the session the moment the token expires, so the UI doesn't keep showing a logged-in user whose next
// request would fail with 401.
let expiryTimer: ReturnType<typeof setTimeout> | undefined
const maxTimeout = 2 ** 31 - 1 // setTimeout's limit (~24.8 days)

function scheduleExpiry(session: Session | null): void {
  clearTimeout(expiryTimer)
  if (!session) return
  const remaining = new Date(session.expiresAt).getTime() - Date.now()
  expiryTimer = setTimeout(() => setSession(null), Math.min(Math.max(remaining, 0), maxTimeout))
}

scheduleExpiry(current)

export function getSession(): Session | null {
  return current
}

export function getToken(): string | null {
  return current?.accessToken ?? null
}

export function setSession(session: Session | null): void {
  current = session
  if (session) localStorage.setItem(storageKey, JSON.stringify(session))
  else localStorage.removeItem(storageKey)
  scheduleExpiry(session)
  listeners.forEach((listener) => listener(session))
}

export function subscribe(listener: Listener): () => void {
  listeners.add(listener)
  return () => {
    listeners.delete(listener)
  }
}

/** Called by the fetch wrapper when the API rejects our token. */
export function notifyUnauthorized(): void {
  setSession(null)
}
