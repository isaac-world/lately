import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { Link } from 'react-router-dom'

const baseClassName =
  'inline-flex min-h-touch items-center justify-center rounded-button px-5 text-body font-semibold focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent'

const variantClassName = {
  primary: 'bg-accent text-accent-contrast',
  secondary:
    'border border-border-strong bg-surface text-text hover:bg-bg',
  text: 'bg-transparent px-3 text-accent underline-offset-2 hover:underline',
} as const

type ButtonVariant = keyof typeof variantClassName

type SharedProps = {
  variant?: ButtonVariant
  className?: string
  children: ReactNode
}

type ButtonProps = SharedProps &
  ButtonHTMLAttributes<HTMLButtonElement> & {
    to?: undefined
  }

type ButtonLinkProps = SharedProps & {
  to: string
}

export function Button({
  variant = 'primary',
  className,
  children,
  type = 'button',
  ...props
}: ButtonProps) {
  return (
    <button
      type={type}
      className={`${baseClassName} ${variantClassName[variant]} ${className ?? ''}`}
      {...props}
    >
      {children}
    </button>
  )
}

export function ButtonLink({
  to,
  variant = 'primary',
  className,
  children,
}: ButtonLinkProps) {
  return (
    <Link
      to={to}
      className={`${baseClassName} ${variantClassName[variant]} ${className ?? ''}`}
    >
      {children}
    </Link>
  )
}
