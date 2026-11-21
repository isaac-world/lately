import { Route, Routes } from 'react-router-dom'
import { useShellStore } from './shellStore.ts'

export default function App() {
  const name = useShellStore((state) => state.name)
  const description = useShellStore((state) => state.description)

  return (
    <Routes>
      <Route
        path="/"
        element={
          <main className="flex min-h-svh flex-col justify-center bg-neutral-50 px-6 py-16 text-neutral-900 dark:bg-neutral-950 dark:text-neutral-100">
            <div className="mx-auto w-full max-w-xl">
              <h1 className="text-4xl font-semibold tracking-tight">{name}</h1>
              <p className="mt-4 text-lg leading-relaxed text-neutral-600 dark:text-neutral-300">
                {description}
              </p>
            </div>
          </main>
        }
      />
    </Routes>
  )
}
