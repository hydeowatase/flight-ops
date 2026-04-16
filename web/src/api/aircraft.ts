import type { Aircraft } from '../types/aircraft'
import { apiFetch } from './client'

export const getAircraft = () => apiFetch<Aircraft[]>('/aircraft')
