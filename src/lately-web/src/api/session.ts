export type Session = {
  userId: string
  displayName: string
  handle: string
}

export type SignInInput = {
  email: string
  password: string
}

export type SignInFieldErrors = {
  email?: string
  password?: string
}

export type SignInResult =
  | { kind: 'signedIn'; session: Session }
  | { kind: 'invalid'; errors: SignInFieldErrors; message: string }
  | { kind: 'invalidCredentials'; message: string }
  | { kind: 'failed'; message: string }

export const invalidCredentialsMessage = 'Email or password is incorrect.'

const genericFailure = 'Could not sign in. Check your connection and try again.'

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

export async function readSession(): Promise<Session | null> {
  const response = await fetch('/api/v1/session', {
    credentials: 'include',
  })

  if (response.status === 401) {
    return null
  }

  if (!response.ok) {
    throw new Error('Could not read the current session.')
  }

  return (await response.json()) as Session
}

export async function signIn(input: SignInInput): Promise<SignInResult> {
  let response: Response

  try {
    response = await fetch('/api/v1/session', {
      method: 'POST',
      credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(input),
    })
  } catch {
    return { kind: 'failed', message: genericFailure }
  }

  if (response.ok) {
    const session = (await response.json()) as Session
    return { kind: 'signedIn', session }
  }

  if (response.status === 401) {
    const body = (await response.json()) as ErrorResponse
    return {
      kind: 'invalidCredentials',
      message: body.error ?? invalidCredentialsMessage,
    }
  }

  if (response.status === 400) {
    const body = (await response.json()) as ValidationProblem
    return {
      kind: 'invalid',
      message: body.title ?? 'Check the form and try again.',
      errors: {
        email: firstError(body.errors, 'email'),
        password: firstError(body.errors, 'password'),
      },
    }
  }

  return { kind: 'failed', message: genericFailure }
}

export async function signOut(): Promise<void> {
  const response = await fetch('/api/v1/session', {
    method: 'DELETE',
    credentials: 'include',
  })

  if (!response.ok && response.status !== 401) {
    throw new Error('Could not sign out. Try again.')
  }
}
