interface CalculatedFieldsPanelProps {
  distanceKm?: number
  flightTimeHours?: number
  totalFuelKg?: number
  isLoading: boolean
}

export function CalculatedFieldsPanel({ distanceKm, flightTimeHours, totalFuelKg, isLoading }: CalculatedFieldsPanelProps) {
  const hasValues = distanceKm !== undefined && flightTimeHours !== undefined && totalFuelKg !== undefined

  if (isLoading) {
    return (
      <div className="grid grid-cols-3 gap-4 p-4 rounded-lg bg-slate-800 border border-slate-700 animate-pulse">
        {[1, 2, 3].map((i) => (
          <div key={i} className="h-12 bg-slate-700 rounded" />
        ))}
      </div>
    )
  }

  if (!hasValues) {
    return (
      <div className="p-4 rounded-lg bg-slate-800 border border-slate-700 text-sm text-slate-400 text-center">
        Select departure, destination and aircraft to preview calculated fields
      </div>
    )
  }

  const fields = [
    { label: 'Distance', value: `${Math.round(distanceKm!).toLocaleString()} km` },
    { label: 'Flight Time', value: `${flightTimeHours!.toFixed(2)} h` },
    { label: 'Total Fuel', value: `${Math.round(totalFuelKg!).toLocaleString()} kg` },
  ]

  return (
    <div className="grid grid-cols-3 gap-4">
      {fields.map((f) => (
        <div key={f.label} className="p-4 rounded-lg bg-slate-800 border border-slate-700">
          <p className="text-xs font-medium text-slate-400 uppercase tracking-wide">{f.label}</p>
          <p className="mt-1 text-lg font-semibold text-indigo-400">{f.value}</p>
        </div>
      ))}
    </div>
  )
}
