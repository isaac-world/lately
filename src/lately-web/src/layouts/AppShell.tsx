import { Link, Outlet } from 'react-router-dom'
import { AccountMenu } from '../components/AccountMenu.tsx'
import { NavMenu } from '../components/NavMenu.tsx'
import { Logo } from '../Logo.tsx'

export function AppShell() {
  return (
    <div className="flex min-h-svh flex-col bg-bg text-text">
      <header className="overflow-visible border-b border-border bg-surface">
        <div className="mx-auto flex min-h-touch w-full max-w-5xl items-center gap-2 px-4 py-1">
          <Link
            to="/"
            className="inline-flex min-h-touch items-center rounded-sm text-text focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          >
            <Logo />
          </Link>
          <div className="ms-auto flex items-center gap-1">
            <NavMenu />
            <AccountMenu />
          </div>
        </div>
      </header>
      <main className="flex flex-1 flex-col py-8">
        <div className="mx-auto w-full max-w-5xl px-4">
          <Outlet />
        </div>
      </main>
    </div>
  )
}
