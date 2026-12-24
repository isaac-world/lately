export type Profile = {
  displayName: string
  handle: string
  bio: string | null
  createdAt: string
  updatedAt: string
}

export type UpdateProfileInput = {
  displayName: string
  handle: string
  bio: string
}

export type ProfileFieldErrors = {
  displayName?: string
  handle?: string
  bio?: string
}

export type ReadProfileResult =
  | { kind: 'loaded'; profile: Profile }
  | { kind: 'signedOut' }
  | { kind: 'missing' }

export type UpdateProfileResult =
  | { kind: 'saved'; profile: Profile }
  | { kind: 'invalid'; errors: ProfileFieldErrors; message: string }
  | { kind: 'handleTaken'; message: string }
  | { kind: 'signedOut'; message: string }
  | { kind: 'failed'; message: string }

export const handleTakenMessage =
  'That handle is already taken. Choose another handle.'

const genericFailure =
  'Could not save your profile. Check your connection and try again.'

type ValidationProblem = {
  title?: string
  errors?: Record<string, string[]>
}

type ErrorResponse = {
  error?: string
}

function firstError(errors: Record<string, string[]> | undefined, key: string) {
  const match = errors?.[key] ?? errors?.[key[0]!.toUpperCase() + key.slice(1)]
  return match?.[0]
}

export async function readProfile(): Promise<ReadProfileResult> {
  const response = await fetch('/api/v1/profile', {
    credentials: 'include',
  })

  if (response.status === 401) {
    return { kind: 'signedOut' }
  }

  if (response.status === 404) {
    return { kind: 'missing' }
  }

  if (!response.ok) {
    throw new Error('Could not load your profile.')
  }

  return { kind: 'loaded', profile: (await response.json()) as Profile }
}

export async function updateProfile(
  input: UpdateProfileInput,
): Promise<UpdateProfileResult> {
  let response: Response

  try {
    response = await fetch('/api/v1/profile', {
      method: 'PUT',
      credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(input),
    })
  } catch {
    return { kind: 'failed', message: genericFailure }
  }

  if (response.ok) {
    const profile = (await response.json()) as Profile
    return { kind: 'saved', profile }
  }

  if (response.status === 401) {
    const body = (await response.json()) as ErrorResponse
    return {
      kind: 'signedOut',
      message: body.error ?? 'Not signed in.',
    }
  }

  if (response.status === 409) {
    const body = (await response.json()) as ErrorResponse
    return {
      kind: 'handleTaken',
      message: body.error ?? handleTakenMessage,
    }
  }

  if (response.status === 400) {
    const body = (await response.json()) as ValidationProblem
    return {
      kind: 'invalid',
      message: body.title ?? 'Check the form and try again.',
      errors: {
        displayName: firstError(body.errors, 'displayName'),
        handle: firstError(body.errors, 'handle'),
        bio: firstError(body.errors, 'bio'),
      },
    }
  }

  return { kind: 'failed', message: genericFailure }
}
