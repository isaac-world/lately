import { Link, Route, Routes } from 'react-router-dom'
import { Logo } from './Logo.tsx'
import { useShellStore } from './shellStore.ts'

export default function App() {
  const name = useShellStore((state) => state.name)
  const description = useShellStore((state) => state.description)

  return (
    <div className="flex min-h-svh flex-col bg-bg text-text">
      <header className="border-b border-border bg-surface">
        <div className="mx-auto flex min-h-12 w-full max-w-5xl items-center px-4">
          <Link
            to="/"
            className="inline-flex min-h-12 items-center rounded-sm text-text focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          >
            <Logo />
          </Link>
        </div>
      </header>
      <Routes>
        <Route
          path="/"
          element={
            <main className="flex flex-1 flex-col justify-center px-6 py-16">
              <div className="mx-auto w-full max-w-xl">
                <h1 className="font-display text-4xl font-semibold tracking-tight">
                  {name}
                </h1>
                <p className="mt-4 text-base leading-relaxed text-muted">
                  {description}
                </p>
              </div>
            </main>
          }
        />
      </Routes>
    </div>
  )
}
