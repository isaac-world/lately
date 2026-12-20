import { useEffect, useId, useRef } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useDismissableMenu } from '../hooks/useDismissableMenu.ts'
import { useShellStore } from '../shellStore.ts'

export function AccountMenu() {
  const accountName = useShellStore((state) => state.accountName)
  const setAccountName = useShellStore((state) => state.setAccountName)
  const navigate = useNavigate()
  const menuId = useId()
  const firstItemRef = useRef<HTMLElement | null>(null)

  function setFirstItem(node: HTMLElement | null) {
    firstItemRef.current = node
  }
  const { open, setOpen, containerRef, buttonRef } = useDismissableMenu()

  useEffect(() => {
    if (open) {
      firstItemRef.current?.focus()
    }
  }, [open])

  function closeMenu() {
    setOpen(false)
    buttonRef.current?.focus()
  }

  function signOut() {
    setAccountName(null)
    closeMenu()
    navigate('/sign-in')
  }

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
          <p className="px-3 py-2 text-label text-muted" role="presentation">
            {accountName ?? 'Not signed in'}
          </p>
          {accountName ? (
            <button
              ref={setFirstItem}
              type="button"
              role="menuitem"
              className="flex min-h-touch w-full items-center rounded-field px-3 text-start text-body text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
              onClick={signOut}
            >
              Sign out
            </button>
          ) : (
            <Link
              ref={setFirstItem}
              to="/sign-in"
              role="menuitem"
              className="flex min-h-touch w-full items-center rounded-field px-3 text-body text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
              onClick={closeMenu}
            >
              Sign in
            </Link>
          )}
        </div>
      ) : null}
    </div>
  )
}
