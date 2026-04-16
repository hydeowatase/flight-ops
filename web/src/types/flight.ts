export interface Flight {
  id: string
  departureAirportId: string
  destinationAirportId: string
  aircraftId: string
  scheduledDate: string
  distanceKm: number
  flightTimeHours: number
  totalFuelKg: number
}

export interface CreateFlightRequest {
  departureAirportId: string
  destinationAirportId: string
  aircraftId: string
  scheduledDate: string
}

export interface UpdateFlightRequest {
  departureAirportId: string
  destinationAirportId: string
  aircraftId: string
  scheduledDate: string
}

export interface CalculateRequest {
  departureAirportId: string
  destinationAirportId: string
  aircraftId: string
}

export interface CalculateResponse {
  distanceKm: number
  flightTimeHours: number
  totalFuelKg: number
}
