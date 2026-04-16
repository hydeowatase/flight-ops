import { useEffect, useRef } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useFlight, useCreateFlight, useUpdateFlight, useCalculatePreview } from '../hooks/useFlights'
import { AirportSelect } from '../components/AirportSelect'
import { AircraftSelect } from '../components/AircraftSelect'
import { CalculatedFieldsPanel } from '../components/CalculatedFieldsPanel'

const schema = z.object({
  departureAirportId: z.string().min(1, 'Required'),
  destinationAirportId: z.string().min(1, 'Required'),
  aircraftId: z.string().min(1, 'Required'),
  scheduledDate: z.string().min(1, 'Required'),
}).refine((d) => d.departureAirportId !== d.destinationAirportId, {
  message: 'Departure and destination airports must differ.',
  path: ['destinationAirportId'],
})

type FormValues = z.infer<typeof schema>

export function FlightFormPage() {
  const { id } = useParams<{ id: string }>()
  const isEdit = !!id
  const navigate = useNavigate()

  const { data: existing, isLoading: loadingFlight } = useFlight(id)
  const createMutation = useCreateFlight()
  const updateMutation = useUpdateFlight()
  const calcMutation = useCalculatePreview()
  const debounceRef = useRef<ReturnType<typeof setTimeout> | undefined>(undefined)

  const {
    register,
    handleSubmit,
    setValue,
    watch,
    formState: { errors },
    reset,
  } = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: { departureAirportId: '', destinationAirportId: '', aircraftId: '', scheduledDate: '' },
  })

  useEffect(() => {
    if (existing && isEdit) {
      reset({
        departureAirportId: existing.departureAirportId,
        destinationAirportId: existing.destinationAirportId,
        aircraftId: existing.aircraftId,
        scheduledDate: existing.scheduledDate,
      })
    }
  }, [existing, isEdit, reset])

  const dep = watch('departureAirportId')
  const dest = watch('destinationAirportId')
  const ac = watch('aircraftId')

  useEffect(() => {
    if (debounceRef.current) clearTimeout(debounceRef.current)
    if (dep && dest && ac && dep !== dest) {
      debounceRef.current = setTimeout(() => {
        calcMutation.mutate({ departureAirportId: dep, destinationAirportId: dest, aircraftId: ac })
      }, 300)
    }
    return () => { if (debounceRef.current) clearTimeout(debounceRef.current) }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [dep, dest, ac])

  const onSubmit = (data: FormValues) => {
    if (isEdit) {
      updateMutation.mutate({ id: id!, data }, { onSuccess: () => navigate('/flights') })
    } else {
      createMutation.mutate(data, { onSuccess: () => navigate('/flights') })
    }
  }

  const serverError = createMutation.error ?? updateMutation.error
  const isPending = createMutation.isPending || updateMutation.isPending

  if (isEdit && loadingFlight) {
    return <p className="text-slate-400">Loading flight...</p>
  }

  return (
    <div className="max-w-2xl">
      <h2 className="text-2xl font-semibold mb-6">{isEdit ? 'Edit Flight' : 'Create Flight'}</h2>

      {serverError && (
        <div className="mb-4 p-3 rounded-md bg-rose-900/30 border border-rose-800 text-sm text-rose-300">
          {serverError instanceof Error ? serverError.message : 'An error occurred'}
        </div>
      )}

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
        <input type="hidden" {...register('departureAirportId')} />
        <input type="hidden" {...register('destinationAirportId')} />
        <input type="hidden" {...register('aircraftId')} />

        <AirportSelect
          id="departure"
          label="Departure"
          value={dep}
          onChange={(v) => setValue('departureAirportId', v, { shouldValidate: true })}
          excludeId={dest}
        />
        {errors.departureAirportId && (
          <p className="text-sm text-rose-400">{errors.departureAirportId.message}</p>
        )}

        <AirportSelect
          id="destination"
          label="Destination"
          value={dest}
          onChange={(v) => setValue('destinationAirportId', v, { shouldValidate: true })}
          excludeId={dep}
        />
        {errors.destinationAirportId && (
          <p className="text-sm text-rose-400">{errors.destinationAirportId.message}</p>
        )}

        <AircraftSelect
          id="aircraft"
          label="Aircraft"
          value={ac}
          onChange={(v) => setValue('aircraftId', v, { shouldValidate: true })}
          error={errors.aircraftId?.message}
        />

        <div className="flex flex-col gap-1">
          <label htmlFor="scheduledDate" className="text-sm font-medium text-slate-300">
            Scheduled Date
          </label>
          <input
            id="scheduledDate"
            type="date"
            min={new Date().toISOString().split('T')[0]}
            {...register('scheduledDate')}
            className="rounded-md border border-slate-700 bg-slate-800 px-3 py-2 text-sm text-slate-100 focus:border-indigo-500 focus:outline-none focus:ring-1 focus:ring-indigo-500"
          />
          {errors.scheduledDate && (
            <p className="text-sm text-rose-400">{errors.scheduledDate.message}</p>
          )}
        </div>

        <CalculatedFieldsPanel
          distanceKm={calcMutation.data?.distanceKm}
          flightTimeHours={calcMutation.data?.flightTimeHours}
          totalFuelKg={calcMutation.data?.totalFuelKg}
          isLoading={calcMutation.isPending}
        />

        <div className="flex gap-3 pt-2">
          <button
            type="submit"
            disabled={isPending}
            className="px-4 py-2 text-sm font-medium rounded-md bg-indigo-600 text-white hover:bg-indigo-500 disabled:opacity-50 transition-colors"
          >
            {isPending ? 'Saving...' : isEdit ? 'Update Flight' : 'Create Flight'}
          </button>
          <button
            type="button"
            onClick={() => navigate('/flights')}
            className="px-4 py-2 text-sm font-medium rounded-md border border-slate-600 text-slate-300 hover:bg-slate-700 transition-colors"
          >
            Cancel
          </button>
        </div>
      </form>
    </div>
  )
}
