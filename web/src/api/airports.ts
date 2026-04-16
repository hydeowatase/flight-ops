import type { Airport } from '../types/airport'
import { apiFetch } from './client'

export const getAirports = () => apiFetch<Airport[]>('/airports')
