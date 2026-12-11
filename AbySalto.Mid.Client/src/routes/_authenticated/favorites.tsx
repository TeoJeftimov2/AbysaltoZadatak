import { createFileRoute, Link } from '@tanstack/react-router'
import { FavoriteButton } from '../../components/FavoriteButton'
import { ProductCard } from '../../components/ProductCard'
import { ErrorBox, Loading } from '../../components/Status'
import { useFavorites } from '../../hooks/useFavorites'

// Requires login: guarded by the _authenticated layout route (routes/_authenticated.tsx).
export const Route = createFileRoute('/_authenticated/favorites')({
  component: FavoritesPage,
})

function FavoritesPage() {
  const favorites = useFavorites()

  if (favorites.isPending) return <Loading label="Loading favourites…" />
  if (favorites.isError) return <ErrorBox error={favorites.error} onRetry={() => void favorites.refetch()} />

  if (favorites.data.length === 0) {
    return (
      <div className="empty">
        <h1>Favourites</h1>
        <p className="muted">You haven't added any favourites yet. Tap ♡ on a product to save it here.</p>
        <Link to="/products" className="button primary">
          Browse products
        </Link>
      </div>
    )
  }

  return (
    <>
      <h1>Favourites</h1>
      <div className="product-grid">
        {favorites.data.map((favorite) =>
          favorite.product ? (
            <ProductCard key={favorite.productId} product={favorite.product} isFavorite />
          ) : (
            // The product was removed from the catalog after it was favourited.
            <article key={favorite.productId} className="card product-card unavailable">
              <div className="product-card-body">
                <div className="product-card-heading">
                  <span className="product-title">Product #{favorite.productId}</span>
                  <FavoriteButton productId={favorite.productId} isFavorite />
                </div>
                <p className="muted small">This product is no longer available.</p>
              </div>
            </article>
          ),
        )}
      </div>
    </>
  )
}
