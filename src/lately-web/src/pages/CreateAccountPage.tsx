import { useMutation } from '@tanstack/react-query'
import { type FormEvent, useId, useState } from 'react'
import { registerAccount } from '../api/accounts.ts'
import { Button, ButtonLink } from '../components/Button.tsx'
import { EmptyState } from '../components/EmptyState.tsx'
import { ErrorState } from '../components/ErrorState.tsx'
import { LoadingState } from '../components/LoadingState.tsx'
import { TextField } from '../components/TextField.tsx'

type FieldErrors = {
  email?: string
  password?: string
  displayName?: string
  handle?: string
}

const handlePattern = /^[a-z0-9_]+$/

function validateForm(values: {
  email: string
  password: string
  displayName: string
  handle: string
}): FieldErrors {
  const errors: FieldErrors = {}
  const email = values.email.trim()
  const displayName = values.displayName.trim()
  const handle = values.handle.trim().toLowerCase()

  if (!email || !email.includes('@') || email.startsWith('@') || email.endsWith('@')) {
    errors.email = 'Enter a valid email.'
  }

  if (
    values.password.length < 8 ||
    !/[A-Z]/.test(values.password) ||
    !/[a-z]/.test(values.password) ||
    !/\d/.test(values.password)
  ) {
    errors.password =
      'Password must be at least 8 characters and include an uppercase letter, a lowercase letter, and a digit.'
  }

  if (!displayName) {
    errors.displayName = 'Enter a display name.'
  } else if (displayName.length > 80) {
    errors.displayName = 'Display name must be at most 80 characters.'
  }

  if (handle.length < 3 || handle.length > 32 || !handlePattern.test(handle)) {
    errors.handle =
      'Handle must be 3 to 32 characters: lowercase letters, digits, or underscore.'
  }

  return errors
}

export function CreateAccountPage() {
  const formId = useId()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [displayName, setDisplayName] = useState('')
  const [handle, setHandle] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [formError, setFormError] = useState<string | null>(null)
  const [acceptedMessage, setAcceptedMessage] = useState<string | null>(null)

  const mutation = useMutation({
    mutationFn: registerAccount,
  })

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setFormError(null)

    const nextErrors = validateForm({ email, password, displayName, handle })
    setFieldErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) {
      return
    }

    const result = await mutation.mutateAsync({
      email: email.trim(),
      password,
      displayName: displayName.trim(),
      handle: handle.trim().toLowerCase(),
    })

    if (result.kind === 'accepted') {
      setAcceptedMessage(result.message)
      return
    }

    if (result.kind === 'invalid') {
      setFieldErrors(result.errors)
      setFormError(result.message)
      return
    }

    if (result.kind === 'handleTaken') {
      setFieldErrors({ handle: result.message })
      return
    }

    setFormError(result.message)
  }

  if (acceptedMessage) {
    return (
      <EmptyState
        headingLevel="h1"
        title="Create an account"
        description={acceptedMessage}
        action={<ButtonLink to="/">Back to home</ButtonLink>}
      />
    )
  }

  return (
    <div className="flex flex-col items-start gap-4">
      <h1 className="font-display text-title tracking-tight">Create an account</h1>
      <p className="text-body text-muted">
        Use email and a password. After this, the account can have a profile.
      </p>
      {mutation.isPending ? (
        <LoadingState label="Creating the account" />
      ) : null}
      {formError ? (
        <ErrorState
          headingLevel="h2"
          title="Could not create an account"
          description={formError}
        />
      ) : null}
      <form
        id={formId}
        className="flex w-full flex-col gap-4"
        onSubmit={onSubmit}
        noValidate
      >
        <TextField
          id="display-name"
          name="displayName"
          label="Display name"
          autoComplete="name"
          value={displayName}
          error={fieldErrors.displayName}
          onChange={(event) => setDisplayName(event.target.value)}
        />
        <TextField
          id="handle"
          name="handle"
          label="Handle"
          hint="3 to 32 characters: letters, digits, or underscore."
          autoComplete="username"
          value={handle}
          error={fieldErrors.handle}
          onChange={(event) => setHandle(event.target.value)}
        />
        <TextField
          id="email"
          name="email"
          type="email"
          label="Email"
          autoComplete="email"
          value={email}
          error={fieldErrors.email}
          onChange={(event) => setEmail(event.target.value)}
        />
        <TextField
          id="password"
          name="password"
          type="password"
          label="Password"
          hint="At least 8 characters, with an uppercase letter, a lowercase letter, and a number."
          autoComplete="new-password"
          value={password}
          error={fieldErrors.password}
          onChange={(event) => setPassword(event.target.value)}
        />
        <Button type="submit" disabled={mutation.isPending} className="w-full">
          Create account
        </Button>
      </form>
    </div>
  )
}
