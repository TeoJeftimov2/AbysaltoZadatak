import { createFileRoute, Link } from '@tanstack/react-router'
import type { BasketLineDto } from '../../api/generated/model'
import { ErrorBox, Loading } from '../../components/Status'
import { useBasket, useBasketMutations } from '../../hooks/useBasket'
import { errorMessage } from '../../lib/errors'
import { formatPrice } from '../../lib/format'

// Matches Basket.MaxQuantityPerItem on the API.
const maxQuantity = 100

// Requires login: guarded by the _authenticated layout route (routes/_authenticated.tsx).
export const Route = createFileRoute('/_authenticated/basket')({
  component: BasketPage,
})

function BasketPage() {
  const basket = useBasket()
  const { add, remove } = useBasketMutations()

  if (basket.isPending) return <Loading label="Loading basket…" />
  if (basket.isError) return <ErrorBox error={basket.error} onRetry={() => void basket.refetch()} />

  if (basket.data.items.length === 0) {
    return (
      <div className="empty">
        <h1>Basket</h1>
        <p className="muted">Your basket is empty.</p>
        <Link to="/products" className="button primary">
          Browse products
        </Link>
      </div>
    )
  }

  const mutationError = add.error ?? remove.error
  const isBusy = (productId: number) =>
    (add.isPending && add.variables?.data?.productId === productId) ||
    (remove.isPending && remove.variables?.productId === productId)

  return (
    <>
      <h1>Basket</h1>
      {mutationError && <p className="error">{errorMessage(mutationError)}</p>}
      <div className="card basket">
        {basket.data.items.map((line) => (
          <BasketLine
            key={line.productId}
            line={line}
            busy={isBusy(line.productId)}
            onIncrease={() => add.mutate({ data: { productId: line.productId, quantity: 1 } })}
            onDecrease={() => remove.mutate({ productId: line.productId, params: { quantity: 1 } })}
            onRemove={() => remove.mutate({ productId: line.productId })}
          />
        ))}
        <div className="basket-summary">
          <span className="muted">
            {basket.data.totalQuantity} {basket.data.totalQuantity === 1 ? 'item' : 'items'}
          </span>
          <span>
            Total <strong className="price large">{formatPrice(basket.data.total)}</strong>
          </span>
        </div>
      </div>
    </>
  )
}

interface BasketLineProps {
  line: BasketLineDto
  busy: boolean
  onIncrease: () => void
  onDecrease: () => void
  onRemove: () => void
}

function BasketLine({ line, busy, onIncrease, onDecrease, onRemove }: BasketLineProps) {
  return (
    <div className={`basket-line${line.available ? '' : ' unavailable'}`}>
      {line.thumbnail ? <img src={line.thumbnail} alt="" /> : <div className="thumb-placeholder" />}
      <div className="basket-line-info">
        {line.available ? (
          <Link to="/products/$productId" params={{ productId: line.productId }} className="product-title">
            {line.title}
          </Link>
        ) : (
          <span className="product-title">Product #{line.productId}</span>
        )}
        <span className="muted small">
          {line.unitPrice != null ? `${formatPrice(line.unitPrice)} each` : 'No longer available'}
        </span>
      </div>
      <div className="quantity-control" aria-label="Quantity">
        <button
          type="button"
          className="icon-button"
          onClick={onDecrease}
          disabled={busy}
          aria-label="Decrease quantity"
        >
          −
        </button>
        <span>{line.quantity}</span>
        <button
          type="button"
          className="icon-button"
          onClick={onIncrease}
          disabled={busy || !line.available || line.quantity >= maxQuantity}
          aria-label="Increase quantity"
        >
          +
        </button>
      </div>
      <span className="line-total">{line.lineTotal != null ? formatPrice(line.lineTotal) : '—'}</span>
      <button type="button" className="link-button" onClick={onRemove} disabled={busy}>
        Remove
      </button>
    </div>
  )
}
