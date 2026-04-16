import { useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import { apiFetch } from '../api/client'
import { useAirports } from '../hooks/useAirports'
import { useAircraft } from '../hooks/useAircraft'
import type { Flight } from '../types/flight'

interface ReportSummary {
  totalFlights: number
  totalDistanceKm: number
  totalFuelKg: number
  flights: Flight[]
  generatedAt: string
}

function getReport() {
  return apiFetch<ReportSummary>('/reports/flights')
}

export function ReportPage() {
  useEffect(() => { document.title = 'Report — FlightOps' }, [])

  const { data, isLoading, isError } = useQuery({ queryKey: ['report'], queryFn: getReport })
  const { data: airports } = useAirports()
  const { data: aircraft } = useAircraft()

  const airportMap = new Map((airports ?? []).map((a) => [a.id, a]))
  const aircraftMap = new Map((aircraft ?? []).map((a) => [a.id, a]))

  if (isLoading) {
    return (
      <div>
        <h2 className="text-2xl font-semibold mb-6">Report</h2>
        <div className="space-y-3">
          {[1, 2, 3].map((i) => (
            <div key={i} className="h-10 bg-slate-800 rounded animate-pulse" />
          ))}
        </div>
      </div>
    )
  }

  if (isError) {
    return (
      <div>
        <h2 className="text-2xl font-semibold mb-6">Report</h2>
        <p className="text-rose-400">Failed to load report.</p>
      </div>
    )
  }

  if (!data || data.totalFlights === 0) {
    return (
      <div>
        <h2 className="text-2xl font-semibold mb-6">Report</h2>
        <p className="text-slate-400">No flights yet — create flights to see the report.</p>
      </div>
    )
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h2 className="text-2xl font-semibold">Report</h2>
        <p className="text-xs text-slate-500">Generated at {new Date(data.generatedAt).toLocaleString()}</p>
      </div>

      <div className="grid grid-cols-3 gap-4 mb-6">
        <div className="p-4 rounded-lg bg-slate-800 border border-slate-700">
          <p className="text-xs font-medium text-slate-400 uppercase tracking-wide">Total Flights</p>
          <p className="mt-1 text-2xl font-semibold text-indigo-400">{data.totalFlights}</p>
        </div>
        <div className="p-4 rounded-lg bg-slate-800 border border-slate-700">
          <p className="text-xs font-medium text-slate-400 uppercase tracking-wide">Total Distance</p>
          <p className="mt-1 text-2xl font-semibold text-indigo-400">{Math.round(data.totalDistanceKm).toLocaleString()} km</p>
        </div>
        <div className="p-4 rounded-lg bg-slate-800 border border-slate-700">
          <p className="text-xs font-medium text-slate-400 uppercase tracking-wide">Total Fuel</p>
          <p className="mt-1 text-2xl font-semibold text-indigo-400">{Math.round(data.totalFuelKg).toLocaleString()} kg</p>
        </div>
      </div>

      <div className="overflow-x-auto rounded-lg border border-slate-700">
        <table className="w-full text-sm">
          <thead className="bg-slate-800">
            <tr>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Departure</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Destination</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Aircraft</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Date</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Distance (km)</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Time (h)</th>
              <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Fuel (kg)</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-700">
            {data.flights.map((f) => {
              const dep = airportMap.get(f.departureAirportId)
              const dest = airportMap.get(f.destinationAirportId)
              const ac = aircraftMap.get(f.aircraftId)
              return (
                <tr key={f.id} className="hover:bg-slate-800/50 transition-colors">
                  <td className="px-4 py-3 text-slate-200">{dep ? `${dep.icao} — ${dep.name}` : '—'}</td>
                  <td className="px-4 py-3 text-slate-200">{dest ? `${dest.icao} — ${dest.name}` : '—'}</td>
                  <td className="px-4 py-3 text-slate-200">{ac ? `${ac.registration} (${ac.model})` : '—'}</td>
                  <td className="px-4 py-3 text-slate-200">{f.scheduledDate}</td>
                  <td className="px-4 py-3 text-slate-200">{Math.round(f.distanceKm).toLocaleString()}</td>
                  <td className="px-4 py-3 text-slate-200">{f.flightTimeHours.toFixed(2)}</td>
                  <td className="px-4 py-3 text-slate-200">{Math.round(f.totalFuelKg).toLocaleString()}</td>
                </tr>
              )
            })}
          </tbody>
          <tfoot className="bg-slate-800 border-t border-slate-600">
            <tr className="font-semibold">
              <td className="px-4 py-3 text-indigo-400" colSpan={4}>Totals</td>
              <td className="px-4 py-3 text-indigo-400">{Math.round(data.totalDistanceKm).toLocaleString()}</td>
              <td className="px-4 py-3 text-indigo-400">—</td>
              <td className="px-4 py-3 text-indigo-400">{Math.round(data.totalFuelKg).toLocaleString()}</td>
            </tr>
          </tfoot>
        </table>
      </div>
    </div>
  )
}
