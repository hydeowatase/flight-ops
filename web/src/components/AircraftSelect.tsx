import { useAircraft } from '../hooks/useAircraft'

interface AircraftSelectProps {
  value: string | undefined
  onChange: (id: string) => void
  label?: string
  id?: string
  error?: string
}

export function AircraftSelect({ value, onChange, label, id, error }: AircraftSelectProps) {
  const { data, isLoading, isError, error: fetchError } = useAircraft()

  if (isLoading) {
    return <p className="text-sm text-slate-400">Loading aircraft...</p>
  }

  if (isError) {
    return (
      <p className="text-sm text-rose-400">
        Failed to load aircraft: {fetchError instanceof Error ? fetchError.message : 'unknown error'}
      </p>
    )
  }

  return (
    <div className="flex flex-col gap-1">
      {label && (
        <label htmlFor={id} className="text-sm font-medium text-slate-300">
          {label}
        </label>
      )}
      <select
        id={id}
        value={value ?? ''}
        onChange={(e) => onChange(e.target.value)}
        className="rounded-md border border-slate-700 bg-slate-800 px-3 py-2 text-sm text-slate-100 focus:border-indigo-500 focus:outline-none focus:ring-1 focus:ring-indigo-500"
      >
        <option value="" disabled>
          Select an aircraft
        </option>
        {(data ?? []).map((ac) => (
          <option key={ac.id} value={ac.id}>
            {ac.registration} — {ac.model}
          </option>
        ))}
      </select>
      {error && <p className="text-sm text-rose-400">{error}</p>}
    </div>
  )
}
