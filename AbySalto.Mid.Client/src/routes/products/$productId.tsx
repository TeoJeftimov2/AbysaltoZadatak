import { createFileRoute, Link } from '@tanstack/react-router'
import { useState } from 'react'
import { ApiError } from '../../api/http'
import { useGetProduct } from '../../api/generated/products/products'
import { useSession } from '../../auth/useSession'
import { AddToBasketButton } from '../../components/AddToBasketButton'
import { FavoriteButton } from '../../components/FavoriteButton'
import { ErrorBox, Loading } from '../../components/Status'
import { useFavoriteIds } from '../../hooks/useFavorites'
import { formatPrice, formatRating } from '../../lib/format'

// Matches Basket.MaxQuantityPerItem on the API.
const maxQuantity = 100

export const Route = createFileRoute('/products/$productId')({
  params: {
    parse: ({ productId }) => ({ productId: Number(productId) }),
    stringify: ({ productId }) => ({ productId: String(productId) }),
  },
  component: ProductPage,
})

function ProductPage() {
  const { productId } = Route.useParams()
  const session = useSession()
  const favoriteIds = useFavoriteIds()
  const product = useGetProduct(productId)
  const [selectedImage, setSelectedImage] = useState(0)
  const [quantity, setQuantity] = useState(1)

  if (product.isPending) return <Loading label="Loading product…" />

  if (product.isError) {
    if (product.error instanceof ApiError && product.error.status === 404) {
      return (
        <div className="empty">
          <h1>Product not found</h1>
          <Link to="/products" className="button primary">
            Browse products
          </Link>
        </div>
      )
    }
    return <ErrorBox error={product.error} onRetry={() => void product.refetch()} />
  }

  const p = product.data
  const images = p.images.length > 0 ? p.images : [p.thumbnail]

  return (
    <>
      <Link to="/products" className="back-link">
        ← All products
      </Link>
      <div className="product-detail">
        <div className="gallery">
          <img className="gallery-main" src={images[selectedImage] ?? p.thumbnail} alt={p.title} />
          {images.length > 1 && (
            <div className="gallery-thumbs">
              {images.map((src, i) => (
                <button
                  key={src}
                  type="button"
                  className={i === selectedImage ? 'selected' : undefined}
                  onClick={() => setSelectedImage(i)}
                  aria-label={`Image ${i + 1}`}
                >
                  <img src={src} alt="" loading="lazy" />
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="product-info">
          <div className="product-card-heading">
            <h1>{p.title}</h1>
            {session && <FavoriteButton productId={p.id} isFavorite={favoriteIds.has(p.id)} />}
          </div>
          <p className="muted">{[p.brand, p.category].filter(Boolean).join(' · ')}</p>
          <p>
            <span className="price large">{formatPrice(p.price)}</span>
            {p.discountPercentage > 0 && <span className="discount">−{p.discountPercentage.toFixed(0)}%</span>}
          </p>
          <p className="muted">
            {formatRating(p.rating)} · {p.stock > 0 ? `${p.stock} in stock` : 'Out of stock'}
          </p>
          <p>{p.description}</p>

          {session ? (
            <div className="buy-row">
              <label>
                Quantity
                <input
                  type="number"
                  min={1}
                  max={maxQuantity}
                  value={quantity}
                  onChange={(e) => setQuantity(Math.min(maxQuantity, Math.max(1, Number(e.target.value) || 1)))}
                />
              </label>
              <AddToBasketButton productId={p.id} quantity={quantity} />
            </div>
          ) : (
            <Link to="/login" search={{ redirect: `/products/${p.id}` }} className="button primary">
              Log in to buy
            </Link>
          )}
        </div>
      </div>
    </>
  )
}
