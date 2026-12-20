import { ButtonLink } from '../components/Button.tsx'
import { EmptyState } from '../components/EmptyState.tsx'
import { useShellStore } from '../shellStore.ts'

export function HomePage() {
  const name = useShellStore((state) => state.name)
  const description = useShellStore((state) => state.description)
  const accountName = useShellStore((state) => state.accountName)

  return (
    <div className="flex flex-col gap-6">
      <div>
        <h1 className="font-display text-title tracking-tight">{name}</h1>
        <p className="mt-3 max-w-xl text-body text-muted">{description}</p>
      </div>
      {accountName ? (
        <EmptyState
          title="No items yet"
          description="Items you add will show up here. Adding items is not available yet."
          action={<ButtonLink to="/sign-in">Sign in</ButtonLink>}
        />
      ) : (
        <EmptyState
          title="Sign in to see your profile"
          description="Sign-in is not available yet."
          action={<ButtonLink to="/sign-in">Sign in</ButtonLink>}
        />
      )}
    </div>
  )
}
