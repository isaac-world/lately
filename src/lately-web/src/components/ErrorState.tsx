import type { ReactNode } from 'react'

type ErrorStateProps = {
  title: string
  description: string
  action?: ReactNode
  headingLevel?: 'h1' | 'h2'
}

export function ErrorState({
  title,
  description,
  action,
  headingLevel = 'h1',
}: ErrorStateProps) {
  const Heading = headingLevel
  return (
    <div className="flex flex-col items-start gap-4" role="alert">
      <Heading className="font-display text-title text-text">{title}</Heading>
      <p className="max-w-xl text-body text-error">{description}</p>
      {action}
    </div>
  )
}
