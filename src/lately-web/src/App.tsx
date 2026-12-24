import { Suspense, lazy } from 'react'
import { Route, Routes } from 'react-router-dom'
import { LoadingState } from './components/LoadingState.tsx'
import { AppShell } from './layouts/AppShell.tsx'
import { AuthShell } from './layouts/AuthShell.tsx'

const HomePage = lazy(async () => {
  const module = await import('./pages/HomePage.tsx')
  return { default: module.HomePage }
})

const SignInPage = lazy(async () => {
  const module = await import('./pages/SignInPage.tsx')
  return { default: module.SignInPage }
})

const CreateAccountPage = lazy(async () => {
  const module = await import('./pages/CreateAccountPage.tsx')
  return { default: module.CreateAccountPage }
})

const ProfilePage = lazy(async () => {
  const module = await import('./pages/ProfilePage.tsx')
  return { default: module.ProfilePage }
})

const NotFoundPage = lazy(async () => {
  const module = await import('./pages/NotFoundPage.tsx')
  return { default: module.NotFoundPage }
})

export default function App() {
  return (
    <Suspense
      fallback={
        <div className="flex min-h-svh items-center justify-center bg-bg px-4 text-text">
          <LoadingState label="Loading the page" />
        </div>
      }
    >
      <Routes>
        <Route element={<AuthShell />}>
          <Route path="/sign-in" element={<SignInPage />} />
          <Route path="/create-account" element={<CreateAccountPage />} />
        </Route>
        <Route element={<AppShell />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/profile" element={<ProfilePage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </Suspense>
  )
}
