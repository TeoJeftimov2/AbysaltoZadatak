import { keepPreviousData } from '@tanstack/react-query'
import { createFileRoute } from '@tanstack/react-router'
import { useGetProducts } from '../../api/generated/products/products'
import type { SortOrder } from '../../api/generated/model'
import { Pagination } from '../../components/Pagination'
import { ProductCard } from '../../components/ProductCard'
import { ErrorBox, Loading } from '../../components/Status'
import { useFavoriteIds } from '../../hooks/useFavorites'

const sortFields = ['id', 'title', 'price', 'rating', 'stock', 'brand', 'category'] as const
type SortField = (typeof sortFields)[number]

const pageSizes = [12, 24, 48] as const
const defaultPageSize = 12

// Sort choices offered in the dropdown, as "field:order". Any whitelisted field also works from the URL.
const sortOptions: [value: string, label: string][] = [
  ['', 'Featured'],
  ['price:asc', 'Price: low to high'],
  ['price:desc', 'Price: high to low'],
  ['rating:desc', 'Top rated'],
  ['title:asc', 'Name: A to Z'],
  ['title:desc', 'Name: Z to A'],
  ['brand:asc', 'Brand'],
  ['category:asc', 'Category'],
]

/** Paging and sorting live in the URL, so a page of results can be bookmarked, shared and navigated back to. */
interface ProductsSearch {
  page?: number
  pageSize?: number
  sortBy?: SortField
  order?: SortOrder
}

export const Route = createFileRoute('/products/')({
  validateSearch: (search: Record<string, unknown>): ProductsSearch => {
    const page = Number(search.page)
    const pageSize = Number(search.pageSize)
    return {
      page: Number.isInteger(page) && page > 1 ? page : undefined,
      pageSize: pageSizes.some((s) => s === pageSize) ? pageSize : undefined,
      sortBy: sortFields.find((f) => f === search.sortBy),
      order: search.order === 'asc' || search.order === 'desc' ? search.order : undefined,
    }
  },
  component: ProductsPage,
})

function ProductsPage() {
  const search = Route.useSearch()
  const navigate = Route.useNavigate()
  const favoriteIds = useFavoriteIds()

  const page = search.page ?? 1
  const pageSize = search.pageSize ?? defaultPageSize
  const sortValue = search.sortBy ? `${search.sortBy}:${search.order ?? 'asc'}` : ''

  const products = useGetProducts(
    { page, pageSize, sortBy: search.sortBy, order: search.sortBy ? search.order : undefined },
    // Keep showing the current page while the next one loads, instead of flashing a spinner.
    { query: { placeholderData: keepPreviousData } },
  )

  const update = (patch: ProductsSearch) => {
    void navigate({ search: (previous) => ({ ...previous, ...patch }) })
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const onSortChange = (value: string) => {
    const [sortBy, order] = value.split(':') as [SortField | '', SortOrder | undefined]
    update({ sortBy: sortBy || undefined, order: sortBy ? order : undefined, page: undefined })
  }

  return (
    <>
      <div className="toolbar">
        <h1>Products</h1>
        <div className="toolbar-controls">
          <label>
            Sort by
            <select value={sortValue} onChange={(e) => onSortChange(e.target.value)}>
              {sortOptions.map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
              {sortValue && !sortOptions.some(([value]) => value === sortValue) && (
                <option value={sortValue}>{sortValue.replace(':', ' ')}</option>
              )}
            </select>
          </label>
          <label>
            Per page
            <select
              value={pageSize}
              onChange={(e) => update({ pageSize: Number(e.target.value), page: undefined })}
            >
              {pageSizes.map((size) => (
                <option key={size} value={size}>
                  {size}
                </option>
              ))}
            </select>
          </label>
        </div>
      </div>

      {products.isPending ? (
        <Loading label="Loading products…" />
      ) : products.isError ? (
        <ErrorBox error={products.error} onRetry={() => void products.refetch()} />
      ) : (
        <>
          <p className="muted small">
            {products.data.totalCount} products · page {products.data.page} of {products.data.totalPages}
          </p>
          <div className={`product-grid${products.isPlaceholderData ? ' loading' : ''}`}>
            {products.data.items.map((product) => (
              <ProductCard key={product.id} product={product} isFavorite={favoriteIds.has(product.id)} />
            ))}
          </div>
          <Pagination
            page={products.data.page}
            totalPages={products.data.totalPages}
            onChange={(p) => update({ page: p > 1 ? p : undefined })}
          />
        </>
      )}
    </>
  )
}
