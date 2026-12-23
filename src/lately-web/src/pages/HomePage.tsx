import { ButtonLink } from '../components/Button.tsx'
import { EmptyState } from '../components/EmptyState.tsx'
import { ErrorState } from '../components/ErrorState.tsx'
import { LoadingState } from '../components/LoadingState.tsx'
import { useSession } from '../hooks/useSession.ts'
import { useShellStore } from '../shellStore.ts'

export function HomePage() {
  const name = useShellStore((state) => state.name)
  const description = useShellStore((state) => state.description)
  const sessionQuery = useSession()

  return (
    <div className="flex flex-col gap-6">
      <div>
        <h1 className="font-display text-title tracking-tight">{name}</h1>
        <p className="mt-3 max-w-xl text-body text-muted">{description}</p>
      </div>
      {sessionQuery.isPending ? (
        <LoadingState label="Loading your profile" />
      ) : sessionQuery.isError ? (
        <ErrorState
          headingLevel="h2"
          title="Could not load your account"
          description="Check your connection and try again."
        />
      ) : sessionQuery.data ? (
        <EmptyState
          title="No items yet"
          description="Items you add will show up here. Adding items is not available yet."
        />
      ) : (
        <EmptyState
          title="Sign in to see your profile"
          description="Use your email and password to sign in."
          action={<ButtonLink to="/sign-in">Sign in</ButtonLink>}
        />
      )}
    </div>
  )
}
