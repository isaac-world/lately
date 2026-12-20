import { ButtonLink } from '../components/Button.tsx'

export function SignInPage() {
  return (
    <div className="flex flex-col items-start gap-4">
      <h1 className="font-display text-title tracking-tight">Sign in</h1>
      <p className="text-body text-muted">
        Sign-in is not available yet. Email, Google, and Apple will land with
        accounts.
      </p>
      <ButtonLink to="/">Back to home</ButtonLink>
    </div>
  )
}
