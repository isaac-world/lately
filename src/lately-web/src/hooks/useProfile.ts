import { useQuery } from '@tanstack/react-query'
import { readProfile } from '../api/profile.ts'

export const profileQueryKey = ['profile'] as const

export function useProfile() {
  return useQuery({
    queryKey: profileQueryKey,
    queryFn: readProfile,
  })
}
