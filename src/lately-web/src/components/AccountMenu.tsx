import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useEffect, useId, useRef } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { signOut } from '../api/session.ts'
import { useDismissableMenu } from '../hooks/useDismissableMenu.ts'
import { sessionQueryKey, useSession } from '../hooks/useSession.ts'

const menuItemClassName =
  'flex min-h-touch w-full items-center rounded-field px-3 text-start text-body text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent'

export function AccountMenu() {
  const sessionQuery = useSession()
  const queryClient = useQueryClient()
  const navigate = useNavigate()
  const menuId = useId()
  const firstItemRef = useRef<HTMLElement | null>(null)

  function setFirstItem(node: HTMLElement | null) {
    firstItemRef.current = node
  }
  const { open, setOpen, containerRef, buttonRef } = useDismissableMenu()

  const signOutMutation = useMutation({
    mutationFn: signOut,
    onSuccess: async () => {
      queryClient.setQueryData(sessionQueryKey, null)
      await queryClient.invalidateQueries({ queryKey: sessionQueryKey })
    },
  })

  useEffect(() => {
    if (open) {
      firstItemRef.current?.focus()
    }
  }, [open])

  function closeMenu() {
    setOpen(false)
    buttonRef.current?.focus()
  }

  async function onSignOut() {
    await signOutMutation.mutateAsync()
    closeMenu()
    navigate('/sign-in')
  }

  const session = sessionQuery.data
  const identityLabel = session
    ? session.displayName
    : sessionQuery.isPending
      ? 'Checking account'
      : 'Not signed in'

  return (
    <div className="relative" ref={containerRef}>
      <button
        ref={buttonRef}
        type="button"
        className="inline-flex min-h-touch min-w-touch items-center justify-center rounded-button px-3 text-label text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
        aria-expanded={open}
        aria-controls={menuId}
        aria-haspopup="menu"
        onClick={() => setOpen((current) => !current)}
      >
        Account
      </button>
      {open ? (
        <div
          id={menuId}
          role="menu"
          aria-label="Account"
          className="absolute end-0 z-20 mt-2 min-w-56 rounded-field border border-border bg-surface p-2"
        >
          <p
            className={`px-3 py-2 ${session ? 'text-body text-text' : 'text-label text-muted'}`}
            role="presentation"
          >
            {identityLabel}
          </p>
          {session ? (
            <>
              <p className="px-3 pb-2 text-label text-muted" role="presentation">
                @{session.handle}
              </p>
              <Link
                ref={setFirstItem}
                to="/profile"
                role="menuitem"
                className={menuItemClassName}
                onClick={closeMenu}
              >
                Profile
              </Link>
              <button
                type="button"
                role="menuitem"
                className={menuItemClassName}
                disabled={signOutMutation.isPending}
                onClick={() => {
                  void onSignOut()
                }}
              >
                {signOutMutation.isPending ? 'Signing out' : 'Sign out'}
              </button>
            </>
          ) : (
            <>
              <Link
                ref={setFirstItem}
                to="/sign-in"
                role="menuitem"
                className={menuItemClassName}
                onClick={closeMenu}
              >
                Sign in
              </Link>
              <Link
                to="/create-account"
                role="menuitem"
                className={menuItemClassName}
                onClick={closeMenu}
              >
                Create account
              </Link>
            </>
          )}
        </div>
      ) : null}
    </div>
  )
}
