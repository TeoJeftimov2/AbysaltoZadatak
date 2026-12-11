import { useEffect, useState } from 'react'
import { useBasketMutations } from '../hooks/useBasket'
import { errorMessage } from '../lib/errors'

interface AddToBasketButtonProps {
  productId: number
  quantity?: number
}

export function AddToBasketButton({ productId, quantity = 1 }: AddToBasketButtonProps) {
  const { add } = useBasketMutations()
  const [justAdded, setJustAdded] = useState(false)

  useEffect(() => {
    if (!justAdded) return
    const timer = setTimeout(() => setJustAdded(false), 1500)
    return () => clearTimeout(timer)
  }, [justAdded])

  const onClick = () =>
    add.mutate({ data: { productId, quantity } }, { onSuccess: () => setJustAdded(true) })

  return (
    <div className="add-to-basket">
      <button type="button" className="button primary" onClick={onClick} disabled={add.isPending}>
        {add.isPending ? 'Adding…' : justAdded ? 'Added ✓' : 'Add to basket'}
      </button>
      {add.isError && <p className="error small">{errorMessage(add.error)}</p>}
    </div>
  )
}
