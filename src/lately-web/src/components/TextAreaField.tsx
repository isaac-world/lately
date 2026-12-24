import type { TextareaHTMLAttributes } from 'react'

type TextAreaFieldProps = {
  id: string
  label: string
  hint?: string
  error?: string
} & Omit<TextareaHTMLAttributes<HTMLTextAreaElement>, 'id'>

export function TextAreaField({
  id,
  label,
  hint,
  error,
  className,
  ...props
}: TextAreaFieldProps) {
  const hintId = hint && !error ? `${id}-hint` : undefined
  const errorId = error ? `${id}-error` : undefined
  const describedBy = [hintId, errorId].filter(Boolean).join(' ') || undefined

  return (
    <div className="flex w-full flex-col gap-1">
      <label htmlFor={id} className="text-label text-text">
        {label}
      </label>
      <textarea
        id={id}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy}
        className={`min-h-touch w-full border border-border-strong bg-surface px-3 py-2 text-body text-text ${className ?? ''}`}
        {...props}
      />
      {hint && !error ? (
        <p id={hintId} className="text-label text-muted">
          {hint}
        </p>
      ) : null}
      {error ? (
        <p id={errorId} className="text-label text-error">
          {error}
        </p>
      ) : null}
    </div>
  )
}
