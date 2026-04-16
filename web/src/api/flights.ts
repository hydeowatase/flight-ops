import type { Flight, CreateFlightRequest, UpdateFlightRequest, CalculateRequest, CalculateResponse } from '../types/flight'
import type { PagedResult } from '../types/paged'
import { apiFetch } from './client'

interface FlightQueryParams {
  page?: number
  pageSize?: number
  sortBy?: string
  sortDir?: string
}

export const getFlights = (params: FlightQueryParams = {}) => {
  const qs = new URLSearchParams()
  if (params.page) qs.set('page', String(params.page))
  if (params.pageSize) qs.set('pageSize', String(params.pageSize))
  if (params.sortBy) qs.set('sortBy', params.sortBy)
  if (params.sortDir) qs.set('sortDir', params.sortDir)
  const query = qs.toString()
  return apiFetch<PagedResult<Flight>>(`/flights${query ? `?${query}` : ''}`)
}

export const getFlight = (id: string) => apiFetch<Flight>(`/flights/${id}`)

export const createFlight = (data: CreateFlightRequest) =>
  apiFetch<Flight>('/flights', { method: 'POST', body: JSON.stringify(data) })

export const updateFlight = (id: string, data: UpdateFlightRequest) =>
  apiFetch<Flight>(`/flights/${id}`, { method: 'PUT', body: JSON.stringify(data) })

export const deleteFlight = (id: string) =>
  apiFetch<void>(`/flights/${id}`, { method: 'DELETE' })

export const calculatePreview = (data: CalculateRequest) =>
  apiFetch<CalculateResponse>('/flights/calculate', { method: 'POST', body: JSON.stringify(data) })
