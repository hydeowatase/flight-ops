import { useAirports } from '../hooks/useAirports'

interface AirportSelectProps {
  value: string | undefined
  onChange: (id: string) => void
  excludeId?: string
  label?: string
  id?: string
}

export function AirportSelect({ value, onChange, excludeId, label, id }: AirportSelectProps) {
  const { data, isLoading, isError, error } = useAirports()

  console.log(data)

  if (isLoading) {
    return <p className="text-sm text-slate-400">Loading airports…</p>
  }

  if (isError) {
    return (
      <p className="text-sm text-rose-400">
        Failed to load airports: {error instanceof Error ? error.message : 'unknown error'}
      </p>
    )
  }

  const airports = (data ?? []).filter((a) => a.id !== excludeId)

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
          Select an airport
        </option>
        {airports.map((airport) => (
          <option key={airport.id} value={airport.id}>
            {airport.icao} — {airport.name} ({airport.country})
          </option>
        ))}
      </select>
    </div>
  )
}
