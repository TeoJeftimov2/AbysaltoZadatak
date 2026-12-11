import { useFavoriteMutations } from '../hooks/useFavorites'
import { errorMessage } from '../lib/errors'

interface FavoriteButtonProps {
  productId: number
  isFavorite: boolean
}

export function FavoriteButton({ productId, isFavorite }: FavoriteButtonProps) {
  const { add, remove } = useFavoriteMutations()
  const pending = add.isPending || remove.isPending
  const error = add.error ?? remove.error

  const toggle = () => {
    if (isFavorite) remove.mutate({ id: productId })
    else add.mutate({ id: productId })
  }

  return (
    <button
      type="button"
      className={`icon-button favorite${isFavorite ? ' active' : ''}`}
      onClick={toggle}
      disabled={pending}
      aria-pressed={isFavorite}
      aria-label={isFavorite ? 'Remove from favourites' : 'Add to favourites'}
      title={error ? errorMessage(error) : isFavorite ? 'Remove from favourites' : 'Add to favourites'}
    >
      {isFavorite ? '♥' : '♡'}
    </button>
  )
}
