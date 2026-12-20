import { useEffect, useId, useRef } from 'react'
import { NavLink } from 'react-router-dom'
import { useDismissableMenu } from '../hooks/useDismissableMenu.ts'

const navLinkClassName =
  'inline-flex min-h-touch items-center rounded-button px-3 text-body text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent'

export function NavMenu() {
  const menuId = useId()
  const firstItemRef = useRef<HTMLAnchorElement>(null)
  const { open, setOpen, containerRef, buttonRef } = useDismissableMenu()

  useEffect(() => {
    if (open) {
      firstItemRef.current?.focus()
    }
  }, [open])

  return (
    <>
      <nav className="hidden items-center md:flex" aria-label="Primary">
        <NavLink to="/" className={navLinkClassName} end>
          Home
        </NavLink>
      </nav>
      <div className="relative md:hidden" ref={containerRef}>
        <button
          ref={buttonRef}
          type="button"
          className="inline-flex min-h-touch min-w-touch items-center justify-center rounded-button px-3 text-label text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          aria-expanded={open}
          aria-controls={menuId}
          aria-haspopup="menu"
          onClick={() => setOpen((current) => !current)}
        >
          Menu
        </button>
        {open ? (
          <div
            id={menuId}
            role="menu"
            aria-label="Primary"
            className="absolute end-0 z-20 mt-2 min-w-44 rounded-field border border-border bg-surface p-2"
          >
            <NavLink
              ref={firstItemRef}
              to="/"
              role="menuitem"
              end
              className="flex min-h-touch w-full items-center rounded-field px-3 text-body text-text hover:bg-bg focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
              onClick={() => {
                setOpen(false)
                buttonRef.current?.focus()
              }}
            >
              Home
            </NavLink>
          </div>
        ) : null}
      </div>
    </>
  )
}
