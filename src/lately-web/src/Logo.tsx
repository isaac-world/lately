type LogoProps = {
  className?: string
}

export function Logo({ className }: LogoProps) {
  return (
    <span className={`inline-flex items-center gap-2 ${className ?? ''}`}>
      <img
        src="/logo-icon-light.svg"
        alt=""
        width={32}
        height={32}
        className="size-8 shrink-0 dark:hidden"
      />
      <img
        src="/logo-icon-dark.svg"
        alt=""
        width={32}
        height={32}
        className="hidden size-8 shrink-0 dark:block"
      />
      <img
        src="/logo-wordmark-light.svg"
        alt="Lately"
        className="h-7 w-auto dark:hidden"
      />
      <img
        src="/logo-wordmark-dark.svg"
        alt="Lately"
        className="hidden h-7 w-auto dark:block"
      />
    </span>
  )
}
