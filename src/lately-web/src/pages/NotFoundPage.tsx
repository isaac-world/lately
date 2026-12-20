import { ButtonLink } from '../components/Button.tsx'
import { ErrorState } from '../components/ErrorState.tsx'

export function NotFoundPage() {
  return (
    <ErrorState
      title="This page is not here"
      description="Check the address, or go back home."
      action={<ButtonLink to="/">Back to home</ButtonLink>}
    />
  )
}
