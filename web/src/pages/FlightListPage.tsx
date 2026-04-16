import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useFlights, useDeleteFlight } from '../hooks/useFlights'
import { useAirports } from '../hooks/useAirports'
import { useAircraft } from '../hooks/useAircraft'
import { SortableHeader } from '../components/SortableHeader'
import { Pagination } from '../components/Pagination'

export function FlightListPage() {
  const navigate = useNavigate()
  const [page, setPage] = useState(1)
  const [pageSize] = useState(10)
  const [sortBy, setSortBy] = useState<string>('scheduledDate')
  const [sortDir, setSortDir] = useState<string>('desc')

  const { data, isLoading, isError } = useFlights({ page, pageSize, sortBy, sortDir })
  const { data: airports } = useAirports()
  const { data: aircraft } = useAircraft()
  const deleteMutation = useDeleteFlight()

  const airportMap = new Map((airports ?? []).map((a) => [a.id, a]))
  const aircraftMap = new Map((aircraft ?? []).map((a) => [a.id, a]))

  const handleSort = (field: string, dir: string) => {
    setSortBy(field)
    setSortDir(dir)
    setPage(1)
  }

  const handleDelete = (id: string) => {
    if (window.confirm('Delete this flight?')) {
      deleteMutation.mutate(id)
    }
  }

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <h2 className="text-2xl font-semibold">Flights</h2>
        <button
          onClick={() => navigate('/flights/new')}
          className="px-4 py-2 text-sm font-medium rounded-md bg-indigo-600 text-white hover:bg-indigo-500 transition-colors"
        >
          Create Flight
        </button>
      </div>

      {isLoading && <p className="text-slate-400">Loading flights...</p>}
      {isError && <p className="text-rose-400">Failed to load flights.</p>}

      {data && data.items.length === 0 && (
        <p className="text-slate-400">No flights yet — create one.</p>
      )}

      {data && data.items.length > 0 && (
        <>
          <div className="overflow-x-auto rounded-lg border border-slate-700">
            <table className="w-full text-sm">
              <thead className="bg-slate-800">
                <tr>
                  <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Departure</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Destination</th>
                  <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Aircraft</th>
                  <SortableHeader label="Date" field="scheduledDate" currentSort={sortBy} currentDir={sortDir} onSort={handleSort} />
                  <SortableHeader label="Distance (km)" field="distanceKm" currentSort={sortBy} currentDir={sortDir} onSort={handleSort} />
                  <SortableHeader label="Time (h)" field="flightTimeHours" currentSort={sortBy} currentDir={sortDir} onSort={handleSort} />
                  <SortableHeader label="Fuel (kg)" field="totalFuelKg" currentSort={sortBy} currentDir={sortDir} onSort={handleSort} />
                  <th className="px-4 py-3 text-left text-sm font-medium text-slate-300">Actions</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-700">
                {data.items.map((f) => {
                  const dep = airportMap.get(f.departureAirportId)
                  const dest = airportMap.get(f.destinationAirportId)
                  const ac = aircraftMap.get(f.aircraftId)
                  return (
                    <tr key={f.id} className="hover:bg-slate-800/50 transition-colors">
                      <td className="px-4 py-3 text-slate-200">{dep?.icao ?? '—'}</td>
                      <td className="px-4 py-3 text-slate-200">{dest?.icao ?? '—'}</td>
                      <td className="px-4 py-3 text-slate-200">{ac?.registration ?? '—'}</td>
                      <td className="px-4 py-3 text-slate-200">{f.scheduledDate}</td>
                      <td className="px-4 py-3 text-slate-200">{Math.round(f.distanceKm).toLocaleString()}</td>
                      <td className="px-4 py-3 text-slate-200">{f.flightTimeHours.toFixed(2)}</td>
                      <td className="px-4 py-3 text-slate-200">{Math.round(f.totalFuelKg).toLocaleString()}</td>
                      <td className="px-4 py-3">
                        <div className="flex gap-2">
                          <button
                            onClick={() => navigate(`/flights/${f.id}/edit`)}
                            className="px-2 py-1 text-xs rounded border border-slate-600 text-slate-300 hover:bg-slate-700 transition-colors"
                          >
                            Edit
                          </button>
                          <button
                            onClick={() => handleDelete(f.id)}
                            className="px-2 py-1 text-xs rounded border border-rose-800 text-rose-400 hover:bg-rose-900/30 transition-colors"
                          >
                            Delete
                          </button>
                        </div>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
          <Pagination page={data.page} pageSize={data.pageSize} totalCount={data.totalCount} onPageChange={setPage} />
        </>
      )}
    </div>
  )
}
