interface PaginationProps {
  page: number
  totalPages: number
  onChange: (page: number) => void
}

/** Previous/next plus a window of page numbers around the current page. */
export function Pagination({ page, totalPages, onChange }: PaginationProps) {
  if (totalPages <= 1) return null

  const first = Math.max(1, Math.min(page - 2, totalPages - 4))
  const pages = Array.from({ length: Math.min(5, totalPages) }, (_, i) => first + i)

  return (
    <nav className="pagination" aria-label="Pagination">
      <button type="button" className="button secondary" onClick={() => onChange(page - 1)} disabled={page <= 1}>
        ← Previous
      </button>
      {pages.map((p) => (
        <button
          key={p}
          type="button"
          className={`button ${p === page ? 'primary' : 'secondary'}`}
          onClick={() => onChange(p)}
          aria-current={p === page ? 'page' : undefined}
        >
          {p}
        </button>
      ))}
      <button
        type="button"
        className="button secondary"
        onClick={() => onChange(page + 1)}
        disabled={page >= totalPages}
      >
        Next →
      </button>
    </nav>
  )
}
