interface SortableHeaderProps {
  label: string
  field: string
  currentSort: string | undefined
  currentDir: string | undefined
  onSort: (field: string, dir: string) => void
}

export function SortableHeader({ label, field, currentSort, currentDir, onSort }: SortableHeaderProps) {
  const isActive = currentSort === field
  const nextDir = isActive && currentDir === 'asc' ? 'desc' : 'asc'

  return (
    <th
      className="px-4 py-3 text-left text-sm font-medium text-slate-300 cursor-pointer select-none hover:text-white transition-colors"
      onClick={() => onSort(field, nextDir)}
    >
      {label}
      {isActive && (
        <span className="ml-1">{currentDir === 'asc' ? '\u2191' : '\u2193'}</span>
      )}
    </th>
  )
}
