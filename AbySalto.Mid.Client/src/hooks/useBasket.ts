import { useQueryClient } from '@tanstack/react-query'
import {
  getGetBasketQueryKey,
  useAddBasketItem,
  useGetBasket,
  useRemoveBasketItem,
} from '../api/generated/basket/basket'
import type { BasketDto } from '../api/generated/model'
import { useSession } from '../auth/useSession'

/** The current user's basket; not fetched while logged out. */
export function useBasket() {
  const session = useSession()
  return useGetBasket({ query: { enabled: session !== null } })
}

/**
 * Add/remove mutations. Both endpoints return the updated basket, which is written straight into the query
 * cache, so the basket page and the header count update without another request.
 */
export function useBasketMutations() {
  const queryClient = useQueryClient()
  const onSuccess = (basket: BasketDto) => queryClient.setQueryData(getGetBasketQueryKey(), basket)

  return {
    add: useAddBasketItem({ mutation: { onSuccess } }),
    remove: useRemoveBasketItem({ mutation: { onSuccess } }),
  }
}
