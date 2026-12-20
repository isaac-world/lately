import { create } from 'zustand'

type ShellState = {
  name: string
  description: string
  accountName: string | null
  setAccountName: (accountName: string | null) => void
}

export const useShellStore = create<ShellState>((set) => ({
  name: 'Lately',
  description:
    'Share what you have been watching, reading, playing, and listening to.',
  accountName: null,
  setAccountName: (accountName) => set({ accountName }),
}))
