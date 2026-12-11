import { Link } from '@tanstack/react-router'
import type { ProductDto } from '../api/generated/model'
import { useSession } from '../auth/useSession'
import { formatPrice, formatRating } from '../lib/format'
import { AddToBasketButton } from './AddToBasketButton'
import { FavoriteButton } from './FavoriteButton'

interface ProductCardProps {
  product: ProductDto
  isFavorite: boolean
}

export function ProductCard({ product, isFavorite }: ProductCardProps) {
  const session = useSession()

  return (
    <article className="card product-card">
      <Link to="/products/$productId" params={{ productId: product.id }} className="product-card-image">
        <img src={product.thumbnail} alt={product.title} loading="lazy" />
      </Link>
      <div className="product-card-body">
        <div className="product-card-heading">
          <Link to="/products/$productId" params={{ productId: product.id }} className="product-title">
            {product.title}
          </Link>
          {session && <FavoriteButton productId={product.id} isFavorite={isFavorite} />}
        </div>
        <p className="muted small">
          {[product.brand, product.category].filter(Boolean).join(' · ')}
        </p>
        <div className="product-card-meta">
          <span className="price">{formatPrice(product.price)}</span>
          <span className="rating">{formatRating(product.rating)}</span>
        </div>
        {session ? (
          <AddToBasketButton productId={product.id} />
        ) : (
          <Link to="/login" className="button secondary">
            Log in to buy
          </Link>
        )}
      </div>
    </article>
  )
}
