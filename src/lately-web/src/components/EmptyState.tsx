import type { ReactNode } from 'react'

type EmptyStateProps = {
  title: string
  description: string
  action?: ReactNode
  headingLevel?: 'h1' | 'h2'
}

export function EmptyState({
  title,
  description,
  action,
  headingLevel = 'h2',
}: EmptyStateProps) {
  const Heading = headingLevel
  return (
    <div className="flex flex-col items-start gap-4">
      <Heading className="font-display text-title text-text">{title}</Heading>
      <p className="max-w-xl text-body text-muted">{description}</p>
      {action}
    </div>
  )
}
