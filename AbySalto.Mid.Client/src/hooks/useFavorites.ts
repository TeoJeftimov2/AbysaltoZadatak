import { useQueryClient } from '@tanstack/react-query'
import { useMemo } from 'react'
import {
  getGetFavoritesQueryKey,
  useAddFavorite,
  useGetFavorites,
  useRemoveFavorite,
} from '../api/generated/favorites/favorites'
import { useSession } from '../auth/useSession'

/** The current user's favourites; not fetched while logged out. */
export function useFavorites() {
  const session = useSession()
  return useGetFavorites({ query: { enabled: session !== null } })
}

/** Ids of the current user's favourite products, for marking them in product lists. */
export function useFavoriteIds(): ReadonlySet<number> {
  const { data } = useFavorites()
  return useMemo(() => new Set(data?.map((f) => f.productId)), [data])
}

/** Add/remove mutations; both refresh the favourites list afterwards. */
export function useFavoriteMutations() {
  const queryClient = useQueryClient()
  const onSuccess = () => queryClient.invalidateQueries({ queryKey: getGetFavoritesQueryKey() })

  return {
    add: useAddFavorite({ mutation: { onSuccess } }),
    remove: useRemoveFavorite({ mutation: { onSuccess } }),
  }
}
