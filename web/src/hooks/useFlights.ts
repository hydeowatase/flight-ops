import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { getFlights, getFlight, createFlight, updateFlight, deleteFlight, calculatePreview } from '../api/flights'
import type { CreateFlightRequest, UpdateFlightRequest, CalculateRequest } from '../types/flight'

interface FlightQueryParams {
  page?: number
  pageSize?: number
  sortBy?: string
  sortDir?: string
}

export function useFlights(params: FlightQueryParams = {}) {
  return useQuery({
    queryKey: ['flights', params],
    queryFn: () => getFlights(params),
  })
}

export function useFlight(id: string | undefined) {
  return useQuery({
    queryKey: ['flights', id],
    queryFn: () => getFlight(id!),
    enabled: !!id,
  })
}

export function useCreateFlight() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (data: CreateFlightRequest) => createFlight(data),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['flights'] }),
  })
}

export function useUpdateFlight() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateFlightRequest }) => updateFlight(id, data),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['flights'] }),
  })
}

export function useDeleteFlight() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => deleteFlight(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['flights'] }),
  })
}

export function useCalculatePreview() {
  return useMutation({
    mutationFn: (data: CalculateRequest) => calculatePreview(data),
  })
}
