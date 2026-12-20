type LoadingStateProps = {
  label?: string
}

export function LoadingState({ label = 'Loading' }: LoadingStateProps) {
  return (
    <div
      className="flex min-h-touch items-center gap-3 text-body text-muted"
      role="status"
      aria-live="polite"
    >
      <span
        className="size-6 shrink-0 rounded-full border-2 border-border-strong border-t-accent motion-safe:animate-spin"
        aria-hidden="true"
      />
      <span>{label}</span>
    </div>
  )
}
