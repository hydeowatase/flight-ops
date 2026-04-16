import { useQuery } from '@tanstack/react-query'
import { getAirports } from '../api/airports'

export function useAirports() {
  return useQuery({
    queryKey: ['airports'],
    queryFn: getAirports,
  })
}
