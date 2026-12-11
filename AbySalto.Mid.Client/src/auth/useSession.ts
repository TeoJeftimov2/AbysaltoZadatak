import { useSyncExternalStore } from 'react'
import { getSession, subscribe, type Session } from './tokenStore'

/** The logged-in user's session, or null. Re-renders on login, logout and when the API rejects the token. */
export function useSession(): Session | null {
  return useSyncExternalStore(subscribe, getSession)
}
