import { useQuery } from '@tanstack/react-query'
import { readSession } from '../api/session.ts'

export const sessionQueryKey = ['session'] as const

export function useSession() {
  return useQuery({
    queryKey: sessionQueryKey,
    queryFn: readSession,
  })
}
