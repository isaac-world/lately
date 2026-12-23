export type RegisterAccountInput = {
  email: string
  password: string
  displayName: string
  handle: string
}

export type RegisterAccountFieldErrors = {
  email?: string
  password?: string
  displayName?: string
  handle?: string
}

export type RegisterAccountResult =
  | { kind: 'accepted'; message: string }
  | { kind: 'invalid'; errors: RegisterAccountFieldErrors; message: string }
  | { kind: 'handleTaken'; message: string }
  | { kind: 'failed'; message: string }

const genericFailure =
  'Could not create an account. Check the form and try again.'

type ValidationProblem = {
  title?: string
  errors?: Record<string, string[]>
}

type AcceptedResponse = {
  message?: string
}

type ConflictResponse = {
  error?: string
}

function firstError(errors: Record<string, string[]> | undefined, key: string) {
  const match = errors?.[key] ?? errors?.[key[0]!.toUpperCase() + key.slice(1)]
  return match?.[0]
}

export async function registerAccount(
  input: RegisterAccountInput,
): Promise<RegisterAccountResult> {
  let response: Response

  try {
    response = await fetch('/api/v1/accounts', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(input),
    })
  } catch {
    return {
      kind: 'failed',
      message: 'Could not create an account. Check your connection and try again.',
    }
  }

  if (response.status === 202) {
    const body = (await response.json()) as AcceptedResponse
    return {
      kind: 'accepted',
      message:
        body.message ?? 'If those details can be used, the account is ready.',
    }
  }

  if (response.status === 409) {
    const body = (await response.json()) as ConflictResponse
    return {
      kind: 'handleTaken',
      message:
        body.error ?? 'That handle is already taken. Choose another handle.',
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
        displayName: firstError(body.errors, 'displayName'),
        handle: firstError(body.errors, 'handle'),
      },
    }
  }

  return { kind: 'failed', message: genericFailure }
}
