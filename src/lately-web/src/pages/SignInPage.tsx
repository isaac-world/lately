import { useMutation, useQueryClient } from '@tanstack/react-query'
import { type FormEvent, useId, useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { signIn } from '../api/session.ts'
import { Button } from '../components/Button.tsx'
import { ErrorState } from '../components/ErrorState.tsx'
import { LoadingState } from '../components/LoadingState.tsx'
import { TextField } from '../components/TextField.tsx'
import { sessionQueryKey, useSession } from '../hooks/useSession.ts'

type FieldErrors = {
  email?: string
  password?: string
}

function validateForm(values: { email: string; password: string }): FieldErrors {
  const errors: FieldErrors = {}
  const email = values.email.trim()

  if (!email || !email.includes('@') || email.startsWith('@') || email.endsWith('@')) {
    errors.email = 'Enter a valid email.'
  }

  if (!values.password) {
    errors.password = 'Enter a password.'
  }

  return errors
}

export function SignInPage() {
  const formId = useId()
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const sessionQuery = useSession()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [formError, setFormError] = useState<string | null>(null)

  const mutation = useMutation({
    mutationFn: signIn,
  })

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setFormError(null)

    const nextErrors = validateForm({ email, password })
    setFieldErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) {
      return
    }

    const result = await mutation.mutateAsync({
      email: email.trim(),
      password,
    })

    if (result.kind === 'signedIn') {
      queryClient.setQueryData(sessionQueryKey, result.session)
      navigate('/')
      return
    }

    if (result.kind === 'invalid') {
      setFieldErrors(result.errors)
      setFormError(result.message)
      return
    }

    setFormError(result.message)
  }

  if (sessionQuery.isPending) {
    return <LoadingState label="Checking whether you are signed in" />
  }

  if (sessionQuery.data) {
    return <Navigate to="/" replace />
  }

  return (
    <div className="flex flex-col items-start gap-4">
      <h1 className="font-display text-title tracking-tight">Sign in</h1>
      <p className="text-body text-muted">Use the email and password for your account.</p>
      {mutation.isPending ? <LoadingState label="Signing in" /> : null}
      {formError ? (
        <ErrorState
          headingLevel="h2"
          title="Could not sign in"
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
          id="email"
          name="email"
          type="email"
          label="Email"
          autoComplete="username"
          value={email}
          error={fieldErrors.email}
          onChange={(event) => setEmail(event.target.value)}
        />
        <TextField
          id="password"
          name="password"
          type="password"
          label="Password"
          autoComplete="current-password"
          value={password}
          error={fieldErrors.password}
          onChange={(event) => setPassword(event.target.value)}
        />
        <Button type="submit" disabled={mutation.isPending} className="w-full">
          Sign in
        </Button>
      </form>
      <p className="text-body text-muted">
        Need an account?{' '}
        <Link
          to="/create-account"
          className="inline-flex min-h-touch items-center text-accent underline-offset-2 hover:underline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
        >
          Create an account
        </Link>
      </p>
    </div>
  )
}
